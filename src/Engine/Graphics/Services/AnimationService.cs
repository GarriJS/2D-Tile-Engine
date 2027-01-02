using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Abstract;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using System;
using System.Linq;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Builds animations and triggered animations, with their frames built by the image service.
	/// </summary>
	/// <param name="imageService">The image service.</param>
	/// <param name="randomService">
	/// The random service, which picks a first frame duration from a range and seeds each animation's own random state.
	/// </param>
	/// <param name="loggingService">The logging service, which explains why a model could not be built.</param>
	public sealed class AnimationService(IImageService imageService, IRandomService randomService, ILoggingService loggingService) : IAnimationService
	{
		private readonly IImageService _imageService = imageService;
		private readonly IRandomService _randomService = randomService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <inheritdoc />
		public AnimationBase GetAnimationFromModel(AnimationBaseModel animationModel)
		{
			var result = this.GetAnimationFromModel<AnimationBase>(animationModel);

			return result;
		}

		/// <inheritdoc />
		/// <remarks>The model is checked before any frame is built, so a bad model checks no texture out.</remarks>
		public T GetAnimationFromModel<T>(AnimationBaseModel animationModel) where T : AnimationBase
		{
			ArgumentNullException.ThrowIfNull(animationModel);
			this.ValidateAnimationModel(animationModel);

			// The validation above guarantees the model has frames.
			var frameModels = animationModel.Frames!;
			var frames = new IAmAImage[frameModels.Length];

			for (var i = 0; i < frames.Length; i++)
				frames[i] = this._imageService.GetImageFromModel(frameModels[i]);

			var frameDuration = this.GetFirstFrameDuration(animationModel);
			var randomState = this._randomService.GetRandomState();
			AnimationBase animation = animationModel switch
			{
				TriggeredAnimationModel triggeredAnimationModel => new TriggeredAnimation
				{
					CurrentFrameIndex = triggeredAnimationModel.CurrentFrameIndex,
					CurrentFrameDuration = frameDuration,
					FrameMinDuration = triggeredAnimationModel.FrameMinDuration,
					FrameMaxDuration = triggeredAnimationModel.FrameMaxDuration,
					ElapsedFrameDuration = 0,
					RandomState = randomState,
					Frames = frames,
					RestingFrameIndex = triggeredAnimationModel.RestingFrameIndex,
				},
				SimpleAnimationModel simpleAnimationModel => new SimpleAnimation
				{
					CurrentFrameIndex = simpleAnimationModel.CurrentFrameIndex,
					CurrentFrameDuration = frameDuration,
					FrameMinDuration = simpleAnimationModel.FrameMinDuration,
					FrameMaxDuration = simpleAnimationModel.FrameMaxDuration,
					ElapsedFrameDuration = 0,
					RandomState = randomState,
					Frames = frames,
				},
				_ => throw this.GetUnbuildableModelException(animationModel),
			};

			if (animation is not T result)
				throw this._loggingService.LogAsError(nameof(AnimationService), new InvalidCastException($"A {animationModel.GetType().Name} builds a {animation.GetType().Name}, which is not the {typeof(T).Name} asked for."));

			return result;
		}

		/// <summary>
		/// Gets how long the first frame is shown: the model's frame duration, or else a random one from its range.
		/// </summary>
		/// <param name="animationModel">The animation model, already checked.</param>
		/// <returns>The duration in milliseconds.</returns>
		private int GetFirstFrameDuration(AnimationBaseModel animationModel)
		{
			if (true == animationModel.FrameDuration.HasValue)
				return animationModel.FrameDuration.Value;

			var result = this._randomService.GetRandomInt(animationModel.FrameMinDuration!.Value, animationModel.FrameMaxDuration!.Value);

			return result;
		}

		/// <summary>
		/// Gets the logged exception for a model that is not a kind of animation model the service builds.
		/// </summary>
		/// <param name="animationModel">The animation model.</param>
		/// <returns>The exception, already logged.</returns>
		private ArgumentException GetUnbuildableModelException(AnimationBaseModel animationModel)
		{
			var exception = new ArgumentException($"No animation can be built from a {animationModel.GetType().Name}. The animation service builds animations from a {nameof(SimpleAnimationModel)} or a {nameof(TriggeredAnimationModel)}.", nameof(animationModel));
			var result = this._loggingService.LogAsError(nameof(AnimationService), exception);

			return result;
		}

		/// <summary>
		/// Checks that the model is a kind the service builds, that the animation has frames, that its frame indexes are in
		/// range, and that it has a usable frame duration or duration range.
		/// </summary>
		/// <param name="animationModel">The animation model.</param>
		/// <exception cref="ArgumentException">Thrown when the model cannot be built or played.</exception>
		private void ValidateAnimationModel(AnimationBaseModel animationModel)
		{
			if (animationModel is not (SimpleAnimationModel or TriggeredAnimationModel))
				throw this.GetUnbuildableModelException(animationModel);

			if ((animationModel.Frames is null) ||
				(0 == animationModel.Frames.Length))
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException("Animation does not have valid frames. It needs at least one frame.", nameof(animationModel)));

			if (true == animationModel.Frames.Any(e => e is null))
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException("Animation does not have valid frames. A frame is missing.", nameof(animationModel)));

			var frameCount = animationModel.Frames.Length;

			if ((0 > animationModel.CurrentFrameIndex) ||
				(frameCount <= animationModel.CurrentFrameIndex))
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException($"Animation current frame index {animationModel.CurrentFrameIndex} is not one of its {frameCount} frames.", nameof(animationModel)));

			// Triggering plays from the frame after the resting frame, which with one frame is the resting frame itself.
			if ((animationModel is TriggeredAnimationModel) &&
				(2 > frameCount))
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException("Triggered animation does not have valid frames. It needs at least two frames, a resting frame and one to play.", nameof(animationModel)));

			if ((animationModel is TriggeredAnimationModel triggeredAnimationModel) &&
				((0 > triggeredAnimationModel.RestingFrameIndex) ||
				 (frameCount <= triggeredAnimationModel.RestingFrameIndex)))
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException($"Animation resting frame index {triggeredAnimationModel.RestingFrameIndex} is not one of its {frameCount} frames.", nameof(animationModel)));

			if (animationModel.FrameMinDuration.HasValue != animationModel.FrameMaxDuration.HasValue)
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException("Animation has only one of a minimum and a maximum frame duration. It needs both or neither.", nameof(animationModel)));

			if ((true == animationModel.FrameMinDuration.HasValue) &&
				((0 >= animationModel.FrameMinDuration.Value) ||
				 (animationModel.FrameMaxDuration!.Value < animationModel.FrameMinDuration.Value)))
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException($"Animation frame duration range {animationModel.FrameMinDuration}-{animationModel.FrameMaxDuration} is not valid. The minimum must be above 0 and no more than the maximum.", nameof(animationModel)));

			if ((true == animationModel.FrameDuration.HasValue) &&
				(0 >= animationModel.FrameDuration.Value))
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException($"Animation frame duration {animationModel.FrameDuration} is not valid. It must be above 0.", nameof(animationModel)));

			if ((false == animationModel.FrameDuration.HasValue) &&
				(false == animationModel.FrameMinDuration.HasValue))
				throw this._loggingService.LogAsError(nameof(AnimationService), new ArgumentException("Animation has no frame duration. It needs a frame duration or a minimum and maximum frame duration.", nameof(animationModel)));
		}
	}
}
