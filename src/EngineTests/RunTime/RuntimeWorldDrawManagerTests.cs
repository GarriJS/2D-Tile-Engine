using Engine.Cameras.Models;
using Engine.Cameras.Services.Contracts;
using Engine.RunTime.Managers;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.Cameras.CameraTestHelpers;

namespace EngineTests.RunTime
{
	[Collection(GameCollection.Name)]
	public class RuntimeWorldDrawManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private sealed class TestDrawable(string name, int drawLayer, List<string> drawn, Action? onDraw = null) : IAmDrawable
		{
			public int DrawLayer { get; set; } = drawLayer;

			public void Draw(GameTime gameTime, DrawContext drawContext)
			{
				drawn.Add(name);
				onDraw?.Invoke();
			}
		}

		private class SelfAddingDrawable(RuntimeWorldDrawManager manager, IAmDrawable toAdd) : IAmDrawable
		{
			private RuntimeWorldDrawManager Manager { get; init; } = manager;

			private IAmDrawable ToAdd { get; init; } = toAdd;

			public int DrawLayer { get; set; } = 1;

			public void Draw(GameTime gt, DrawContext drawContext)
			{
				this.Manager.AddDrawable(this.ToAdd);
			}
		}

		private sealed class TestDrawableGroup(params IAmDrawable[] drawables) : IHaveDrawables
		{
			public List<IAmDrawable> DrawableList { get; } = [.. drawables];

			public IReadOnlyList<IAmDrawable> Drawables { get => this.DrawableList; }
		}

