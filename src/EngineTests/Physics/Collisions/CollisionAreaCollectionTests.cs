using Engine.DiskModels.Physics;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Positions.Models;
using Microsoft.Xna.Framework;
using static EngineTests.Physics.Collisions.CollisionTestHelpers;

namespace EngineTests.Physics.Collisions
{
	public class CollisionAreaCollectionTests
	{
		private static CollisionAreaCollection CreateTestCollection()
		{
			var result = CreateCollection(100, 200, CreatePart(0, 0, 10, 10, "first"), CreatePart(20, 5, 10, 30, "second"));

			return result;
		}

		[Fact]
		public void WidthAndHeight_ReachTheFurthestEdges_OfTheParts()
		{
			var collection = CreateTestCollection();

			Assert.Equal((30f, 35f), (collection.Width, collection.Height));
		}

		[Fact]
		public void WidthAndHeight_AreZero_WithNoParts()
		{
			var collection = new CollisionAreaCollection { Position = new Position { Coordinates = Vector2.Zero }, CollisionAreas = [] };

			Assert.Equal((0f, 0f), (collection.Width, collection.Height));
		}

		[Theory]
		[InlineData(105, 205, true)]
		[InlineData(125, 230, true)]
		[InlineData(115, 205, false)]
		public void Contains_IsTrue_OnlyInsideAPart(float x, float y, bool expected)
		{
			var collection = CreateTestCollection();

			var result = collection.Contains(new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void Contains_FollowsThePosition_WhenItMoves()
		{
			var collection = CreateTestCollection();

			collection.Position.Coordinates = Vector2.Zero;

			Assert.True(collection.Contains(new Vector2(25, 10)));
			Assert.False(collection.Contains(new Vector2(125, 210)));
		}

		[Fact]
		public void ToModel_SavesThePositionAndEveryPart()
		{
			var collection = CreateTestCollection();

			var model = collection.ToModel();

			Assert.Equal((100f, 200f), (model.Position.X, model.Position.Y));
			Assert.Equal(["first", "second"], model.CollisionAreas!.Select(e => ((TestCollisionTypeModel)e.CollisionType).Name));
			var secondSubAreaModel = Assert.IsType<OffsetSubAreaModel>(model.CollisionAreas![1].SubArea);
			Assert.Equal((20f, 5f), (secondSubAreaModel.HorizontalOffset, secondSubAreaModel.VerticalOffset));
		}
	}
}
