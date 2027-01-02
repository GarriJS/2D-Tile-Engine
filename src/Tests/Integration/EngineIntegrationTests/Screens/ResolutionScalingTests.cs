using Engine.Monogame;
using Engine.RunTime.Services.Contracts;
using Engine.Screens.Enums;
using Engine.Screens.Services;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Screens
{
	[Collection(EngineCollection.Name)]
	public sealed class ResolutionScalingTests(EngineHost engineHost)
	{
		/// <summary>
		/// Draws a frame at the game resolution through a screen service, with a red square at the game's top left and a blue
		/// one at its bottom right, each a tenth of the game's width, and reads back the window.
		/// </summary>
		/// <param name="gameResolution">The game resolution.</param>
		/// <param name="resolutionScaling">How the game is scaled up.</param>
		/// <returns>The window's pixels, reading across from the top left.</returns>
		private Color[] DrawScaledFrame(Point gameResolution, ResolutionScaling resolutionScaling)
		{
			var result = engineHost.Invoke(e =>
			{
				var graphicsDevice = e.GraphicsDevice;
				var drawingService = e.Services.GetRequiredService<IDrawingService>();
				using var screenService = new ScreenService(e.Services.GetRequiredService<IGraphicsDeviceService>(), drawingService, gameResolution, resolutionScaling);
				var squareSize = gameResolution.X / 10;

				screenService.BeginFrame();
				graphicsDevice.Clear(Background);
				drawingService.BeginDraw();
				drawingService.DrawRectangle(new Rectangle(0, 0, squareSize, squareSize), Color.Red);
				drawingService.DrawRectangle(new Rectangle(gameResolution.X - squareSize, gameResolution.Y - squareSize, squareSize, squareSize), Color.Blue);
				drawingService.EndDraw();
				screenService.EndFrame();

				var pixels = new Color[EngineHost.WindowWidth * EngineHost.WindowHeight];
				graphicsDevice.GetBackBufferData(pixels);

				return pixels;
			});

			return result;
		}

		private static Color GetPixel(Color[] pixels, int x, int y)
		{
			var result = pixels[(y * EngineHost.WindowWidth) + x];

			return result;
		}

		[SkippableFact]
		public void EndFrame_ScalesTheGameByAWholeNumber_AndCentersItBetweenBlackBars()
		{
			engineHost.SkipIfUnavailable();

			// 100 by 100 fits the 320 by 180 window once, so it sits at (110, 40) at its own size.
			var pixels = this.DrawScaledFrame(new Point(100, 100), ResolutionScaling.WholeNumber);

			Assert.Equal(Color.Red, GetPixel(pixels, 110, 40));
			Assert.Equal(Color.Red, GetPixel(pixels, 119, 49));
			Assert.Equal(Background, GetPixel(pixels, 150, 90));
			Assert.Equal(Color.Blue, GetPixel(pixels, 209, 139));
			Assert.Equal(Color.Black, GetPixel(pixels, 109, 40));
			Assert.Equal(Color.Black, GetPixel(pixels, 0, 0));
			Assert.Equal(Color.Black, GetPixel(pixels, 210, 139));
		}

		[SkippableFact]
		public void EndFrame_DoublesEveryGamePixel_WhenTheWindowIsTwiceTheGame()
		{
			engineHost.SkipIfUnavailable();

			var pixels = this.DrawScaledFrame(new Point(160, 90), ResolutionScaling.WholeNumber);

			// The 16 pixel red square is drawn 32 pixels wide, and nothing is left for bars.
			Assert.Equal(Color.Red, GetPixel(pixels, 0, 0));
			Assert.Equal(Color.Red, GetPixel(pixels, 31, 31));
			Assert.Equal(Background, GetPixel(pixels, 32, 32));
			Assert.Equal(Color.Blue, GetPixel(pixels, 319, 179));
		}

		[SkippableFact]
		public void EndFrame_FillsTheWindowsHeight_WhenFitting()
		{
			engineHost.SkipIfUnavailable();

			// 100 by 100 fits 1.8 times, so it is drawn 180 by 180 at (70, 0).
			var pixels = this.DrawScaledFrame(new Point(100, 100), ResolutionScaling.Fit);

			Assert.Equal(Color.Red, GetPixel(pixels, 75, 5));
			Assert.Equal(Color.Black, GetPixel(pixels, 69, 5));
			Assert.Equal(Color.Blue, GetPixel(pixels, 245, 175));
			Assert.Equal(Color.Black, GetPixel(pixels, 250, 175));
		}
	}
}
