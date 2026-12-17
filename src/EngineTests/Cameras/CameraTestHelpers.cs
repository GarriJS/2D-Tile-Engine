using Engine.Cameras.Enums;
using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Physics.Models;
using Engine.Physics.Models.SubAreas;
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
			var position = new Position
			{
				Coordinates = new Vector2(centerX, centerY),
			};
			var viewport = new SubArea
			{
				Width = 800,
				Height = 600,
			};
			var result = new Camera
			{
				Position = position,
				Viewport = viewport,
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

		/// <summary>
		/// A control context that cannot control the camera.
		/// </summary>
		internal sealed class PlainControlContext : ControlContext
		{
			public override void Initialize()
			{
			}

			public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
			{
			}
		}

		/// <summary>
		/// A control context that moves, zooms and rotates the camera by fixed amounts each frame.
		/// </summary>
		internal sealed class CameraControlContext : ControlContext, ICanMoveTheCamera, ICanZoomTheCamera, ICanRotateTheCamera
		{
			public Vector2 Movement { get; set; }

			public float ZoomFactor { get; set; } = 1;

			public float RotationChange { get; set; }

			public override void Initialize()
			{
			}

			public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
			{
			}

			public Vector2 GetCameraMovement(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera) => this.Movement;

			public float GetCameraZoomFactor(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera) => this.ZoomFactor;

			public float GetCameraRotationChange(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera) => this.RotationChange;
		}

		/// <summary>
		/// A camera task that records what is called on it and finishes after a number of updates.
		/// </summary>
		internal sealed class RecordingTask(string name, List<string> calls, int updatesToFinish = int.MaxValue, IReadOnlyList<CameraControl>? allowedControls = null) : IAmACameraTask
		{
			private int _updates;

			public IReadOnlyList<CameraControl> AllowedControls { get; } = allowedControls ?? [];

			public void Start(Camera camera)
			{
				calls.Add($"{name} start");
			}

			public bool Update(GameTime gameTime, Camera camera)
			{
				calls.Add($"{name} update");
				this._updates++;

				return this._updates >= updatesToFinish;
			}

			public void Stop(Camera camera)
			{
				calls.Add($"{name} stop");
			}
		}
	}
}
