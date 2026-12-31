using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.RunTime
{
	[Collection(GameCollection.Name)]
	public class RuntimeDrawManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private TestRuntimeDrawManager CreateManager(Mock<IDrawingService>? drawingService = null)
		{
			drawingService ??= new Mock<IDrawingService>();
			var drawContext = new DrawContext(drawingService.Object, null!, null!);
			var manager = new TestRuntimeDrawManager(this.Game, drawContext);
			manager.Initialize();

			return manager;
		}

		[Fact]
		public void AddDrawable_DrawsTheDrawable_OnTheNextDraw()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			manager.AddDrawable(new TestDrawable("a", 1, drawn));

			manager.Draw(new GameTime());

			Assert.Equal(["a"], drawn);
		}

		[Fact]
		public void AddDrawableGroup_DrawsEachDrawableOnItsOwnLayer_WithOtherDrawablesBetween()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			var group = new TestDrawableGroup(new TestDrawable("top", 3, drawn), new TestDrawable("bottom", 1, drawn));
			manager.AddDrawable(new TestDrawable("between", 2, drawn));

			manager.AddDrawableGroup(group);
			manager.Draw(new GameTime());

			Assert.Equal(["bottom", "between", "top"], drawn);
		}

		[Fact]
		public void AddDrawableGroup_AddedAgain_AddsOnlyTheNewDrawables()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			var group = new TestDrawableGroup(new TestDrawable("first", 1, drawn));
			manager.AddDrawableGroup(group);

			group.DrawableList.Add(new TestDrawable("second", 2, drawn));
			manager.AddDrawableGroup(group);
			manager.Draw(new GameTime());

			Assert.Equal(["first", "second"], drawn);
		}

		[Fact]
		public void AddDrawableGroup_AddedAgain_MovesADrawableWhoseLayerChanged()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			var moved = new TestDrawable("moved", 1, drawn);
			manager.AddDrawableGroup(new TestDrawableGroup(moved));
			manager.AddDrawable(new TestDrawable("other", 2, drawn));

			moved.DrawLayer = 3;
			manager.AddDrawableGroup(new TestDrawableGroup(moved));
			manager.Draw(new GameTime());

			Assert.Equal(["other", "moved"], drawn);
		}

		[Fact]
		public void RemoveDrawableGroup_StopsDrawingEveryDrawableInTheGroup()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			var group = new TestDrawableGroup(new TestDrawable("a", 1, drawn), new TestDrawable("b", 2, drawn));
			manager.AddDrawable(new TestDrawable("kept", 1, drawn));
			manager.AddDrawableGroup(group);

			manager.RemoveDrawableGroup(group);
			manager.Draw(new GameTime());

			Assert.Equal(["kept"], drawn);
		}

		[Fact]
		public void AddDrawableGroup_Throws_WhenTheGroupIsNull()
		{
			var manager = this.CreateManager();

			_ = Assert.Throws<ArgumentNullException>(() => manager.AddDrawableGroup(null!));
		}

		[Fact]
		public void RemoveDrawable_StopsDrawingTheDrawable()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			var removed = new TestDrawable("removed", 1, drawn);
			manager.AddDrawable(new TestDrawable("kept", 1, drawn));
			manager.AddDrawable(removed);

			manager.RemoveDrawable(removed);
			manager.Draw(new GameTime());

			Assert.Equal(["kept"], drawn);
		}

		[Fact]
		public void RemoveDrawable_DuringADraw_SkipsADrawableNotDrawnYet()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			var removed = new TestDrawable("removed", 1, drawn);
			var remover = new TestDrawable("remover", 1, drawn, () => manager.RemoveDrawable(removed));
			manager.AddDrawable(remover);
			manager.AddDrawable(removed);

			manager.Draw(new GameTime());

			Assert.Equal(["remover"], drawn);
		}

		[Fact]
		public void ChangeDrawableLayer_MovesTheDrawableInTheDrawOrder()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			var moved = new TestDrawable("moved", 1, drawn);
			manager.AddDrawable(moved);
			manager.AddDrawable(new TestDrawable("other", 2, drawn));

			manager.ChangeDrawableLayer(3, moved);
			manager.Draw(new GameTime());

			Assert.Equal(["other", "moved"], drawn);
			Assert.Equal(3, moved.DrawLayer);
		}

		[Fact]
		public void ChangeDrawableLayer_DuringADraw_TakesEffectFromTheNextDraw()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			TestDrawable moved = null!;
			moved = new TestDrawable("moved", 1, drawn, () =>
			{
				if (1 == moved.DrawLayer)
					manager.ChangeDrawableLayer(3, moved);
			});
			manager.AddDrawable(moved);
			manager.AddDrawable(new TestDrawable("other", 2, drawn));

			manager.Draw(new GameTime());
			manager.Draw(new GameTime());

			Assert.Equal(["moved", "other", "other", "moved"], drawn);
		}

		[Fact]
		public void AddDrawable_AddsAPreRenderableDrawableToThePrerenders()
		{
			var manager = this.CreateManager();
			var drawableMock = new Mock<IAmDrawable>();
			var preRenderable = drawableMock.As<IAmPreRenderable>();

			manager.AddDrawable(drawableMock.Object);

			Assert.Equal([preRenderable.Object], manager.PreRenders);
		}

		[Fact]
		public void RemoveDrawable_RemovesAPreRenderableDrawableFromThePrerenders()
		{
			var manager = this.CreateManager();
			var drawableMock = new Mock<IAmDrawable>();
			_ = drawableMock.As<IAmPreRenderable>();
			manager.AddDrawable(drawableMock.Object);

			manager.RemoveDrawable(drawableMock.Object);

			Assert.Empty(manager.PreRenders);
		}

		[Fact]
		public void Draw_BeginsWithTheTransform_DrawsEachDrawableOnce_AndEnds()
		{
			var drawingService = new Mock<IDrawingService>();
			var manager = this.CreateManager(drawingService);
			var transform = Matrix.CreateTranslation(3, 4, 0);
			manager.Transform = transform;
			var drawableMocks = new List<Mock<IAmDrawable>>();

			for (var i = 0; i < 10; i++)
			{
				var drawableMock = new Mock<IAmDrawable>();
				drawableMock.SetupGet(e => e.DrawLayer).Returns(1);
				drawableMocks.Add(drawableMock);
				manager.AddDrawable(drawableMock.Object);
			}

			manager.Draw(new GameTime());

			drawingService.Verify(e => e.BeginDraw(transform, null), Times.Once);
			drawingService.Verify(e => e.EndDraw(), Times.Once);

			foreach (var drawableMock in drawableMocks)
				drawableMock.Verify(e => e.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Once);
		}

		[Fact]
		public void Draw_DefersANewDrawable_UntilTheNextDraw_WhenAddedDuringADraw()
		{
			var manager = this.CreateManager();
			var newDrawableMock = new Mock<IAmDrawable>();
			newDrawableMock.SetupGet(e => e.DrawLayer).Returns(2);
			var addingDrawable = new TestDrawable("adder", 1, [], () => manager.AddDrawable(newDrawableMock.Object));
			manager.AddDrawable(addingDrawable);

			manager.Draw(new GameTime());
			newDrawableMock.Verify(e => e.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Never);

			manager.Draw(new GameTime());
			newDrawableMock.Verify(e => e.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Once);
		}

		[Fact]
		public void Draw_DrawsLowerLayersFirst_WhateverTheOrderAdded()
		{
			var drawn = new List<string>();
			var manager = this.CreateManager();
			manager.AddDrawable(new TestDrawable("second", 2, drawn));
			manager.AddDrawable(new TestDrawable("first", 1, drawn));

			manager.Draw(new GameTime());

			Assert.Equal(["first", "second"], drawn);
		}

		[Fact]
		public void Draw_BeginsAndEnds_WhenThereAreNoDrawables()
		{
			var drawingService = new Mock<IDrawingService>();
			var manager = this.CreateManager(drawingService);

			manager.Draw(new GameTime());

			drawingService.Verify(e => e.BeginDraw(null, null), Times.Once);
			drawingService.Verify(e => e.EndDraw(), Times.Once);
		}
	}
}
