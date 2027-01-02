using Engine.Physics.Areas;
using Microsoft.Xna.Framework;

namespace EngineTests.Physics.Areas
{
	public sealed class AreaGeometryTests
	{
		[Theory]
		[InlineData(0, 0, true)]
		[InlineData(9.9f, 9.9f, true)]
		[InlineData(10, 5, false)]
		[InlineData(5, 10, false)]
		[InlineData(-0.1f, 5, false)]
		public void Contains_IncludesTheLeftAndTopEdges_ButNotTheRightAndBottom(float x, float y, bool expected)
		{
			var result = AreaGeometry.Contains(Vector2.Zero, new Vector2(10, 10), new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Theory]
		[InlineData(5, 5, true)]
		[InlineData(-9.5f, 0, true)]
		[InlineData(10, 0, false)]
		[InlineData(0, 10, false)]
		[InlineData(-10, 0, false)]
		[InlineData(0, -10, false)]
		[InlineData(20, 20, false)]
		public void Overlaps_IsTrue_OnlyWhenTheAreasShareMoreThanAnEdge(float x, float y, bool expected)
		{
			var size = new Vector2(10, 10);

			var result = AreaGeometry.Overlaps(Vector2.Zero, size, new Vector2(x, y), size);

			Assert.Equal(expected, result);
		}

		[Fact]
		public void Overlaps_IsTrue_WhenOneAreaIsInsideTheOther()
		{
			var result = AreaGeometry.Overlaps(Vector2.Zero, new Vector2(100, 100), new Vector2(40, 40), new Vector2(5, 5));

			Assert.True(result);
		}
	}
}
