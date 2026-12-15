using Engine.Controls.Services.Contracts;
using Engine.Core.Initialization.Services;
using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels;
using Engine.DiskModels.Controls;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.DiskModels
{
	public class ModelMapperTests
	{
		private static GameServiceContainer CreateGameServices(out ModelProcessingService modelProcessingService)
		{
			modelProcessingService = new ModelProcessingService();
			var gameServices = new GameServiceContainer();
			gameServices.AddService(typeof(IModelProcessingService), modelProcessingService);
			gameServices.AddService(typeof(IPositionService), new Mock<IPositionService>().Object);
			gameServices.AddService(typeof(IAreaService), new Mock<IAreaService>().Object);
			gameServices.AddService(typeof(IGraphicService), new Mock<IGraphicService>().Object);
			gameServices.AddService(typeof(IImageService), new Mock<IImageService>().Object);
			gameServices.AddService(typeof(IIndependentGraphicService), new Mock<IIndependentGraphicService>().Object);
			gameServices.AddService(typeof(IGraphicTextService), new Mock<IGraphicTextService>().Object);
			gameServices.AddService(typeof(IAnimationService), new Mock<IAnimationService>().Object);
			gameServices.AddService(typeof(IActionControlService), new Mock<IActionControlService>().Object);

			return gameServices;
		}

		[Fact]
		public void LoadModelProcessingMappings_RegistersEveryMappingWithTheModelProcessingService()
		{
			var gameServices = CreateGameServices(out var modelProcessingService);

			ModelMapper.LoadModelProcessingMappings(gameServices,
			[
				(typeof(PositionModel), (Func<PositionModel, string>)(e => $"{e.X},{e.Y}")),
				(typeof(SubAreaModel), (Func<SubAreaModel, float>)(e => e.Width)),
			]);

			Assert.True(modelProcessingService.TryInvokeModel<string>(new PositionModel { X = 1, Y = 2 }, out var position));
			Assert.Equal("1,2", position);
			Assert.True(modelProcessingService.TryInvokeModel<float>(new SubAreaModel { Width = 8 }, out var width));
			Assert.Equal(8f, width);
		}

		[Theory]
		[InlineData(typeof(PositionModel))]
		[InlineData(typeof(AreaModel))]
		[InlineData(typeof(OffsetAreaModel))]
		[InlineData(typeof(AreaCollectionModel))]
		[InlineData(typeof(SubAreaModel))]
		[InlineData(typeof(OffsetSubAreaModel))]
		[InlineData(typeof(GraphicBaseModel))]
		[InlineData(typeof(TextureRegionModel))]
		[InlineData(typeof(SimpleImageModel))]
		[InlineData(typeof(CompositeImageModel))]
		[InlineData(typeof(IndependentGraphicModel))]
		[InlineData(typeof(TextLineModel))]
		[InlineData(typeof(SimpleTextModel))]
		[InlineData(typeof(WritableTextModel))]
		[InlineData(typeof(AnimationModel))]
		[InlineData(typeof(TriggeredAnimationModel))]
		[InlineData(typeof(ActionControlModel))]
		public void LoadEngineModelProcessingMappings_RegistersAProcessorForEveryEngineModel(Type modelType)
		{
			var gameServices = CreateGameServices(out var modelProcessingService);

			ModelMapper.LoadEngineModelProcessingMappings(gameServices);

			Assert.NotNull(modelProcessingService.GetModelProcessorsForType(modelType));
		}

		[Fact]
		public void LoadEngineModelProcessingMappings_ThrowsNamingTheService_WhenAServiceIsMissing()
		{
			var gameServices = CreateGameServices(out _);
			gameServices.RemoveService(typeof(IAnimationService));

			var exception = Assert.Throws<InvalidOperationException>(() => ModelMapper.LoadEngineModelProcessingMappings(gameServices));

			Assert.Contains(nameof(IAnimationService), exception.Message);
		}
	}
}
