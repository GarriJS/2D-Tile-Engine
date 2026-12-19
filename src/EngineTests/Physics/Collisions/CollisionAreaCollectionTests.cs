using Engine.DiskModels.Physics;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Positions.Models;
using Microsoft.Xna.Framework;
using static EngineTests.Physics.Collisions.CollisionTestHelpers;

namespace EngineTests.Physics.Collisions
{
	public class CollisionAreaCollectionTests
	{
		private static CollisionAreaCollection CreateCollection()
		{
			var position = new Position { Coordinates = new Vector2(100, 200) };
			var result = new CollisionAreaCollection
			{
				Position = position,
				CollisionAreas =
				[
					CreateOffsetCollisionArea(position, 0, 0, 10, 10, "first"),
					CreateOffsetCollisionArea(position, 20, 5, 10, 30, "second"),
				],
			};

			return result;
		}

		[Fact]
		public void WidthAndHeight_ReachTheFurthestEdges_OfTheParts()
		{
			var collection = CreateCollection();

			Assert.Equal((30f, 35f), (collection.Width, collection.Height));
		}

		[Fact]
		public void WidthAndHeight_AreZero_WithNoParts()
		{
			var collection = new CollisionAreaCollection { Position = new Position { Coordinates = Vector2.Zero }, CollisionAreas = [] };

			Assert.Equal((0f, 0f), (collection.Width, collection.Height));
		}

		[Fact]
		public void Parts_FollowThePosition_WhenItMoves()
		{
			var collection = CreateCollection();

			collection.Position.Coordinates = new Vector2(0, 0);

			Assert.Equal(new Vector2(20, 5), collection.CollisionAreas[1].Area.TopLeft);
		}

		[Theory]
		[InlineData(105, 205, true)]
		[InlineData(125, 230, true)]
		[InlineData(115, 205, false)]
		public void Contains_IsTrue_OnlyInsideAPart(float x, float y, bool expected)
		{
			var collection = CreateCollection();

			var result = collection.Contains(new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void ToModel_SavesThePositionAndEveryPart()
		{
			var collection = CreateCollection();

			var model = collection.ToModel();

			Assert.Equal((100f, 200f), (model.Position.X, model.Position.Y));
			Assert.Equal(["first", "second"], model.CollisionAreas!.Select(e => ((TestCollisionTypeModel)e.CollisionType).Name));
			var secondAreaModel = Assert.IsType<OffsetAreaModel>(model.CollisionAreas![1].Area);
			Assert.Equal((20f, 5f), (secondAreaModel.HorizontalOffset, secondAreaModel.VerticalOffset));
		}
	}
}
