using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.RunTime
{
	public sealed class DrawableRectangleTests
	{
		private static DrawableRectangle CreateDrawableRectangle()
		{
			var result = new DrawableRectangle
			{
				DrawLayer = 0,
				Rectangle = new Rectangle(10, 10, 20, 20),
				Color = Color.Red,
				DebugColor = Color.Blue,
			};

			return result;
		}

		[Fact]
		public void Draw_FillsTheRectangle_WhenItIsVisible()
		{
			var drawingService = new Mock<IDrawingService>();
			var drawContext = CreateDrawContext(drawingService);
			drawContext.VisibleArea = new Rectangle(0, 0, 15, 15);

			CreateDrawableRectangle().Draw(CreateGameTime(16), drawContext);

			drawingService.Verify(e => e.DrawRectangle(new Rectangle(10, 10, 20, 20), Color.Red), Times.Once);
		}

		[Fact]
		public void Draw_DrawsNothing_WhenOutsideTheVisibleArea()
		{
			var drawingService = new Mock<IDrawingService>();
			var drawContext = CreateDrawContext(drawingService);
			drawContext.VisibleArea = new Rectangle(100, 100, 50, 50);

			CreateDrawableRectangle().Draw(CreateGameTime(16), drawContext);

			drawingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void DrawDebug_DrawsNothing_WhenOutsideTheVisibleArea()
		{
			var drawingService = new Mock<IDrawingService>();
			var drawContext = CreateDrawContext(drawingService);
			drawContext.VisibleArea = new Rectangle(100, 100, 50, 50);

			CreateDrawableRectangle().DrawDebug(CreateGameTime(16), drawContext);

			drawingService.VerifyNoOtherCalls();
		}
	}
}
