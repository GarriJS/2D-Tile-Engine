using Engine.Cameras.Enums;
using Engine.Cameras.Models.Contracts;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Engine.Cameras.Models.Tasks
{
	/// <summary>
	/// Represents a camera task that blends the camera back to where a task would put it, over a duration. Queue it last so the
	/// base task takes over smoothly rather than at once.
	/// </summary>
	/// <remarks>
	/// The destination is asked for again every frame, so a moving target is met exactly when the task finishes. It should be
	/// the base task. If the base task is replaced while this task is queued, the camera still returns to the old one.
	/// </remarks>
	public sealed class ReturnCameraTask : IAmACameraTask
	{
		/// <summary>
		/// The view when the task started.
		/// </summary>
		private CameraView? _startView;

		/// <summary>
		/// The time since the task started, in milliseconds.
		/// </summary>
		private double _elapsedMilliseconds;

		/// <summary>
		/// Gets or sets the task that knows the view to return to, usually the base task.
		/// </summary>
		public required IHaveACameraDestination Destination { get; set; }

		/// <summary>
		/// Gets or sets how long the return takes, in milliseconds. A duration of 0 or less returns at once.
		/// </summary>
		public required double DurationMilliseconds { get; set; }

		/// <summary>
		/// Gets or sets the easing, which turns the share of the duration passed into the share of the way travelled, both from
		/// 0 to 1, or null to travel at a steady speed.
		/// </summary>
		public Func<float, float>? Easing { get; set; }

		/// <inheritdoc />
		public IReadOnlyList<CameraControl> AllowedControls { get; } = [];

		/// <inheritdoc />
		public void Start(Camera camera)
		{
			this._startView = camera.GetView();
			this._elapsedMilliseconds = 0;
		}

		/// <inheritdoc />
		public bool Update(GameTime gameTime, Camera camera)
		{
			var startView = this._startView ??= camera.GetView();
			this._elapsedMilliseconds += gameTime.ElapsedGameTime.TotalMilliseconds;

			var progress = (0 >= this.DurationMilliseconds) ? 1 : (float)Math.Min(1, this._elapsedMilliseconds / this.DurationMilliseconds);
			var easedProgress = this.Easing?.Invoke(progress) ?? progress;
			var destination = this.Destination.GetDestination(camera);
			var view = CameraView.Blend(startView, destination, easedProgress);
			camera.SetView(view);
			var result = 1 <= progress;

			return result;
		}

		/// <inheritdoc />
		public void Stop(Camera camera)
		{
		}
	}
}
