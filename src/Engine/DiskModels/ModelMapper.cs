using Engine.Audio.Models;
using Engine.Audio.Services.Contracts;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Controls.Typing.Models;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels.Audio;
using Engine.DiskModels.Controls;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Models;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Services.Contracts;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Services.Contracts;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services.Contracts;
using Microsoft.Xna.Framework;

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
		internal static void LoadModelProcessingMappings(GameServiceContainer gameServices, ModelProcessor[]? modelProcessingMappings)
		{
			var modelProcessingService = gameServices.GetRequiredService<IModelProcessingService>();

			foreach (var processor in modelProcessingMappings ?? [])
				modelProcessingService.AddModelProcessor(processor);
		}

		/// <summary>
		/// Gets the model processing mappings.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The model processing mappings.</returns>
		private static ModelProcessor[] GetModelProcessingMappings(GameServiceContainer gameServices)
		{
			var positionService = gameServices.GetRequiredService<IPositionService>();
			var areaService = gameServices.GetRequiredService<IAreaService>();
			var collisionService = gameServices.GetRequiredService<ICollisionService>();
			var graphicService = gameServices.GetRequiredService<IGraphicService>();
			var imageService = gameServices.GetRequiredService<IImageService>();
			var independentGraphicService = gameServices.GetRequiredService<IIndependentGraphicService>();
			var graphicTextService = gameServices.GetRequiredService<IGraphicTextService>();
			var animationService = gameServices.GetRequiredService<IAnimationService>();
			var soundService = gameServices.GetRequiredService<ISoundService>();
			var actionControlService = gameServices.GetRequiredService<IActionControlService>();
			var positionProcessor = ModelProcessor.For<PositionModel, Position>(model => positionService.GetPositionFromModel(model));
			var areaProcessor = ModelProcessor.For<SimpleAreaModel, SimpleArea>(model => areaService.GetAreaFromModel<SimpleArea>(model));
			var offsetAreaProcessor = ModelProcessor.For<OffsetAreaModel, OffsetArea>(model => areaService.GetAreaFromModel<OffsetArea>(model));
			var areaCollectionProcessor = ModelProcessor.For<AreaCollectionModel, AreaCollection>(model => areaService.GetAreaFromModel<AreaCollection>(model));
			var subAreaProcessor = ModelProcessor.For<SubAreaModel, SubArea>(model => areaService.GetSubAreaFromModel(model));
			var offsetSubAreaProcessor = ModelProcessor.For<OffsetSubAreaModel, OffsetSubArea>(model => areaService.GetOffsetSubAreaFromModel(model));
			var simpleCollisionAreaProcessor = ModelProcessor.For<SimpleCollisionAreaModel, SimpleCollisionArea>(model => collisionService.GetCollisionAreaFromModel<SimpleCollisionArea>(model));
			var offsetCollisionAreaProcessor = ModelProcessor.For<OffsetCollisionAreaModel, OffsetCollisionArea>(model => collisionService.GetCollisionAreaFromModel<OffsetCollisionArea>(model));
			var collisionAreaCollectionProcessor = ModelProcessor.For<CollisionAreaCollectionModel, CollisionAreaCollection>(model => collisionService.GetCollisionAreaFromModel<CollisionAreaCollection>(model));
			var textureRegionProcessor = ModelProcessor.For<TextureRegionModel, TextureRegion>(model => graphicService.GetTextureRegionFromModel(model));
			var drawTransformProcessor = ModelProcessor.For<DrawTransformModel, DrawTransform>(model => graphicService.GetDrawTransformFromModel(model));
			var simpleImageProcessor = ModelProcessor.For<SimpleImageModel, SimpleImage>(model => imageService.GetImageFromModel<SimpleImage>(model));
			var compositeImageProcessor = ModelProcessor.For<CompositeImageModel, CompositeImage>(model => imageService.GetImageFromModel<CompositeImage>(model));
			var independentGraphicProcessor = ModelProcessor.For<IndependentGraphicModel, IndependentGraphic>(model => independentGraphicService.GetIndependentGraphicFromModel(model));
			var textLineProcessor = ModelProcessor.For<TextLineModel, TextLine>(model => graphicTextService.GetTextLineFromModel(model));
			var simpleTextProcessor = ModelProcessor.For<SimpleTextModel, SimpleText>(model => graphicTextService.GetGraphicTextFromModel<SimpleText>(model));
			var writableTextProcessor = ModelProcessor.For<WritableTextModel, WritableText>(model => graphicTextService.GetGraphicTextFromModel<WritableText>(model));
			var simpleAnimationProcessor = ModelProcessor.For<SimpleAnimationModel, SimpleAnimation>(model => animationService.GetAnimationFromModel<SimpleAnimation>(model));
			var triggeredAnimationProcessor = ModelProcessor.For<TriggeredAnimationModel, TriggeredAnimation>(model => animationService.GetAnimationFromModel<TriggeredAnimation>(model));
			var simpleSoundProcessor = ModelProcessor.For<SimpleSoundModel, SimpleSound>(model => soundService.GetSoundFromModel<SimpleSound>(model));
			var soundVariantsProcessor = ModelProcessor.For<SoundVariantsModel, SoundVariants>(model => soundService.GetSoundFromModel<SoundVariants>(model));
			var cuedSoundProcessor = ModelProcessor.For<CuedSoundModel, CuedSound>(model => soundService.GetSoundFromModel<CuedSound>(model));
			var actionControlProcessor = ModelProcessor.For<ActionControlModel, ActionControl>(model => actionControlService.GetActionControlFromModel(model));
			ModelProcessor[] result =
			[
				positionProcessor,
				areaProcessor,
				offsetAreaProcessor,
				areaCollectionProcessor,
				subAreaProcessor,
				offsetSubAreaProcessor,
				simpleCollisionAreaProcessor,
				offsetCollisionAreaProcessor,
				collisionAreaCollectionProcessor,
				textureRegionProcessor,
				drawTransformProcessor,
				simpleImageProcessor,
				compositeImageProcessor,
				independentGraphicProcessor,
				textLineProcessor,
				simpleTextProcessor,
				writableTextProcessor,
				simpleAnimationProcessor,
				triggeredAnimationProcessor,
				simpleSoundProcessor,
				soundVariantsProcessor,
				cuedSoundProcessor,
				actionControlProcessor,
			];

			return result;
		}
	}
}
