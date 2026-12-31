using Engine.Monogame;
using Microsoft.Xna.Framework;

namespace EngineTests.Monogame
{
	public sealed class VectorExtensionsTests
	{
		[Theory]
		[InlineData(3.7f, 4.2f, 3, 4)]
		[InlineData(-0.5f, -1.5f, -1, -2)]
		[InlineData(-2f, 0f, -2, 0)]
		public void ToPixelPoint_RoundsDown(float x, float y, int expectedX, int expectedY)
		{
			var coordinates = new Vector2(x, y);

			var result = coordinates.ToPixelPoint();

			Assert.Equal(new Point(expectedX, expectedY), result);
		}

		[Fact]
		public void ToPixelRectangle_RoundsNegativeEdgesDown()
		{
			var topLeft = new Vector2(-0.5f, -3.25f);

			var result = topLeft.ToPixelRectangle(new Vector2(10, 5));

			Assert.Equal(new Rectangle(-1, -4, 10, 5), result);
		}

		[Fact]
		public void ToPixelRectangle_KeepsTouchingAreasTouching()
		{
			var size = new Vector2(10.6f, 4);
			var left = new Vector2(0.5f, 0);
			var right = left + new Vector2(size.X, 0);

			var leftRectangle = left.ToPixelRectangle(size);
			var rightRectangle = right.ToPixelRectangle(size);

			Assert.Equal(leftRectangle.Right, rightRectangle.Left);
		}
	}
}
