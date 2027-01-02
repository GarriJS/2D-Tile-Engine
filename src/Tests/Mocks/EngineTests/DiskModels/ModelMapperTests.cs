using Engine.Audio.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels;
using Engine.DiskModels.Audio;
using Engine.DiskModels.Controls;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Services.Contracts;
using Engine.Physics.Collisions.Services.Contracts;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.DiskModels
{
	public sealed class ModelMapperTests
	{
		private static GameServiceContainer CreateGameServices(out ModelProcessingService modelProcessingService, IAreaService? areaService = null)
		{
			modelProcessingService = new ModelProcessingService(new Mock<ILoggingService>().Object);
			var gameServices = new GameServiceContainer();
			gameServices.AddService(typeof(IModelProcessingService), modelProcessingService);
			gameServices.AddService(typeof(IPositionService), new Mock<IPositionService>().Object);
			gameServices.AddService(typeof(IAreaService), areaService ?? new Mock<IAreaService>().Object);
			gameServices.AddService(typeof(ICollisionService), new Mock<ICollisionService>().Object);
			gameServices.AddService(typeof(IGraphicService), new Mock<IGraphicService>().Object);
			gameServices.AddService(typeof(IImageService), new Mock<IImageService>().Object);
			gameServices.AddService(typeof(IIndependentGraphicService), new Mock<IIndependentGraphicService>().Object);
			gameServices.AddService(typeof(IGraphicTextService), new Mock<IGraphicTextService>().Object);
			gameServices.AddService(typeof(IAnimationService), new Mock<IAnimationService>().Object);
			gameServices.AddService(typeof(ISoundService), new Mock<ISoundService>().Object);
			gameServices.AddService(typeof(IActionControlService), new Mock<IActionControlService>().Object);

			return gameServices;
		}

		[Fact]
		public void LoadModelProcessingMappings_RegistersEveryMappingWithTheModelProcessingService()
		{
			var gameServices = CreateGameServices(out var modelProcessingService);

			ModelMapper.LoadModelProcessingMappings(gameServices,
			[
				ModelProcessor.For<PositionModel, string>(e => $"{e.X},{e.Y}"),
				ModelProcessor.For<SubAreaModel, float>(e => e.Width),
			]);

			Assert.True(modelProcessingService.TryInvokeModel<string>(new PositionModel { X = 1, Y = 2 }, out var position));
			Assert.Equal("1,2", position);
			Assert.True(modelProcessingService.TryInvokeModel<float>(new SubAreaModel { Width = 8 }, out var width));
			Assert.Equal(8f, width);
		}

		[Theory]
		[InlineData(typeof(PositionModel))]
		[InlineData(typeof(SimpleAreaModel))]
		[InlineData(typeof(OffsetAreaModel))]
		[InlineData(typeof(AreaCollectionModel))]
		[InlineData(typeof(SubAreaModel))]
		[InlineData(typeof(OffsetSubAreaModel))]
		[InlineData(typeof(SimpleCollisionAreaModel))]
		[InlineData(typeof(OffsetCollisionAreaModel))]
		[InlineData(typeof(CollisionAreaCollectionModel))]
		[InlineData(typeof(TextureRegionModel))]
		[InlineData(typeof(SimpleImageModel))]
		[InlineData(typeof(CompositeImageModel))]
		[InlineData(typeof(IndependentGraphicModel))]
		[InlineData(typeof(TextLineModel))]
		[InlineData(typeof(SimpleTextModel))]
		[InlineData(typeof(WritableTextModel))]
		[InlineData(typeof(SimpleAnimationModel))]
		[InlineData(typeof(TriggeredAnimationModel))]
		[InlineData(typeof(SimpleSoundModel))]
		[InlineData(typeof(SoundVariantsModel))]
		[InlineData(typeof(CuedSoundModel))]
		[InlineData(typeof(ActionControlModel))]
		public void LoadEngineModelProcessingMappings_RegistersAProcessorForEveryEngineModel(Type modelType)
		{
			var gameServices = CreateGameServices(out var modelProcessingService);

			ModelMapper.LoadEngineModelProcessingMappings(gameServices);

			Assert.NotNull(modelProcessingService.GetModelProcessorForType(modelType));
		}

		[Fact]
		public void LoadEngineModelProcessingMappings_ProcessesAnAreaModel_ThroughTheAreaService()
		{
			var area = new SimpleArea { Position = new Position { Coordinates = Vector2.Zero }, Width = 3, Height = 4 };
			var areaService = new Mock<IAreaService>();
			_ = areaService.Setup(e => e.GetAreaFromModel<SimpleArea>(It.IsAny<IAmAAreaModel>(), null)).Returns(area);
			var gameServices = CreateGameServices(out var modelProcessingService, areaService.Object);
			ModelMapper.LoadEngineModelProcessingMappings(gameServices);

			var processed = modelProcessingService.TryInvokeModel<SimpleArea>(new SimpleAreaModel { Position = new PositionModel() }, out var result);

			Assert.True(processed);
			Assert.Same(area, result);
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
