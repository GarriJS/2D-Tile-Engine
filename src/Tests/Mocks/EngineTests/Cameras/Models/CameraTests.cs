using Microsoft.Xna.Framework;
using static EngineTests.Cameras.CameraTestHelpers;

namespace EngineTests.Cameras.Models
{
	public sealed class CameraTests
	{
		private const float Tolerance = 0.001f;

		private static void AssertClose(Vector2 expected, Vector2 actual)
		{
			Assert.InRange(actual.X, expected.X - Tolerance, expected.X + Tolerance);
			Assert.InRange(actual.Y, expected.Y - Tolerance, expected.Y + Tolerance);
		}

		[Fact]
		public void WorldToScreen_PutsTheCenterInTheMiddleOfTheScreen()
		{
			var camera = CreateCamera(100, 50);

			var screenPoint = camera.WorldToScreen(new Vector2(100, 50));

			AssertClose(new Vector2(400, 300), screenPoint);
		}

		[Fact]
		public void WorldToScreen_KeepsTheWorldWhereItWas_WhenCenteredOnHalfTheScreen()
		{
			var camera = CreateCamera();

			var screenPoint = camera.WorldToScreen(new Vector2(25, 75));

			AssertClose(new Vector2(25, 75), screenPoint);
		}

		[Fact]
		public void WorldToScreen_ScalesDistancesByTheZoom()
		{
			var camera = CreateCamera(0, 0);
			camera.Zoom = 2;

			var screenPoint = camera.WorldToScreen(new Vector2(10, 5));

			AssertClose(new Vector2(420, 310), screenPoint);
		}

		[Theory]
		[InlineData(0f, 1f)]
		[InlineData(0.7f, 1.5f)]
		[InlineData(-2.5f, 0.5f)]
		public void ScreenToWorld_UndoesWorldToScreen(float rotation, float zoom)
		{
			var camera = CreateCamera(0, 0);
			camera.Rotation = rotation;
			camera.Zoom = zoom;
			var worldPoint = new Vector2(123, -45);

			var screenPoint = camera.WorldToScreen(worldPoint);
			var result = camera.ScreenToWorld(screenPoint);

			AssertClose(worldPoint, result);
		}

		[Fact]
		public void VisibleArea_IsTheScreenInWorldUnits_WhenNotRotated()
		{
			var camera = CreateCamera();
			camera.Zoom = 2;

			var visibleArea = camera.VisibleArea;

			Assert.Equal(new Rectangle(200, 150, 400, 300), visibleArea);
		}

		[Fact]
		public void VisibleArea_HoldsEveryCornerOfTheScreen_WhenRotated()
		{
			var camera = CreateCamera(0, 0);
			camera.Viewport.Width = 100;
			camera.Viewport.Height = 100;
			camera.Rotation = MathHelper.PiOver4;

			var visibleArea = camera.VisibleArea;

			// Half the diagonal of a 100 by 100 screen is about 70.7.
			Assert.Equal(new Rectangle(-71, -71, 142, 142), visibleArea);
		}

		[Fact]
		public void Rotation_StaysBetweenMinusPiAndPi()
		{
			var camera = CreateCamera();

			camera.Rotation = 3 * MathHelper.PiOver2;

			Assert.InRange(camera.Rotation, -MathHelper.PiOver2 - Tolerance, -MathHelper.PiOver2 + Tolerance);
		}

		[Fact]
		public void Zoom_StaysWithinItsLimits()
		{
			var camera = CreateCamera();

			camera.Zoom = 100;

			Assert.Equal(camera.MaximumZoom, camera.Zoom);
		}

		[Fact]
		public void MinimumZoom_RaisesTheMaximum_WhenSetAboveIt()
		{
			var camera = CreateCamera();
			camera.MaximumZoom = 2;

			camera.MinimumZoom = 5;

			Assert.Equal(5, camera.MinimumZoom);
			Assert.Equal(5, camera.MaximumZoom);
		}

		[Fact]
		public void MaximumZoom_LowersTheMinimum_WhenSetBelowIt()
		{
			var camera = CreateCamera();
			camera.MinimumZoom = 5;

			camera.MaximumZoom = 2;

			Assert.Equal(2, camera.MinimumZoom);
			Assert.Equal(2, camera.MaximumZoom);
		}

		[Fact]
		public void MinimumZoom_RaisesTheZoom_WhenSetAboveIt()
		{
			var camera = CreateCamera();
			camera.Zoom = 1;

			camera.MinimumZoom = 3;

			Assert.Equal(3, camera.Zoom);
		}

		[Fact]
		public void MaximumZoom_LowersTheZoom_WhenSetBelowIt()
		{
			var camera = CreateCamera();
			camera.Zoom = 4;

			camera.MaximumZoom = 2;

			Assert.Equal(2, camera.Zoom);
		}

