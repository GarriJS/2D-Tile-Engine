using Engine.DiskModels.Physics;
using Engine.Physics.Positions.Services;
using Microsoft.Xna.Framework;

namespace EngineTests.Physics.Positions
{
	public sealed class PositionServiceTests
	{
		[Fact]
		public void GetPositionFromModel_CopiesTheCoordinates()
		{
			var service = new PositionService();

			var result = service.GetPositionFromModel(new PositionModel { X = 1.5f, Y = -2.5f });

			Assert.Equal(new Vector2(1.5f, -2.5f), result.Coordinates);
		}

		[Fact]
		public void GetPositionFromModel_ReturnsANewPositionEachTime()
		{
			var service = new PositionService();
			var model = new PositionModel { X = 1, Y = 2 };

			var first = service.GetPositionFromModel(model);
			var second = service.GetPositionFromModel(model);

			Assert.NotSame(first, second);
		}

		[Fact]
		public void GetPositionFromModel_Throws_WhenTheModelIsNull()
		{
			var service = new PositionService();

			_ = Assert.Throws<ArgumentNullException>(() => service.GetPositionFromModel(null!));
		}
	}
}
