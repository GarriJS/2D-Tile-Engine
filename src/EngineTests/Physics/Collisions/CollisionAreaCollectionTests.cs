using Engine.DiskModels.Physics;
using Engine.Physics.Collisions.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Physics.Collisions.CollisionTestHelpers;
using static EngineTests.RunTime.DrawingTestHelpers;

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
		public void Draw_OutlinesEveryAreaPlacedAtTheLocationAndOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var collection = CreateTestCollection();

			collection.Draw(CreateGameTime(16), CreateDrawContext(drawingService), new Vector2(100, 200), Color.White, new Vector2(1, 2));

			VerifyOutlinesDrawn(drawingService, Color.White, new Rectangle(101, 202, 10, 10), new Rectangle(121, 207, 10, 30));
		}

		[Fact]
		public void DrawDebug_OutlinesEveryAreaPlacedAtTheLocationAndOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var collection = CreateTestCollection();

			collection.DrawDebug(CreateGameTime(16), CreateDrawContext(drawingService), new Vector2(100, 200), Color.Red, new Vector2(1, 2));

			VerifyOutlinesDrawn(drawingService, Color.Red, new Rectangle(101, 202, 10, 10), new Rectangle(121, 207, 10, 30));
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
