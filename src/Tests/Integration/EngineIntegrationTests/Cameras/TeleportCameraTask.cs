using Engine.Cameras.Enums;
using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineIntegrationTests.Cameras
{
	/// <summary>
	/// Represents a camera task that moves the camera to a point and finishes in the same update, so the task before it
	/// resumes in that frame.
	/// </summary>
	/// <param name="destination">The world point the camera is centered on.</param>
	public sealed class TeleportCameraTask(Vector2 destination) : IAmACameraTask
	{
		/// <inheritdoc />
		public IReadOnlyList<CameraControl> AllowedControls { get; } = [];

		/// <summary>
		/// Gets a value indicating whether the task has moved the camera.
		/// </summary>
		public bool HasRun { get; private set; }

		/// <inheritdoc />
		public void Start(Camera camera)
		{
		}

		/// <inheritdoc />
		/// <remarks>Always finishes.</remarks>
		public bool Update(GameTime gameTime, Camera camera)
		{
			camera.Position.Coordinates = destination;
			this.HasRun = true;

			return true;
		}

		/// <inheritdoc />
		public void Stop(Camera camera)
		{
		}
	}
}
