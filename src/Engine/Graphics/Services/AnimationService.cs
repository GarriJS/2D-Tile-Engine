using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.RunTime.Services;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Represents a animation service.
	/// </summary>
	/// <remarks>
	/// Initializes a new instance of the animation service.
	/// </remarks>
	/// <param name="imageService">The image service.</param>
	/// <param name="randomService">The random service.</param>
	public sealed class AnimationService(IImageService imageService, IRandomService randomService) : IAnimationService
	{
		private readonly IImageService _imageService = imageService;
		private readonly IRandomService _randomService = randomService;

		/// <summary>
		/// Gets the animation from the model.
		/// </summary>
		/// <param name="animationModel">The animation.</param>
		/// <returns>The animation.</returns>
		public Animation GetAnimationFromModel(AnimationModel animationModel)
		{
			var frames = new IAmAImage[animationModel.Frames.Length];

			for (int i = 0; i < frames.Length; i++)
				frames[i] = this._imageService.GetImageFromModel(animationModel.Frames[i]);

			var animation = animationModel switch
			{
				TriggeredAnimationModel triggeredAnimationModel => new TriggeredAnimation
				{
					CurrentFrameIndex = triggeredAnimationModel.CurrentFrameIndex,
					CurrentFrameDuration = triggeredAnimationModel.FrameDuration,
					FrameMinDuration = triggeredAnimationModel.FrameMinDuration,
					FrameMaxDuration = triggeredAnimationModel.FrameMaxDuration,
					ElaspedFrameDuration = 0,
					RandomService = this._randomService,
					Frames = frames,
					RestingFrameIndex = triggeredAnimationModel.RestingFrameIndex,
				},
				_ => new Animation
				{
					CurrentFrameIndex = animationModel.CurrentFrameIndex,
					CurrentFrameDuration = animationModel.FrameDuration,
					FrameMinDuration = animationModel.FrameMinDuration,
					FrameMaxDuration = animationModel.FrameMaxDuration,
					ElaspedFrameDuration = 0,
					RandomService = this._randomService,
					Frames = frames
				}
			};

			if (true == animationModel.FrameDuration.HasValue)
				animation.CurrentFrameDuration = animationModel.FrameDuration.Value;
			else
			{
				animation.CurrentFrameDuration = this._randomService.GetRandomInt(animationModel.FrameMinDuration.Value, animationModel.FrameMaxDuration.Value);
			}

			return animation;
		}

		/// <summary>
		/// Gets the fixed animation.
		/// </summary>
		/// <param name="animationModel">The animation model.</param>
		/// <param name="frameWidth">The frame width.</param>
		/// <param name="frameHeight">The frame height.</param>
		/// <returns>The fixed animation.</returns>
		public Animation GetFixedAnimationFromModel(AnimationModel animationModel, int frameWidth, int frameHeight)
		{
			var frameSubArea = new SubAreaModel
			{
				Width = frameWidth,
				Height = frameHeight,
			};
			animationModel.SetDrawDimensions(frameSubArea);
			var result = this.GetAnimationFromModel(animationModel);

			return result;
		}
	}
}
