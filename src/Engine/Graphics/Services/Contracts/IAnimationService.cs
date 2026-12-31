using Engine.DiskModels.Drawing;
using Engine.Graphics.Models;

namespace Engine.Graphics.Services.Contracts
{
	/// <summary>
	/// Builds animations from their models, checking the frames and durations so bad data fails at load rather than in play.
	/// </summary>
	public interface IAnimationService
	{
		/// <summary>
		/// Gets the animation from the model, which is a <see cref="TriggeredAnimation"/> for a triggered animation model.
		/// </summary>
		/// <param name="animationModel">The animation model.</param>
		/// <returns>The animation.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when the model has no frames or a missing frame, a triggered animation model has fewer than two frames, a
		/// current or resting frame index is not one of its frames, or the model has no usable frame duration: it needs a
		/// duration above 0, or a range whose minimum is above 0 and no more than its maximum.
		/// </exception>
		public Animation GetAnimationFromModel(AnimationModel animationModel);
	}
}
