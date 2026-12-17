using Engine.Cameras.Enums;
using Engine.Cameras.Models.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.Cameras.Models.Tasks
{
	/// <summary>
	/// Represents a camera task that leaves the camera where it is for a duration, such as to pause between pans.
	/// </summary>
	public sealed class HoldCameraTask : IAmACameraTask
	{
		/// <summary>
		/// The time since the task started, in milliseconds.
		/// </summary>
		private double _elapsedMilliseconds;

		/// <summary>
		/// Gets or sets how long to hold, in milliseconds.
		/// </summary>
		public required double DurationMilliseconds { get; set; }

		/// <inheritdoc />
		public IReadOnlyList<CameraControl> AllowedControls { get; } = [];

		/// <inheritdoc />
		public void Start(Camera camera)
		{
			this._elapsedMilliseconds = 0;
		}

		/// <inheritdoc />
		public bool Update(GameTime gameTime, Camera camera)
		{
			this._elapsedMilliseconds += gameTime.ElapsedGameTime.TotalMilliseconds;
			var result = this._elapsedMilliseconds >= this.DurationMilliseconds;

			return result;
		}

		/// <inheritdoc />
		public void Stop(Camera camera)
		{
		}
	}
}
