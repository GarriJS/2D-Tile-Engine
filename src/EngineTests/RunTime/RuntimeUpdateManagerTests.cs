using Engine.RunTime.Managers;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.RunTime
{
	public class RuntimeUpdateManagerTests : GameTestBase
	{
		private sealed class TestUpdateable(string name, int updateOrder, List<string> updated, Action? onUpdate = null) : IAmUpdateable
		{
			public int UpdateOrder { get; set; } = updateOrder;

			public void Update(GameTime gameTime)
			{
				updated.Add(name);
				onUpdate?.Invoke();
			}
		}

		private class SelfAddingUpdateable(RuntimeUpdateManager manager, IAmUpdateable toAdd) : IAmUpdateable
		{
			private RuntimeUpdateManager Manager { get; init; } = manager;

			private IAmUpdateable ToAdd { get; init; } = toAdd;

			public int UpdateOrder { get; set; } = 1;

			public void Update(GameTime gt)
			{
				this.Manager.AddUpdateable(this.ToAdd);
			}
		}

		private RuntimeUpdateManager CreateManager(Game? game = null)
		{
			game ??= this.CreateGame();
			var manager = new RuntimeUpdateManager(game);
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
			var game = this.CreateGame();
			var manager = this.CreateManager(game);

			var updateableMock = new Mock<IAmUpdateable>();
			updateableMock.SetupGet(d => d.UpdateOrder).Returns(1);

			manager.AddUpdateable(updateableMock.Object);
			manager.Update(new GameTime());

			updateableMock.Verify(d => d.Update(It.IsAny<GameTime>()), Times.Once);
		}

		[Fact]
		public void Update_ShouldInvokeEachUpdateableExactlyOncePerFrame()
		{
			var game = this.CreateGame();

			var manager = this.CreateManager(game);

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
			var game = this.CreateGame();

			var manager = this.CreateManager(game);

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
			var game = this.CreateGame();
			var manager = this.CreateManager(game);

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