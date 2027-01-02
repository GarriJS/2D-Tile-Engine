using Engine.RunTime.Services.Contracts;
using Engine.Screens.Enums;
using Engine.Screens.Services;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;

namespace EngineTests.Screens
{
	public sealed class ScreenServiceTests
	{
		private static ScreenService CreateService(Point? gameResolution)
		{
			var result = new ScreenService(new Mock<IGraphicsDeviceService>().Object, new Mock<IDrawingService>().Object, gameResolution, ResolutionScaling.WholeNumber);

			return result;
		}

		[Theory]
		[InlineData(0, 180)]
		[InlineData(320, -1)]
		public void Configure_Throws_WhenTheGameResolutionHasNoSize(int width, int height)
		{
			var service = CreateService(new Point(width, height));

			var exception = Assert.Throws<InvalidOperationException>(service.Configure);

			Assert.Contains("game resolution", exception.Message);
		}

		[Fact]
		public void Configure_Accepts_NoGameResolution()
		{
			var service = CreateService(null);

			var exception = Record.Exception(service.Configure);

			Assert.Null(exception);
		}

		[Fact]
		public void GameSize_IsTheGameResolution_WhenOneIsSet()
		{
			var service = CreateService(new Point(320, 180));

			Assert.True(service.IsScaling);
			Assert.Equal(new Point(320, 180), service.GameSize);
		}

		[Fact]
		public void WindowToGame_LeavesThePoint_WithoutAGameResolution()
		{
			var service = CreateService(null);

			var result = service.WindowToGame(new Vector2(12, 34));

			Assert.False(service.IsScaling);
			Assert.Equal(new Vector2(12, 34), result);
		}

		[Fact]
		public void BeginFrameAndEndFrame_DrawNothing_WithoutAGameResolution()
		{
			var drawingService = new Mock<IDrawingService>();
			var service = new ScreenService(new Mock<IGraphicsDeviceService>().Object, drawingService.Object, null, ResolutionScaling.WholeNumber);

			service.BeginFrame();
			service.EndFrame();

			drawingService.VerifyNoOtherCalls();
		}
	}
}
