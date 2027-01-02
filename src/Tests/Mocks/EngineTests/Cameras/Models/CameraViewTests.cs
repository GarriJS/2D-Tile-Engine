using Engine.Cameras.Models;
using Microsoft.Xna.Framework;
using static EngineTests.Cameras.CameraTestHelpers;

namespace EngineTests.Cameras.Models
{
	public sealed class CameraViewTests
	{
		[Fact]
		public void Blend_IsHalfWayBetween_AtHalf()
		{
			var from = View(0, 0, zoom: 1);
			var to = View(100, 50, zoom: 3);

			var result = CameraView.Blend(from, to, 0.5f);

			Assert.Equal(new Vector2(50, 25), result.Center);
			Assert.Equal(2, result.Zoom);
		}

		[Fact]
		public void Blend_TurnsTheShortWayRound()
		{
			var from = View(0, 0, rotation: 3);
			var to = View(0, 0, rotation: -3);

			var result = CameraView.Blend(from, to, 0.5f);

			// The short way from 3 to -3 passes through π, not through 0.
			Assert.InRange(MathF.Abs(result.Rotation), MathHelper.Pi - 0.001f, MathHelper.Pi + 0.001f);
		}
	}
}
