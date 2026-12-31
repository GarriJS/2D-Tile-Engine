using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace EngineTests.Cameras
{
	/// <summary>
	/// A control context that moves, zooms and rotates the camera by fixed amounts each frame.
	/// </summary>
	public sealed class CameraControlContext : ControlContext, ICanMoveTheCamera, ICanZoomTheCamera, ICanRotateTheCamera
	{
		public Vector2 Movement { get; set; }

		public float ZoomFactor { get; set; } = 1;

		public float RotationChange { get; set; }

		protected override void Initialize()
		{
		}

		public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
		}

		public Vector2 GetCameraMovement(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera) => this.Movement;

		public float GetCameraZoomFactor(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera) => this.ZoomFactor;

		public float GetCameraRotationChange(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera) => this.RotationChange;
	}
}
