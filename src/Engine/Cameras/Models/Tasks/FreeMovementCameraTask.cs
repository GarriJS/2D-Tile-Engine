using Engine.Cameras.Enums;
using Engine.Cameras.Models.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.Cameras.Models.Tasks
{
	/// <summary>
	/// Represents a camera task that leaves the camera to the active control context, which can move, zoom and rotate it. It
	/// never finishes.
	/// </summary>
	/// <remarks>
	/// When the task resumes after being stopped, it puts back the view it had, so the camera changes at once unless a
	/// <see cref="ReturnCameraTask"/> was queued to blend back first.
	/// </remarks>
	public sealed class FreeMovementCameraTask : IAmACameraTask, IHaveACameraDestination
	{
		/// <summary>
		/// The view when the task was last stopped, or null if it has not been stopped.
		/// </summary>
		private CameraView? _stoppedView;

		/// <inheritdoc />
		public IReadOnlyList<CameraControl> AllowedControls { get; } = [CameraControl.Move, CameraControl.Zoom, CameraControl.Rotate];

		/// <inheritdoc />
		public void Start(Camera camera)
		{
			if (this._stoppedView is not CameraView stoppedView)
				return;

			camera.SetView(stoppedView);
		}

		/// <inheritdoc />
		public bool Update(GameTime gameTime, Camera camera)
		{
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
			var result = this._stoppedView ?? camera.GetView();

			return result;
		}
	}
}
