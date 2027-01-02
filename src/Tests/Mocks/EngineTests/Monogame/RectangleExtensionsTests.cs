using Engine.Monogame;
using Microsoft.Xna.Framework;

namespace EngineTests.Monogame
{
	public sealed class RectangleExtensionsTests
	{
		[Fact]
		public void GetEdgeRectangles_ReturnsTopBottomLeftAndRightEdges()
		{
			var rectangle = new Rectangle(10, 20, 30, 40);

			var result = rectangle.GetEdgeRectangles(2).ToArray();

			Assert.Equal(
			[
				new Rectangle(10, 20, 30, 2),
				new Rectangle(10, 58, 30, 2),
				new Rectangle(10, 20, 2, 40),
				new Rectangle(38, 20, 2, 40),
			], result);
		}

		[Fact]
		public void GetEdgeRectangles_StaysInsideTheRectangle()
		{
			var rectangle = new Rectangle(10, 20, 30, 40);

			var result = rectangle.GetEdgeRectangles(1).ToArray();

			Assert.All(result, e => Assert.True(rectangle.Contains(e)));
		}
	}
}
