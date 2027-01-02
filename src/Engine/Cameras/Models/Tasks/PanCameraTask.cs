using Engine.Cameras.Enums;
using Engine.Cameras.Models.Contracts;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Engine.Cameras.Models.Tasks
{
	/// <summary>
	/// Represents a camera task that blends the camera from wherever it is when the task starts to a view, over a duration.
	/// </summary>
	public sealed class PanCameraTask : IAmACameraTask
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
		/// Gets or sets the view to end at.
		/// </summary>
		public required CameraView Destination { get; set; }

		/// <summary>
		/// Gets or sets how long the pan takes, in milliseconds. A duration of 0 or less moves the camera at once.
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
			var view = CameraView.Blend(startView, this.Destination, easedProgress);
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
