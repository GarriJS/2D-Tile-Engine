using Engine.DiskModels.Drawing;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Represents a independent graphic service.
	/// </summary>
	/// <remarks>
	/// Initializes the independent graphic service.
	/// </remarks>
	/// <param name="positionService">The position service.</param>
	/// <param name="animationService">The animation service.</param>
	/// <param name="imageService">The image service.</param>
	sealed public class IndependentGraphicService(IPositionService positionService, IAnimationService animationService, IImageService imageService) : IIndependentGraphicService
	{
		readonly private IPositionService _positionService = positionService;
		readonly private IAnimationService _animationService = animationService;
		readonly private IImageService _imageService = imageService;

		/// <summary>
		/// Gets the independent graphic from the image.
		/// </summary>
		/// <param name="independentGraphicModel">The independent graphic model.</param>
		/// <param name="drawLayer">The draw layer.</param>
		/// <returns>The independent graphic.</returns>
		public IndependentGraphic GetIndependentGraphicFromModel(IndependentGraphicModel independentGraphicModel, int drawLayer = 0)
		{
			IAmAGraphic graphic = null;

			if (independentGraphicModel.Graphic is AnimationModel animationModel)
			{
				graphic = this._animationService.GetAnimationFromModel(animationModel);
			}
			else if (independentGraphicModel.Graphic is SimpleImageModel imageModel)
			{ 
				graphic = this._imageService.GetImageFromModel(imageModel);	
			}

			var position = this._positionService.GetPositionFromModel(independentGraphicModel.Position);
			var result = new IndependentGraphic
			{
				DrawLayer = drawLayer,
				Position = position,
				Graphic = graphic
			};

			return result;
		}
	}
}
