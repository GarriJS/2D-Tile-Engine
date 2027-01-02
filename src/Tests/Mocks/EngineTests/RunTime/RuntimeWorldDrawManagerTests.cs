using Engine.Cameras.Models;
using Engine.Cameras.Services.Contracts;
using Engine.RunTime.Managers;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.Cameras.CameraTestHelpers;

namespace EngineTests.RunTime
{
	/// <remarks>The drawing code shared with the overlaid draw manager is tested in <see cref="RuntimeDrawManagerTests"/>.</remarks>
	[Collection(GameCollection.Name)]
	public sealed class RuntimeWorldDrawManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private RuntimeWorldDrawManager CreateManager(DrawContext? drawContext = null, Camera? camera = null)
		{
			drawContext ??= new DrawContext(new Mock<IDrawingService>().Object, null!, null!);
			camera ??= CreateCamera();
			var cameraService = new Mock<ICameraService>();
			cameraService.SetupGet(e => e.Camera).Returns(camera);
			var manager = new RuntimeWorldDrawManager(this.Game, drawContext, cameraService.Object);
			manager.Initialize();

			return manager;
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

		[Fact]
		public void Draw_DrawsWithTheCamerasVisibleArea()
		{
			var drawContext = new DrawContext(new Mock<IDrawingService>().Object, null!, null!);
			var camera = CreateCamera(100, 50);
			var manager = this.CreateManager(drawContext, camera);
			var expectedVisibleArea = camera.VisibleArea;
			Rectangle? visibleAreaWhileDrawing = null;
			manager.AddDrawable(new TestDrawable("a", 1, [], () => visibleAreaWhileDrawing = drawContext.VisibleArea));

			manager.Draw(new GameTime());

			Assert.Equal(expectedVisibleArea, visibleAreaWhileDrawing);
		}
	}
}