		[Fact]
		public void ZoomLimits_CanBeSetInEitherOrder()
		{
			var camera = CreateCamera();

			camera.MinimumZoom = 20;
			camera.MaximumZoom = 30;

			Assert.Equal(20, camera.MinimumZoom);
			Assert.Equal(30, camera.MaximumZoom);
		}

		[Theory]
		[InlineData(0f)]
		[InlineData(-2f)]
		[InlineData(float.NaN)]
		public void MinimumZoom_StaysAboveZero_WhenSetToZeroBelowOrNotANumber(float limit)
		{
			var camera = CreateCamera();

			camera.MinimumZoom = limit;
			camera.Zoom = 0;

			Assert.True(0 < camera.MinimumZoom);
			Assert.True(0 < camera.Zoom);
		}

		[Theory]
		[InlineData(0f)]
		[InlineData(-2f)]
		[InlineData(float.NaN)]
		public void MaximumZoom_StaysAboveZero_WhenSetToZeroBelowOrNotANumber(float limit)
		{
			var camera = CreateCamera();

			camera.MaximumZoom = limit;

			Assert.True(0 < camera.MaximumZoom);
			Assert.True(0 < camera.MinimumZoom);
			Assert.True(0 < camera.Zoom);
		}

		[Fact]
		public void Zoom_ChangesNothing_WhenSetToNotANumber()
		{
			var camera = CreateCamera();
			camera.Zoom = 2;

			camera.Zoom = float.NaN;

			Assert.Equal(2, camera.Zoom);
		}

		[Fact]
		public void ZoomBy_ChangesNothing_ForAFactorThatIsNotANumber()
		{
			var camera = CreateCamera();
			camera.Zoom = 2;

			camera.ZoomBy(float.NaN);

			Assert.Equal(2, camera.Zoom);
		}

		[Theory]
		[InlineData(float.NaN)]
		[InlineData(float.PositiveInfinity)]
		[InlineData(float.NegativeInfinity)]
		public void Rotation_ChangesNothing_WhenSetToNotANumberOrInfinity(float rotation)
		{
			var camera = CreateCamera();
			camera.Rotation = 1;

			camera.Rotation = rotation;

			Assert.Equal(1, camera.Rotation);
		}

		[Theory]
		[InlineData(float.NaN)]
		[InlineData(float.PositiveInfinity)]
		public void RotateBy_ChangesNothing_ForAnAngleThatIsNotANumberOrInfinity(float angle)
		{
			var camera = CreateCamera();
			camera.Rotation = 1;

			camera.RotateBy(angle);

			Assert.Equal(1, camera.Rotation);
			Assert.False(float.IsNaN(camera.VisibleArea.Width));
		}

		[Fact]
		public void ZoomBy_ChangesNothing_ForAFactorOfZero()
		{
			var camera = CreateCamera();
			camera.Zoom = 2;

			camera.ZoomBy(0);

			Assert.Equal(2, camera.Zoom);
		}

		[Fact]
		public void MoveByScreenDistance_MovesUpTheScreen_WhateverTheRotationAndZoom()
		{
			var camera = CreateCamera(0, 0);
			camera.Rotation = MathHelper.PiOver2;
			camera.Zoom = 2;
			var worldPointAboveTheCenter = camera.ScreenToWorld(new Vector2(400, 290));

			camera.MoveByScreenDistance(new Vector2(0, -10));

			AssertClose(worldPointAboveTheCenter, camera.Position.Coordinates);
		}

		[Fact]
		public void KeepInsideWorldLimits_StopsTheViewAtTheEdge()
		{
			var camera = CreateCamera(-50, 500);
			camera.Viewport.Width = 200;
			camera.Viewport.Height = 100;
			camera.WorldLimits = new Rectangle(0, 0, 1000, 1000);

			camera.KeepInsideWorldLimits();

			AssertClose(new Vector2(100, 500), camera.Position.Coordinates);
		}

		[Fact]
		public void KeepInsideWorldLimits_CentersOnLimitsSmallerThanTheView()
		{
			var camera = CreateCamera();
			camera.WorldLimits = new Rectangle(0, 0, 100, 100);

			camera.KeepInsideWorldLimits();

			AssertClose(new Vector2(50, 50), camera.Position.Coordinates);
		}

		[Fact]
		public void GetView_IsNotChangedByLaterCameraChanges()
		{
			var camera = CreateCamera();
			var view = camera.GetView();

			camera.Position.Coordinates = new Vector2(1, 1);

			Assert.Equal(new Vector2(400, 300), view.Center);
		}
	}
}
