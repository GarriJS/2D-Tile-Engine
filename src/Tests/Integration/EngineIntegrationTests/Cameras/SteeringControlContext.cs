using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace EngineIntegrationTests.Cameras
{
	/// <summary>
	/// Represents a control context that steers the camera by fixed amounts each frame, set by the test, in place of a player
	/// pressing keys.
	/// </summary>
	public sealed class SteeringControlContext : ControlContext, ICanMoveTheCamera, ICanZoomTheCamera, ICanRotateTheCamera
	{
		/// <summary>
		/// Gets or sets how far to move the camera each frame, in screen pixels.
		/// </summary>
		public Vector2 Movement { get; set; } = Vector2.Zero;

		/// <summary>
		/// Gets or sets how much to zoom the camera each frame, where 1 leaves the zoom as it is.
		/// </summary>
		public float ZoomFactor { get; set; } = 1;

		/// <summary>
		/// Gets or sets how far to turn the camera each frame, in radians.
		/// </summary>
		public float RotationChange { get; set; } = 0;

		/// <inheritdoc />
		public Vector2 GetCameraMovement(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera)
		{
			var result = this.Movement;

			return result;
		}

		/// <inheritdoc />
		public float GetCameraZoomFactor(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera)
		{
			var result = this.ZoomFactor;

			return result;
		}

		/// <inheritdoc />
		public float GetCameraRotationChange(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera)
		{
			var result = this.RotationChange;

			return result;
		}

		/// <inheritdoc />
		public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
		}

		/// <inheritdoc />
		protected override void Initialize()
		{
		}
	}
}
