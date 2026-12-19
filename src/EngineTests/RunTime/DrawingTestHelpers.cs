using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents helpers shared by the tests that draw.
	/// </summary>
	public static class DrawingTestHelpers
	{
		/// <summary>
		/// Creates a draw context whose services are the mocks.
		/// </summary>
		/// <param name="drawingService">The drawing service mock.</param>
		/// <param name="writingService">The writing service mock.</param>
		/// <returns>The draw context.</returns>
		public static DrawContext CreateDrawContext(Mock<IDrawingService> drawingService, Mock<IWritingService>? writingService = null)
		{
			var resolvedWritingService = writingService ?? new Mock<IWritingService>();
			var graphicsDeviceService = new Mock<IGraphicsDeviceService>();
			var result = new DrawContext(drawingService.Object, resolvedWritingService.Object, graphicsDeviceService.Object);

			return result;
		}

		/// <summary>
		/// Creates a game time.
		/// </summary>
		/// <param name="elapsedMilliseconds">The time since the last frame.</param>
		/// <param name="totalMilliseconds">The time since the game started.</param>
		/// <returns>The game time.</returns>
		public static GameTime CreateGameTime(double elapsedMilliseconds, double totalMilliseconds = 0)
		{
			var result = new GameTime(TimeSpan.FromMilliseconds(totalMilliseconds), TimeSpan.FromMilliseconds(elapsedMilliseconds));

			return result;
		}

		/// <summary>
		/// Verifies that the one pixel wide outline of the rectangle was drawn, and nothing else.
		/// </summary>
		/// <param name="drawingService">The drawing service mock.</param>
		/// <param name="outline">The rectangle that was outlined.</param>
		/// <param name="color">The color.</param>
		public static void VerifyOutlineDrawn(Mock<IDrawingService> drawingService, Rectangle outline, Color color)
		{
			VerifyOutlinesDrawn(drawingService, color, outline);
		}

		/// <summary>
		/// Verifies that the one pixel wide outline of each rectangle was drawn, and nothing else.
		/// </summary>
		/// <param name="drawingService">The drawing service mock.</param>
		/// <param name="color">The color.</param>
		/// <param name="outlines">The rectangles that were outlined.</param>
		public static void VerifyOutlinesDrawn(Mock<IDrawingService> drawingService, Color color, params Rectangle[] outlines)
		{
			foreach (var outline in outlines)
			{
				var top = new Rectangle(outline.X, outline.Y, outline.Width, 1);
				var bottom = new Rectangle(outline.X, outline.Bottom - 1, outline.Width, 1);
				var left = new Rectangle(outline.X, outline.Y, 1, outline.Height);
				var right = new Rectangle(outline.Right - 1, outline.Y, 1, outline.Height);

				drawingService.Verify(e => e.DrawRectangle(top, color), Times.Once);
				drawingService.Verify(e => e.DrawRectangle(bottom, color), Times.Once);
				drawingService.Verify(e => e.DrawRectangle(left, color), Times.Once);
				drawingService.Verify(e => e.DrawRectangle(right, color), Times.Once);
			}

			drawingService.Verify(e => e.DrawRectangle(It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(4 * outlines.Length));
		}
	}
}