		private RuntimeWorldDrawManager CreateManager(DrawContext? drawContext = null, IPreRenderService? preRenderService = null, Camera? camera = null)
		{
			drawContext ??= new DrawContext(new Mock<IDrawingService>().Object, null!, null!);
			preRenderService ??= new Mock<IPreRenderService>().Object;
			camera ??= CreateCamera();
			var cameraService = new Mock<ICameraService>();
			cameraService.SetupGet(e => e.Camera).Returns(camera);
			var manager = new RuntimeWorldDrawManager(this.Game, preRenderService, drawContext, cameraService.Object);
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
		public void RemoveDrawable_RemovesThePrerender_WhenTheDrawableWasAddedTwice()
		{
			var preRenderManager = new PreRenderManager(this.Game, new DrawContext(new Mock<IDrawingService>().Object, null!, null!), Color.CornflowerBlue);
			var manager = this.CreateManager(preRenderService: preRenderManager);
			var drawableMock = new Mock<IAmDrawable>();
			_ = drawableMock.As<IAmPreRenderable>();

			manager.AddDrawable(drawableMock.Object);
			manager.AddDrawable(drawableMock.Object);
			manager.RemoveDrawable(drawableMock.Object);

			Assert.Empty(preRenderManager.PreRenders);
		}

		[Fact]
		public void AddDrawable_AddsThePrerenderToTheGivenPreRenderService()
		{
			var preRenderService = new Mock<IPreRenderService>();
			var manager = this.CreateManager(preRenderService: preRenderService.Object);
			var drawableMock = new Mock<IAmDrawable>();
			var preRenderable = drawableMock.As<IAmPreRenderable>();

			manager.AddDrawable(drawableMock.Object);

			preRenderService.Verify(e => e.AddPrerender(preRenderable.Object), Times.Once);
		}

		[Fact]
		public void Draw_ShouldCallDrawingServiceAndEachDrawable()
		{
			var drawingServiceMock = new Mock<IDrawingService>();
			var manager = this.CreateManager(new DrawContext(drawingServiceMock.Object, null!, null!));

			var drawableMock = new Mock<IAmDrawable>();
			drawableMock.SetupGet(d => d.DrawLayer).Returns(1);

			manager.AddDrawable(drawableMock.Object);

			manager.Draw(new GameTime());

			drawingServiceMock.Verify(d => d.BeginDraw(It.Is<Matrix?>(e => e.HasValue), null), Times.Once);
			drawingServiceMock.Verify(d => d.EndDraw(), Times.Once);
			drawableMock.Verify(d => d.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Once);
		}

		[Fact]
		public void Draw_ShouldInvokeEachDrawableExactlyOncePerFrame()
		{
			var drawingServiceMock = new Mock<IDrawingService>();
			var manager = this.CreateManager(new DrawContext(drawingServiceMock.Object, null!, null!));

			var drawableMocks = new List<Mock<IAmDrawable>>();

			for (var i = 0; i < 10; i++)
			{
				var drawableMock = new Mock<IAmDrawable>();
				drawableMock.SetupGet(d => d.DrawLayer).Returns(1);
				drawableMocks.Add(drawableMock);

				manager.AddDrawable(drawableMock.Object);
			}

			manager.Draw(new GameTime());

			drawingServiceMock.Verify(d => d.BeginDraw(It.Is<Matrix?>(e => e.HasValue), null), Times.Once);
			drawingServiceMock.Verify(d => d.EndDraw(), Times.Once);

			foreach (var mock in drawableMocks)
				mock.Verify(d => d.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Once);
		}

		[Fact]
		public void Draw_ShouldDeferNewLayerUntilNextFrame_WhenAddedMidFrame()
		{
			var drawingServiceMock = new Mock<IDrawingService>();
			var manager = this.CreateManager(new DrawContext(drawingServiceMock.Object, null!, null!));

			var newDrawableMock = new Mock<IAmDrawable>();
			newDrawableMock.SetupGet(d => d.DrawLayer).Returns(2);

			var addingDrawable = new SelfAddingDrawable(manager, newDrawableMock.Object) { DrawLayer = 1 };

			manager.AddDrawable(addingDrawable);

			manager.Draw(new GameTime());
			newDrawableMock.Verify(d => d.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Never);

			manager.Draw(new GameTime());
			newDrawableMock.Verify(d => d.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Once);
		}

		[Fact]
		public void Draw_ShouldRespectLayerOrdering_WhenDrawing()
		{
			var drawingServiceMock = new Mock<IDrawingService>();
			var manager = this.CreateManager(new DrawContext(drawingServiceMock.Object, null!, null!));

			var callOrder = new List<int>();

			var drawable1 = new Mock<IAmDrawable>();
			drawable1.SetupGet(d => d.DrawLayer).Returns(1);
			drawable1.Setup(d => d.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()))
					 .Callback(() => callOrder.Add(1));

			var drawable2 = new Mock<IAmDrawable>();
			drawable2.SetupGet(d => d.DrawLayer).Returns(2);
			drawable2.Setup(d => d.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>()))
					 .Callback(() => callOrder.Add(2));

			manager.AddDrawable(drawable2.Object);
			manager.AddDrawable(drawable1.Object);

			manager.Draw(new GameTime());

			Assert.Equal(new[] { 1, 2 }, callOrder);
		}

		[Fact]
		public void Draw_ShouldBeginAndEndEvenWhenNoDrawablesPresent()
		{
			var drawingServiceMock = new Mock<IDrawingService>();
			var manager = this.CreateManager(new DrawContext(drawingServiceMock.Object, null!, null!));

			manager.Draw(new GameTime());

			drawingServiceMock.Verify(d => d.BeginDraw(It.Is<Matrix?>(e => e.HasValue), null), Times.Once);
			drawingServiceMock.Verify(d => d.EndDraw(), Times.Once);
		}

		[Fact]
		public void Draw_BeginsWithTheCameraTransform()
		{
			var drawingServiceMock = new Mock<IDrawingService>();
			var camera = CreateCamera(100, 50);
			camera.Zoom = 2;
			var manager = this.CreateManager(new DrawContext(drawingServiceMock.Object, null!, null!), camera: camera);
			var expectedTransform = camera.Transform;

			manager.Draw(new GameTime());

			drawingServiceMock.Verify(d => d.BeginDraw(expectedTransform, null), Times.Once);
			drawingServiceMock.Verify(d => d.BeginDraw(null, It.IsAny<RasterizerState?>()), Times.Never);
		}
	}
}