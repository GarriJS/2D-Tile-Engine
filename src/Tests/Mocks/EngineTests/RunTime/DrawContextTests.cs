using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.RunTime
{
	public sealed class DrawContextTests
	{
		[Fact]
		public void IsVisible_IsTrue_WhenTheVisibleAreaIsNotKnown()
		{
			var drawContext = CreateDrawContext(new Mock<IDrawingService>());

			var result = drawContext.IsVisible(new Rectangle(-5000, -5000, 1, 1));

			Assert.True(result);
		}

		[Theory]
		[InlineData(50, 50, 10, 10)]
		[InlineData(-5, -5, 10, 10)]
		[InlineData(95, 95, 10, 10)]
		public void IsVisible_IsTrue_WhenTheBoundsOverlapTheVisibleArea(int x, int y, int width, int height)
		{
			var drawContext = CreateDrawContext(new Mock<IDrawingService>());
			drawContext.VisibleArea = new Rectangle(0, 0, 100, 100);

			var result = drawContext.IsVisible(new Rectangle(x, y, width, height));

			Assert.True(result);
		}

		[Theory]
		[InlineData(100, 0, 10, 10)]
		[InlineData(0, 100, 10, 10)]
		[InlineData(-10, 0, 10, 10)]
		[InlineData(500, 500, 10, 10)]
		public void IsVisible_IsFalse_WhenTheBoundsAreOutsideOrOnlyTouchTheEdge(int x, int y, int width, int height)
		{
			var drawContext = CreateDrawContext(new Mock<IDrawingService>());
			drawContext.VisibleArea = new Rectangle(0, 0, 100, 100);

			var result = drawContext.IsVisible(new Rectangle(x, y, width, height));

			Assert.False(result);
		}
	}
}
