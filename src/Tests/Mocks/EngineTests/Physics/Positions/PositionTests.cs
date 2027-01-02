using Engine.Physics.Positions.Models;
using Microsoft.Xna.Framework;

namespace EngineTests.Physics.Positions
{
	public sealed class PositionTests
	{
		[Fact]
		public void X_UpdatesTheCoordinates_KeepingY()
		{
			var position = new Position
			{
				Coordinates = new Vector2(1, 2),
				X = 10
			};

			Assert.Equal(new Vector2(10, 2), position.Coordinates);
		}

		[Fact]
		public void Y_UpdatesTheCoordinates_KeepingX()
		{
			var position = new Position
			{
				Coordinates = new Vector2(1, 2),
				Y = 20
			};

			Assert.Equal(new Vector2(1, 20), position.Coordinates);
		}

		[Fact]
		public void XAndY_ReadTheCoordinates()
		{
			var position = new Position { Coordinates = new Vector2(3, 4) };

			Assert.Equal(3, position.X);
			Assert.Equal(4, position.Y);
		}

		[Fact]
		public void Point_RoundsTheCoordinatesDown()
		{
			var position = new Position { Coordinates = new Vector2(3.9f, -4.2f) };

			Assert.Equal(new Point(3, -5), position.Point);
		}

		[Fact]
		public void ToModel_CopiesTheCoordinates()
		{
			var position = new Position { Coordinates = new Vector2(3.5f, 4.5f) };

			var model = position.ToModel();

			Assert.Equal(3.5f, model.X);
			Assert.Equal(4.5f, model.Y);
		}
	}
}
