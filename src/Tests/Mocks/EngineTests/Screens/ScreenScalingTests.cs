using Engine.Screens;
using Engine.Screens.Enums;
using Microsoft.Xna.Framework;

namespace EngineTests.Screens
{
	public sealed class ScreenScalingTests
	{
		private static readonly Point GameSize = new(320, 180);

		[Theory]
		[InlineData(ResolutionScaling.WholeNumber)]
		[InlineData(ResolutionScaling.Fit)]
		public void GetGameArea_FillsTheWindow_WhenItIsAnExactMultiple(ResolutionScaling resolutionScaling)
		{
			var result = ScreenScaling.GetGameArea(new Point(640, 360), GameSize, resolutionScaling);

			Assert.Equal(new Rectangle(0, 0, 640, 360), result);
		}

		[Fact]
		public void GetGameArea_ScalesByTheLargestWholeNumber_AndCentersIt()
		{
			var result = ScreenScaling.GetGameArea(new Point(800, 600), GameSize, ResolutionScaling.WholeNumber);

			Assert.Equal(new Rectangle(80, 120, 640, 360), result);
		}

		[Fact]
		public void GetGameArea_FallsBackToFit_WhenTheWindowIsSmallerThanTheGame()
		{
			var result = ScreenScaling.GetGameArea(new Point(200, 100), GameSize, ResolutionScaling.WholeNumber);

			Assert.Equal(new Rectangle(11, 0, 178, 100), result);
		}

		[Theory]
		[InlineData(800, 600, 0, 75, 800, 450)]
		[InlineData(400, 800, 0, 287, 400, 225)]
		public void GetGameArea_FitsAsLargeAsTheShapeAllows(int windowWidth, int windowHeight, int x, int y, int width, int height)
		{
			var result = ScreenScaling.GetGameArea(new Point(windowWidth, windowHeight), GameSize, ResolutionScaling.Fit);

			Assert.Equal(new Rectangle(x, y, width, height), result);
		}

		[Fact]
		public void GetGameArea_IsEmpty_WhenTheWindowHasNoSize()
		{
			var result = ScreenScaling.GetGameArea(Point.Zero, GameSize, ResolutionScaling.WholeNumber);

			Assert.Equal(Rectangle.Empty, result);
		}

		[Theory]
		[InlineData(80, 120, 0, 0)]
		[InlineData(400, 300, 160, 90)]
		[InlineData(720, 480, 320, 180)]
		[InlineData(0, 0, -40, -60)]
		public void WindowToGame_TurnsAWindowPointIntoAGamePixel(float windowX, float windowY, float gameX, float gameY)
		{
			var gameArea = new Rectangle(80, 120, 640, 360);

			var result = ScreenScaling.WindowToGame(new Vector2(windowX, windowY), gameArea, GameSize);

			Assert.Equal(new Vector2(gameX, gameY), result);
		}

		[Fact]
		public void WindowToGame_LeavesThePoint_WhenTheGameAreaIsEmpty()
		{
			var result = ScreenScaling.WindowToGame(new Vector2(5, 6), Rectangle.Empty, GameSize);

			Assert.Equal(new Vector2(5, 6), result);
		}
	}
}
