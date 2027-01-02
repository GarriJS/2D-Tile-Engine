using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Abstract;

namespace Engine.Graphics.Services.Contracts
{
	/// <summary>
	/// Builds animations from their models, checking the frames and durations so bad data fails at load rather than in play.
	/// </summary>
	public interface IAnimationService
	{
		/// <summary>
		/// Gets the animation from the model: a <see cref="SimpleAnimation"/> or a <see cref="TriggeredAnimation"/>.
		/// </summary>
		/// <param name="animationModel">The animation model.</param>
		/// <returns>The animation.</returns>
		/// <remarks>Every failure but a null model is logged as an error before it is thrown.</remarks>
		/// <exception cref="System.ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when the model is not a kind of animation model the service builds, has no frames or a missing frame, a
		/// triggered animation model has fewer than two frames, a current or resting frame index is not one of its frames, or
		/// the model has no usable frame duration: it needs a duration above 0, or a range whose minimum is above 0 and no more
		/// than its maximum.
		/// </exception>
		public AnimationBase GetAnimationFromModel(AnimationBaseModel animationModel);

		/// <summary>
		/// Gets the animation from the model, as the type asked for.
		/// </summary>
		/// <typeparam name="T">The type of animation.</typeparam>
		/// <param name="animationModel">The animation model.</param>
		/// <returns>The animation.</returns>
		/// <remarks>Every failure but a null model is logged as an error before it is thrown.</remarks>
		/// <exception cref="System.ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown for the same reasons as <see cref="GetAnimationFromModel(AnimationBaseModel)"/>.
		/// </exception>
		/// <exception cref="System.InvalidCastException">Thrown when the model builds an animation that is not of the type.</exception>
		public T GetAnimationFromModel<T>(AnimationBaseModel animationModel) where T : AnimationBase;
	}
}
