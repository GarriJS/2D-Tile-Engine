using Engine.Cameras.Enums;
using Engine.Cameras.Models.Contracts;
using Engine.Physics.Positions.Models.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.Cameras.Models.Tasks
{
	/// <summary>
	/// Represents a camera task that keeps a target at the center of the screen. It never finishes. While it runs, the active
	/// control context can zoom the camera.
	/// </summary>
	/// <remarks>
	/// When it resumes after being stopped, it puts back the zoom and rotation it had, so the camera changes at once unless a
	/// <see cref="ReturnCameraTask"/> was queued to blend back first.
	/// </remarks>
	public sealed class FollowCameraTask : IAmACameraTask, IHaveACameraDestination
	{
		/// <summary>
		/// The view when the task was last stopped, or null if it has not been stopped.
		/// </summary>
		private CameraView? _stoppedView;

		/// <summary>
		/// Gets or sets the target to follow.
		/// </summary>
		public required IHavePosition Target { get; set; }

		/// <summary>
		/// Gets or sets the world distance from the target's position to the center of the screen, such as half the target's
		/// size to center on it rather than on its corner.
		/// </summary>
		public Vector2 Offset { get; set; }

		/// <inheritdoc />
		public IReadOnlyList<CameraControl> AllowedControls { get; } = [CameraControl.Zoom];

		/// <inheritdoc />
		public void Start(Camera camera)
		{
			if (this._stoppedView is not CameraView stoppedView)
				return;

			camera.Zoom = stoppedView.Zoom;
			camera.Rotation = stoppedView.Rotation;
		}

		/// <inheritdoc />
		public bool Update(GameTime gameTime, Camera camera)
		{
			camera.Position.Coordinates = this.GetCenter();

			return false;
		}

		/// <inheritdoc />
		public void Stop(Camera camera)
		{
			this._stoppedView = camera.GetView();
		}

		/// <inheritdoc />
		public CameraView GetDestination(Camera camera)
		{
			var center = this.GetCenter();
			var result = new CameraView
			{
				Center = center,
				Zoom = this._stoppedView?.Zoom ?? camera.Zoom,
				Rotation = this._stoppedView?.Rotation ?? camera.Rotation,
			};

			return result;
		}

		/// <summary>
		/// Gets the world coordinates the camera should center on.
		/// </summary>
		/// <returns>The target's position plus the offset.</returns>
		private Vector2 GetCenter()
		{
			var result = this.Target.Position.Coordinates + this.Offset;

			return result;
		}
	}
}
