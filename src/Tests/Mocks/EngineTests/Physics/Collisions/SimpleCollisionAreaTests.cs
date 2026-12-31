using Engine.DiskModels.Physics;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Physics.Collisions.CollisionTestHelpers;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Physics.Collisions
{
	public class SimpleCollisionAreaTests
	{
		[Fact]
		public void SimpleCollisionAreaGetTopLeft_IsTheLocation()
		{
			var collisionArea = CreateSimpleArea(10, 20);

			Assert.Equal(new Vector2(3, 4), collisionArea.GetTopLeft(new Vector2(3, 4)));
		}

		[Fact]
		public void OffsetCollisionAreaGetTopLeft_MovesTheLocationByTheOffsets()
		{
			var collisionArea = CreateOffsetArea(5, -2, 10, 20);

			Assert.Equal(new Vector2(8, 2), collisionArea.GetTopLeft(new Vector2(3, 4)));
		}

		[Theory]
		[InlineData(13, 24, true)]
		[InlineData(42, 63, true)]
		[InlineData(10, 20, false)]
		[InlineData(43, 24, false)]
		public void Contains_TestsTheCoordinate_AgainstTheAreaPlacedAtTheLocation(float x, float y, bool expected)
		{
			var collisionArea = CreateOffsetArea(3, 4, 30, 40);

			var result = collisionArea.Contains(new Vector2(10, 20), new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void Draw_OutlinesTheAreaPlacedAtTheLocationAndOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var collisionArea = CreateOffsetArea(5, 7, 10, 20);

			collisionArea.Draw(CreateGameTime(16), CreateDrawContext(drawingService), new Vector2(100, 200), Color.White, new Vector2(1, 2));

			VerifyOutlineDrawn(drawingService, new Rectangle(106, 209, 10, 20), Color.White);
		}

		[Fact]
		public void DrawDebug_OutlinesTheAreaPlacedAtTheLocationAndOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var collisionArea = CreateOffsetArea(5, 7, 10, 20);

			collisionArea.DrawDebug(CreateGameTime(16), CreateDrawContext(drawingService), new Vector2(100, 200), Color.Red, new Vector2(1, 2));

			VerifyOutlineDrawn(drawingService, new Rectangle(106, 209, 10, 20), Color.Red);
		}

		[Fact]
		public void SimpleCollisionAreaToModel_SavesTheSizeAndType()
		{
			var collisionArea = CreateSimpleArea(30, 40, "water");

			var model = collisionArea.ToModel();

			Assert.Equal((30f, 40f), (model.Width, model.Height));
			Assert.Equal("water", Assert.IsType<TestCollisionTypeModel>(model.CollisionType).Name);
		}

		[Fact]
		public void OffsetCollisionAreaToModel_SavesTheOffsets()
		{
			var collisionArea = CreateOffsetArea(3, 4, 30, 40);

			var model = collisionArea.ToModel();

			Assert.IsType<OffsetCollisionAreaModel>(model);
			Assert.Equal((3f, 4f, 30f, 40f), (model.HorizontalOffset, model.VerticalOffset, model.Width, model.Height));
		}
	}
}
