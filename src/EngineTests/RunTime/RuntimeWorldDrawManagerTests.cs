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
	/// <remarks>The drawing code shared with the overlaid draw manager is tested in <see cref="RuntimeDrawManagerTests"/>.</remarks>
	[Collection(GameCollection.Name)]
	public class RuntimeWorldDrawManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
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
		public void RemoveDrawable_RemovesThePrerenderFromTheGivenPreRenderService()
		{
			var preRenderService = new Mock<IPreRenderService>();
			var manager = this.CreateManager(preRenderService: preRenderService.Object);
			var drawableMock = new Mock<IAmDrawable>();
			var preRenderable = drawableMock.As<IAmPreRenderable>();
			manager.AddDrawable(drawableMock.Object);

			manager.RemoveDrawable(drawableMock.Object);

			preRenderService.Verify(e => e.RemovePrerender(preRenderable.Object), Times.Once);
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
