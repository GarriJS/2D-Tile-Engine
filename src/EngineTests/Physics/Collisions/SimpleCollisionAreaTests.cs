using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models;
using Engine.Physics.Positions.Models;
using Microsoft.Xna.Framework;
using static EngineTests.Physics.Collisions.CollisionTestHelpers;

namespace EngineTests.Physics.Collisions
{
	public class SimpleCollisionAreaTests
	{
		[Fact]
		public void SimpleCollisionArea_MeasuresLikeItsArea()
		{
			var position = new Position { Coordinates = new Vector2(10, 20) };
			var collisionArea = CreateOffsetCollisionArea(position, 3, 4, 30, 40);

			Assert.Equal((30f, 40f), (collisionArea.Width, collisionArea.Height));
			Assert.Same(position, collisionArea.Position);
			Assert.Equal(new Rectangle(13, 24, 30, 40), collisionArea.Bounds);
		}

		[Theory]
		[InlineData(13, 24, true)]
		[InlineData(42, 63, true)]
		[InlineData(10, 20, false)]
		[InlineData(43, 24, false)]
		public void Contains_TestsTheCoordinate_AgainstTheOffsetArea(float x, float y, bool expected)
		{
			var collisionArea = CreateOffsetCollisionArea(new Position { Coordinates = new Vector2(10, 20) }, 3, 4, 30, 40);

			var result = collisionArea.Contains(new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void ToModel_SavesASimpleArea_AsASimpleAreaModel()
		{
			var collisionArea = CreateCollisionArea(10, 20, 30, 40, "water");

			var model = collisionArea.ToModel();

			var areaModel = Assert.IsType<SimpleAreaModel>(model.Area);
			Assert.Equal((30f, 40f), (areaModel.Width, areaModel.Height));
			Assert.Equal((10f, 20f), (areaModel.Position.X, areaModel.Position.Y));
			Assert.Equal("water", Assert.IsType<TestCollisionTypeModel>(model.CollisionType).Name);
		}

		[Fact]
		public void ToModel_SavesAnOffsetArea_AsAnOffsetAreaModel()
		{
			var collisionArea = CreateOffsetCollisionArea(new Position { Coordinates = Vector2.Zero }, 3, 4, 30, 40);

			var model = collisionArea.ToModel();

			var areaModel = Assert.IsType<OffsetAreaModel>(model.Area);
			Assert.Equal((3f, 4f), (areaModel.HorizontalOffset, areaModel.VerticalOffset));
		}

		[Fact]
		public void Area_CanBeAnOffsetArea()
		{
			var collisionArea = CreateOffsetCollisionArea(new Position { Coordinates = Vector2.Zero }, 3, 4, 30, 40);

			Assert.IsType<OffsetArea>(collisionArea.Area);
		}

		[Fact]
		public void AreaAndCollisionArea_SharingTheOwnersPosition_MoveWithIt()
		{
			var position = new Position { Coordinates = new Vector2(10, 20) };
			var area = new SimpleArea { Width = 32, Height = 64, Position = position };
			var collisionArea = CreateOffsetCollisionArea(position, 6, 54, 20, 10);

			position.Coordinates += new Vector2(100, 0);

			Assert.Equal(new Vector2(110, 20), area.TopLeft);
			Assert.Equal(new Vector2(116, 74), collisionArea.Area.TopLeft);
		}
	}
}
