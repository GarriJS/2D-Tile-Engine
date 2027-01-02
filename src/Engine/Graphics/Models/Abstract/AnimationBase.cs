using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System;
using System.Linq;

namespace Engine.Graphics.Models.Abstract
{
	/// <summary>
	/// Represents a graphic that moves through image frames. Each frame shows for a set time, or for a new random time between
	/// a minimum and maximum each time a frame starts. Whether it is moving at all is up to the kind of animation.
	/// </summary>
	/// <remarks>
	/// The animation follows the game clock rather than counting its draws. Drawing it more than once in a frame does not
	/// play it faster, and an animation that was not drawn for a while catches up, by at most one loop, when it is drawn again.
	/// </remarks>
	public abstract class AnimationBase : IAmAGraphic
	{
		/// <summary>
		/// The game time the animation was last advanced to, or null before it is first drawn.
		/// </summary>
		private TimeSpan? _advancedTo;

		/// <summary>
		/// Gets or sets the state of the animation's own random numbers, which pick each frame's duration when the animation has
		/// a duration range.
		/// </summary>
		/// <remarks>
		/// The state is plain data, so the animation needs no service, and drawing one animation never changes another's
		/// durations. The same state always gives the same durations, and a state of zero works like any other.
		/// </remarks>
		public required uint RandomState { get; set; }

		/// <summary>
		/// Gets or sets the current frame index.
		/// </summary>
		public required int CurrentFrameIndex { get; set; }

		/// <summary>
		/// Gets or sets how long the current frame is shown, in milliseconds. When null, the animation never advances.
		/// </summary>
		public required int? CurrentFrameDuration { get; set; }

		/// <summary>
		/// Gets or sets the frame min duration in milliseconds.
		/// </summary>
		public required int? FrameMinDuration { get; set; }

		/// <summary>
		/// Gets or sets the frame max duration in milliseconds.
		/// </summary>
		public required int? FrameMaxDuration { get; set; }

		/// <summary>
		/// Gets or sets how long the current frame has been shown, in milliseconds.
		/// </summary>
		public required double ElapsedFrameDuration { get; set; }

		/// <inheritdoc />
		public SubArea Dimensions { get => this.CurrentFrame.Dimensions; }

		/// <summary>
		/// Gets the current frame.
		/// </summary>
		public IAmAImage CurrentFrame { get => this.Frames[this.CurrentFrameIndex]; }

		/// <summary>
		/// Gets or sets the frames.
		/// </summary>
		public required IAmAImage[] Frames { get; set; }

		/// <summary>
		/// Gets a value indicating whether the animation is moving through its frames.
		/// </summary>
		protected abstract bool IsPlaying { get; }

		/// <inheritdoc />
		public void SetDrawDimensions(SubArea dimensions)
		{
			foreach (var frame in this.Frames)
				frame.SetDrawDimensions(dimensions);
		}

		/// <inheritdoc />
		/// <remarks>Advances the animation to the game time first.</remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			this.AdvanceTo(gameTime);
			this.CurrentFrame.Draw(gameTime, drawContext, coordinates, color, offset);
		}

		/// <inheritdoc />
		/// <remarks>Advances the animation to the game time first. The origin is a share of the current frame's size.</remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, DrawTransform transform)
		{
			this.AdvanceTo(gameTime);
			this.CurrentFrame.Draw(gameTime, drawContext, coordinates, transform);
		}

		/// <summary>
		/// Starts the current frame over, so the next draw only counts the time of its own frame.
		/// </summary>
		protected void RestartFrame()
		{
			this.ElapsedFrameDuration = 0;
			this._advancedTo = null;
		}

		/// <summary>
		/// Advances the animation by the game time passed since it was last advanced.
		/// </summary>
		/// <remarks>
		/// The first time, and whenever the game clock is behind the animation, as it is for a new game, only the time of this
		/// frame is used.
		/// </remarks>
		/// <param name="gameTime">The game time.</param>
		private void AdvanceTo(GameTime gameTime)
		{
			var elapsed = gameTime.ElapsedGameTime;

			if ((this._advancedTo is not null) &&
				(gameTime.TotalGameTime >= this._advancedTo.Value))
				elapsed = gameTime.TotalGameTime - this._advancedTo.Value;

			this._advancedTo = gameTime.TotalGameTime;
			this.Advance(elapsed.TotalMilliseconds);
		}

		/// <summary>
		/// Advances the animation by the time, moving on a frame each time the current frame's duration is used up. The time
		/// left over carries into the next frame.
		/// </summary>
		/// <param name="milliseconds">The time to advance by, in milliseconds.</param>
		private void Advance(double milliseconds)
		{
			if ((false == this.IsPlaying) ||
				(false == this.CurrentFrameDuration.HasValue))
			{
				this.ElapsedFrameDuration = 0;

				return;
			}

			// One loop at the longest durations is as far as a hidden animation needs to catch up.
			var longestDuration = Math.Max(this.CurrentFrameDuration.Value, this.FrameMaxDuration ?? 0);
			var loopLength = (double)longestDuration * this.Frames.Length;
			this.ElapsedFrameDuration += Math.Min(milliseconds, loopLength);

			while ((true == this.IsPlaying) &&
				   (0 < this.CurrentFrameDuration) &&
				   (this.ElapsedFrameDuration >= this.CurrentFrameDuration))
			{
				this.ElapsedFrameDuration -= this.CurrentFrameDuration.Value;
				this.MoveToNextFrame();
			}

			if (false == this.IsPlaying)
				this.ElapsedFrameDuration = 0;
		}

		/// <summary>
		/// Moves to the next frame, back to the first after the last, and picks a new duration when the animation has a
		/// duration range.
		/// </summary>
		private void MoveToNextFrame()
		{
			if (this.CurrentFrameIndex < this.Frames.Length - 1)
				this.CurrentFrameIndex++;
			else
				this.CurrentFrameIndex = 0;

			if ((false == this.FrameMinDuration.HasValue) ||
				(false == this.FrameMaxDuration.HasValue))
				return;

			var randomState = this.RandomState;
			this.CurrentFrameDuration = XorShiftRandom.GetRandomInt(ref randomState, this.FrameMinDuration.Value, this.FrameMaxDuration.Value);
			this.RandomState = randomState;
		}

		/// <inheritdoc />
		public abstract GraphicBaseModel ToModel();

		/// <summary>
		/// Gets the serialization models of the frames.
		/// </summary>
		/// <returns>The frame models.</returns>
		protected ImageBaseModel[] GetFrameModels()
		{
			var result = this.Frames.Select(e => (ImageBaseModel)e.ToModel())
									.ToArray();

			return result;
		}
	}
}
