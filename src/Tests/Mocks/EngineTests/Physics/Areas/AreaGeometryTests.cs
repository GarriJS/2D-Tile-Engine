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

		[Theory]
		[InlineData(5, 6, 5, 6, 5, 4)]
		[InlineData(-3, 2, 0, 2, 7, 8)]
		[InlineData(2, 2, 2, 2, 8, 8)]
		public void GetIntersection_IsTheBoxBothAreasCover(float otherX, float otherY, float x, float y, float width, float height)
		{
			var (topLeft, size) = AreaGeometry.GetIntersection(Vector2.Zero, new Vector2(10, 10), new Vector2(otherX, otherY), new Vector2(10, 10));

			Assert.Equal(new Vector2(x, y), topLeft);
			Assert.Equal(new Vector2(width, height), size);
		}

		[Fact]
		public void GetIntersection_IsTheSmallerArea_WhenItIsInsideTheOther()
		{
			var (topLeft, size) = AreaGeometry.GetIntersection(Vector2.Zero, new Vector2(10, 10), new Vector2(2, 3), new Vector2(4, 5));

			Assert.Equal(new Vector2(2, 3), topLeft);
			Assert.Equal(new Vector2(4, 5), size);
		}

		[Fact]
		public void GetIntersection_HasNoSize_WhenTheAreasDoNotOverlap()
		{
			var (_, size) = AreaGeometry.GetIntersection(Vector2.Zero, new Vector2(10, 10), new Vector2(20, 20), new Vector2(10, 10));

			Assert.Equal(Vector2.Zero, size);
		}

		[Theory]
		[InlineData(10, 0, 20, 0, -6, 0)]
		[InlineData(20, 0, 10, 0, 6, 0)]
		[InlineData(0, 10, 0, 20, 0, -6)]
		[InlineData(0, 20, 0, 10, 0, 6)]
		public void GetSeparation_MovesOutAlongTheShallowerAxis_AwayFromTheOther(float x, float y, float otherX, float otherY, float separationX, float separationY)
		{
			var topLeft = new Vector2(x, y);
			var otherTopLeft = new Vector2(otherX, otherY);
			var size = new Vector2(16, 16);
			var (_, intersectionSize) = AreaGeometry.GetIntersection(topLeft, size, otherTopLeft, size);

			var result = AreaGeometry.GetSeparation(topLeft, size, otherTopLeft, size, intersectionSize);

			Assert.Equal(new Vector2(separationX, separationY), result);
		}

		[Fact]
		public void GetSeparation_MovesUpOutOfAWideFloor()
		{
			var topLeft = new Vector2(0, 10);
			var size = new Vector2(16, 16);
			var floorTopLeft = new Vector2(-50, 20);
			var floorSize = new Vector2(200, 16);
			var (_, intersectionSize) = AreaGeometry.GetIntersection(topLeft, size, floorTopLeft, floorSize);

			var result = AreaGeometry.GetSeparation(topLeft, size, floorTopLeft, floorSize, intersectionSize);

			Assert.Equal(new Vector2(0, -6), result);
		}

		[Fact]
		public void GetSeparation_MovesHorizontallyLeft_WhenTheOverlapIsEqualAndTheCentersMatch()
		{
			var size = new Vector2(10, 10);

			var result = AreaGeometry.GetSeparation(Vector2.Zero, size, Vector2.Zero, size, size);

			Assert.Equal(new Vector2(-10, 0), result);
		}
	}
}
