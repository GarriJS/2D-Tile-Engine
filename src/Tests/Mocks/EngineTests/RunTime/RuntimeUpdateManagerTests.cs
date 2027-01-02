using Engine.RunTime.Managers;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.RunTime
{
	[Collection(GameCollection.Name)]
	public sealed class RuntimeUpdateManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private RuntimeUpdateManager CreateManager()
		{
			var manager = new RuntimeUpdateManager(this.Game);
			manager.Initialize();

			return manager;
		}

		[Fact]
		public void AddUpdateable_UpdatesTheUpdateable_OnTheNextUpdate()
		{
			var updated = new List<string>();
			var manager = this.CreateManager();
			manager.AddUpdateable(new TestUpdateable("a", 1, updated));

			manager.Update(new GameTime());

			Assert.Equal(["a"], updated);
		}

		[Fact]
		public void RemoveUpdateable_StopsUpdatingTheUpdateable()
		{
			var updated = new List<string>();
			var manager = this.CreateManager();
			var removed = new TestUpdateable("removed", 1, updated);
			manager.AddUpdateable(new TestUpdateable("kept", 1, updated));
			manager.AddUpdateable(removed);

			manager.RemoveUpdateable(removed);
			manager.Update(new GameTime());

			Assert.Equal(["kept"], updated);
		}

		[Fact]
		public void AddUpdateableGroup_UpdatesEachUpdateableAtItsOwnOrder_WithOtherUpdateablesBetween()
		{
			var updated = new List<string>();
			var manager = this.CreateManager();
			var group = new TestUpdateableGroup(new TestUpdateable("last", 3, updated), new TestUpdateable("first", 1, updated));
			manager.AddUpdateable(new TestUpdateable("between", 2, updated));

			manager.AddUpdateableGroup(group);
			manager.Update(new GameTime());

			Assert.Equal(["first", "between", "last"], updated);
		}

		[Fact]
		public void AddUpdateableGroup_AddedAgain_AddsOnlyTheNewUpdateables()
		{
			var updated = new List<string>();
			var manager = this.CreateManager();
			var group = new TestUpdateableGroup(new TestUpdateable("first", 1, updated));
			manager.AddUpdateableGroup(group);

			group.UpdateableList.Add(new TestUpdateable("second", 2, updated));
			manager.AddUpdateableGroup(group);
			manager.Update(new GameTime());

			Assert.Equal(["first", "second"], updated);
		}

		[Fact]
		public void RemoveUpdateableGroup_StopsUpdatingEveryUpdateableInTheGroup()
		{
			var updated = new List<string>();
			var manager = this.CreateManager();
			var group = new TestUpdateableGroup(new TestUpdateable("a", 1, updated), new TestUpdateable("b", 2, updated));
			manager.AddUpdateableGroup(group);
			manager.AddUpdateable(new TestUpdateable("kept", 3, updated));

			manager.RemoveUpdateableGroup(group);
			manager.Update(new GameTime());

			Assert.Equal(["kept"], updated);
		}

		[Fact]
		public void RemoveUpdateable_DuringAnUpdate_SkipsAnUpdateableNotUpdatedYet()
		{
			var updated = new List<string>();
			var manager = this.CreateManager();
			var removed = new TestUpdateable("removed", 1, updated);
			var remover = new TestUpdateable("remover", 1, updated, () => manager.RemoveUpdateable(removed));
			manager.AddUpdateable(remover);
			manager.AddUpdateable(removed);

			manager.Update(new GameTime());

			Assert.Equal(["remover"], updated);
		}

		[Fact]
		public void ChangeUpdateableOrder_MovesTheUpdateableInTheUpdateOrder()
		{
			var updated = new List<string>();
			var manager = this.CreateManager();
			var moved = new TestUpdateable("moved", 1, updated);
			manager.AddUpdateable(moved);
			manager.AddUpdateable(new TestUpdateable("other", 2, updated));

			manager.ChangeUpdateableOrder(3, moved);
			manager.Update(new GameTime());

			Assert.Equal(["other", "moved"], updated);
			Assert.Equal(3, moved.UpdateOrder);
		}

		[Fact]
		public void ChangeUpdateableOrder_DuringAnUpdate_TakesEffectFromTheNextUpdate()
		{
			var updated = new List<string>();
			var manager = this.CreateManager();
			TestUpdateable moved = null!;
			moved = new TestUpdateable("moved", 1, updated, () =>
			{
				if (1 == moved.UpdateOrder)
					manager.ChangeUpdateableOrder(3, moved);
			});
			manager.AddUpdateable(moved);
			manager.AddUpdateable(new TestUpdateable("other", 2, updated));

			manager.Update(new GameTime());
			manager.Update(new GameTime());

			Assert.Equal(["moved", "other", "other", "moved"], updated);
		}
		[Fact]
		public void Update_ShouldCallUpdateable()
		{
			var manager = this.CreateManager();

			var updateableMock = new Mock<IAmUpdateable>();
			updateableMock.SetupGet(d => d.UpdateOrder).Returns(1);

			manager.AddUpdateable(updateableMock.Object);
			manager.Update(new GameTime());

			updateableMock.Verify(d => d.Update(It.IsAny<GameTime>()), Times.Once);
		}

		[Fact]
		public void Update_ShouldInvokeEachUpdateableExactlyOncePerFrame()
		{
			var manager = this.CreateManager();

			var updateableMocks = new List<Mock<IAmUpdateable>>();

			for (var i = 0; i < 10; i++)
			{
				var updateableMock = new Mock<IAmUpdateable>();
				updateableMock.SetupGet(d => d.UpdateOrder).Returns(1);
				updateableMocks.Add(updateableMock);

				manager.AddUpdateable(updateableMock.Object);
			}

			manager.Update(new GameTime());

			foreach (var mock in updateableMocks)
				mock.Verify(d => d.Update(It.IsAny<GameTime>()), Times.Once);
		}

		[Fact]
		public void Update_ShouldDeferNewOrderUntilNextFrame_WhenAddedMidFrame()
		{
			var manager = this.CreateManager();

			var newUpdateableMock = new Mock<IAmUpdateable>();
			newUpdateableMock.SetupGet(d => d.UpdateOrder).Returns(2);

			var addingUpdateable = new SelfAddingUpdateable(manager, newUpdateableMock.Object) { UpdateOrder = 1 };

			manager.AddUpdateable(addingUpdateable);

			manager.Update(new GameTime());
			newUpdateableMock.Verify(d => d.Update(It.IsAny<GameTime>()), Times.Never);

			manager.Update(new GameTime());
			newUpdateableMock.Verify(d => d.Update(It.IsAny<GameTime>()), Times.Once);
		}

		[Fact]
		public void Update_ShouldRespectOrderOrdering_WhenUpdating()
		{
			var manager = this.CreateManager();

			var callOrder = new List<int>();

			var drawable1 = new Mock<IAmUpdateable>();
			drawable1.SetupGet(d => d.UpdateOrder).Returns(1);
			drawable1.Setup(d => d.Update(It.IsAny<GameTime>()))
					 .Callback(() => callOrder.Add(1));

			var drawable2 = new Mock<IAmUpdateable>();
			drawable2.SetupGet(d => d.UpdateOrder).Returns(2);
			drawable2.Setup(d => d.Update(It.IsAny<GameTime>()))
					 .Callback(() => callOrder.Add(2));

			manager.AddUpdateable(drawable2.Object);
			manager.AddUpdateable(drawable1.Object);

			manager.Update(new GameTime());

			Assert.Equal(new[] { 1, 2 }, callOrder);
		}
	}
}
