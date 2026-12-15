using Engine.Controls.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels.Controls;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Graphics.Models;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.Physics.Models;
using Engine.Physics.Services.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.DiskModels
{
	/// <summary>
	/// Represents a model mappings.
	/// </summary>
	internal static class ModelMapper
	{
		/// <summary>
		/// Loads the engine model type mappings.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		internal static void LoadEngineModelProcessingMappings(GameServiceContainer gameServices)
		{
			var modelProcessingMappings = GetModelProcessingMappings(gameServices);

			LoadModelProcessingMappings(gameServices, modelProcessingMappings);
		}

		/// <summary>
		/// Loads the model processing mappings.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <param name="modelProcessingMappings">The model processing mappings.</param>
		internal static void LoadModelProcessingMappings(GameServiceContainer gameServices, (Type type, Delegate processor)[] modelProcessingMappings)
		{
			var modelProcessingService = gameServices.GetRequiredService<IModelProcessingService>();

			foreach (var (type, processor) in modelProcessingMappings ?? [])
				modelProcessingService.AddModelProcessor(type, processor);
		}

		/// <summary>
		/// Gets the model processing mappings.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The model processing mappings.</returns>
		private static (Type type, Delegate factory)[] GetModelProcessingMappings(GameServiceContainer gameServices)
		{
			var positionService = gameServices.GetRequiredService<IPositionService>();
			var areaService = gameServices.GetRequiredService<IAreaService>();
			var graphicService = gameServices.GetRequiredService<IGraphicService>();
			var imageService = gameServices.GetRequiredService<IImageService>();
			var independentGraphicService = gameServices.GetRequiredService<IIndependentGraphicService>();
			var graphicTextService = gameServices.GetRequiredService<IGraphicTextService>();
			var animationService = gameServices.GetRequiredService<IAnimationService>();
			var actionControlService = gameServices.GetRequiredService<IActionControlService>();
			(Type type, Delegate factory)[] pairs =
			[
				(typeof(PositionModel), positionService.GetPositionFromModel),
				(typeof(AreaModel), areaService.GetAreaFromModel<SimpleArea>),
				(typeof(OffsetAreaModel), areaService.GetAreaFromModel<OffsetArea>),
				(typeof(AreaCollectionModel), areaService.GetAreaFromModel<AreaCollection>),
				(typeof(SubAreaModel), areaService.GetSubAreaFromModel),
				(typeof(OffsetSubAreaModel), areaService.GetOffsetSubAreaFromModel),
				(typeof(GraphicBaseModel), graphicService.GetGraphicFromModel),
				(typeof(TextureRegionModel), graphicService.GetTextureRegionFromModel),
				(typeof(SimpleImageModel), imageService.GetImageFromModel<SimpleImage>),
				(typeof(CompositeImageModel), imageService.GetImageFromModel<CompositeImage>),
				(typeof(IndependentGraphicModel), independentGraphicService.GetIndependentGraphicFromModel),
				(typeof(TextLineModel), graphicTextService.GetTextLineFromModel),
				(typeof(SimpleTextModel), graphicTextService.GetGraphicTextFromModel<SimpleText>),
				(typeof(WritableTextModel), graphicTextService.GetGraphicTextFromModel<WritableText>),
				(typeof(AnimationModel), animationService.GetAnimationFromModel),
				(typeof(TriggeredAnimationModel), animationService.GetAnimationFromModel),
				(typeof(ActionControlModel), actionControlService.GetActionControlFromModel),
			];

			return pairs;
		}
	}
}
