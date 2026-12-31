using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Graphics
{
	public class IndependentGraphicTests
	{
		private static IndependentGraphicService CreateService()
		{
			var positionService = new Mock<IPositionService>();
			positionService.Setup(e => e.GetPositionFromModel(It.IsAny<PositionModel>())).Returns(new Position { Coordinates = Vector2.Zero });
			var graphicService = new Mock<IGraphicService>();
			graphicService.Setup(e => e.GetGraphicFromModel(It.IsAny<GraphicBaseModel>())).Returns(new Mock<IAmAImage>().Object);
			var result = new IndependentGraphicService(positionService.Object, graphicService.Object, CreateLoggingService().Object);

			return result;
		}

		private static IndependentGraphicModel CreateModel(int drawLayer)
		{
			var result = new IndependentGraphicModel
			{
				DrawLayer = drawLayer,
				Position = new PositionModel(),
				Graphic = new SimpleImageModel { TextureName = "Texture" },
			};

			return result;
		}

		[Fact]
		public void GetIndependentGraphicFromModel_Throws_WhenTheGraphicServiceGivesNoGraphic()
		{
			var graphicService = new Mock<IGraphicService>();
			var service = new IndependentGraphicService(new Mock<IPositionService>().Object, graphicService.Object, CreateLoggingService().Object);

			Assert.Throws<ArgumentException>(() => service.GetIndependentGraphicFromModel(CreateModel(1)));
		}

		[Fact]
		public void ToModel_CopiesTheDrawLayer()
		{
			var graphic = new Mock<IAmAGraphic>();
			graphic.Setup(e => e.ToModel()).Returns(new SimpleImageModel { TextureName = "Texture" });
			var independentGraphic = new IndependentGraphic
			{
				DrawLayer = 7,
				Position = new Position { Coordinates = new Vector2(1, 2) },
				Graphic = graphic.Object,
			};

			var model = independentGraphic.ToModel();

			Assert.Equal(7, model.DrawLayer);
		}

		[Fact]
		public void GetIndependentGraphicFromModel_UsesTheDrawLayerOfTheModel_WhenNoneIsGiven()
		{
			var service = CreateService();

			var result = service.GetIndependentGraphicFromModel(CreateModel(drawLayer: 7));

			Assert.Equal(7, result.DrawLayer);
		}

		[Fact]
		public void GetIndependentGraphicFromModel_UsesTheGivenDrawLayer_OverTheOneInTheModel()
		{
			var service = CreateService();

			var result = service.GetIndependentGraphicFromModel(CreateModel(drawLayer: 7), drawLayer: 3);

			Assert.Equal(3, result.DrawLayer);
		}
	}
}
