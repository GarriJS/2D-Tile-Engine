using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Abstract;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents an animation that plays once when the game triggers it, such as a button being pressed.
	/// </summary>
	/// <remarks>
	/// Rests on its resting frame until triggered, then plays through its frames once and stops on the resting frame again.
	/// </remarks>
	public sealed class TriggeredAnimation : AnimationBase
	{
		/// <summary>
		/// Gets a value indicating whether this animation has been triggered.
		/// </summary>
		public bool AnimationIsTriggered { get => this.CurrentFrameIndex != this.RestingFrameIndex; }

		/// <summary>
		/// Gets or sets the resting frame index.
		/// </summary>
		public required int RestingFrameIndex { get; set; }

		/// <inheritdoc />
		protected override bool IsPlaying { get => this.AnimationIsTriggered; }

		/// <summary>
		/// Triggers the animation.
		/// </summary>
		/// <param name="allowReset">A value indicating whether to start over when the animation is already playing.</param>
		public void TriggerAnimation(bool allowReset = false)
		{
			if ((false == allowReset) &&
				(true == this.AnimationIsTriggered))
				return;

			this.RestartFrame();

			if (this.RestingFrameIndex < this.Frames.Length - 1)
				this.CurrentFrameIndex = this.RestingFrameIndex + 1;
			else
				this.CurrentFrameIndex = 0;
		}

		/// <summary>
		/// Stops the animation on its resting frame.
		/// </summary>
		public void ResetTriggeredAnimation()
		{
			this.RestartFrame();
			this.CurrentFrameIndex = this.RestingFrameIndex;
		}

		/// <inheritdoc />
		public override GraphicBaseModel ToModel()
		{
			var frameModels = this.GetFrameModels();
			var result = new TriggeredAnimationModel
			{
				CurrentFrameIndex = this.CurrentFrameIndex,
				FrameDuration = this.CurrentFrameDuration,
				FrameMinDuration = this.FrameMinDuration,
				FrameMaxDuration = this.FrameMaxDuration,
				Frames = frameModels,
				RestingFrameIndex = this.RestingFrameIndex,
			};

			return result;
		}
	}
}
