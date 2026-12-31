using Engine.Cameras.Models;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.Cameras
{
	/// <summary>
	/// Helpers shared by the camera tests.
	/// </summary>
	internal static class CameraTestHelpers
	{
		/// <summary>
		/// Creates an 800 by 600 camera centered on the given point.
		/// </summary>
		internal static Camera CreateCamera(float centerX = 400, float centerY = 300)
		{
			var center = new Vector2(centerX, centerY);
			var result = new Camera
			{
				Position =
				{
					Coordinates = center,
				},
				Viewport =
				{
					Width = 800,
					Height = 600,
				},
			};

			return result;
		}

		/// <summary>
		/// Creates a frame that took the given time.
		/// </summary>
		internal static GameTime Frame(double milliseconds)
		{
			var result = new GameTime(TimeSpan.Zero, TimeSpan.FromMilliseconds(milliseconds));

			return result;
		}

		/// <summary>
		/// Creates a control service whose active control context is the given one.
		/// </summary>
		internal static Mock<IControlService> CreateControlService(ControlContext? controlContext)
		{
			var result = new Mock<IControlService>();
			result.SetupGet(e => e.ControlContext).Returns(controlContext);

			return result;
		}

		/// <summary>
		/// Creates a view.
		/// </summary>
		internal static CameraView View(float x, float y, float zoom = 1, float rotation = 0)
		{
			var result = new CameraView
			{
				Center = new Vector2(x, y),
				Zoom = zoom,
				Rotation = rotation,
			};

			return result;
		}
	}
}
