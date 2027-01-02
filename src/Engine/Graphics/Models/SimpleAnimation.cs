using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Abstract;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents an animation that loops through its frames for as long as it is drawn.
	/// </summary>
	public sealed class SimpleAnimation : AnimationBase
	{
		/// <inheritdoc />
		/// <remarks>A simple animation is always playing.</remarks>
		protected override bool IsPlaying { get => true; }

		/// <inheritdoc />
		public override GraphicBaseModel ToModel()
		{
			var frameModels = this.GetFrameModels();
			var result = new SimpleAnimationModel
			{
				CurrentFrameIndex = this.CurrentFrameIndex,
				FrameDuration = this.CurrentFrameDuration,
				FrameMinDuration = this.FrameMinDuration,
				FrameMaxDuration = this.FrameMaxDuration,
				Frames = frameModels,
			};

			return result;
		}
	}
}
