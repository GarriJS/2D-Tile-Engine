using Engine.DiskModels.Physics;
using Engine.Physics.Collisions.Models;
using Microsoft.Xna.Framework;
using static EngineTests.Physics.Collisions.CollisionTestHelpers;

namespace EngineTests.Physics.Collisions
{
	public class CollisionAreaCollectionTests
	{
		private static CollisionAreaCollection CreateTestCollection()
		{
			var result = new CollisionAreaCollection
			{
				CollisionAreas = [CreateSimpleArea(10, 10, "first"), CreateOffsetArea(20, 5, 10, 30, "second")],
			};

			return result;
		}

		[Theory]
		[InlineData(105, 205, true)]
		[InlineData(125, 230, true)]
		[InlineData(115, 205, false)]
		public void Contains_IsTrue_OnlyInsideAnArea_PlacedAtTheLocation(float x, float y, bool expected)
		{
			var collection = CreateTestCollection();

			var result = collection.Contains(new Vector2(100, 200), new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void ToModel_SavesEveryArea()
		{
			var collection = CreateTestCollection();

			var model = collection.ToModel();

			Assert.Equal(["first", "second"], model.CollisionAreas!.Select(e => ((TestCollisionTypeModel)e.CollisionType).Name));
			Assert.IsType<SimpleCollisionAreaModel>(model.CollisionAreas![0]);
			var secondModel = Assert.IsType<OffsetCollisionAreaModel>(model.CollisionAreas[1]);
			Assert.Equal((20f, 5f), (secondModel.HorizontalOffset, secondModel.VerticalOffset));
		}
	}
}
