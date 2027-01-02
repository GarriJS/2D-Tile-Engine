using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class IndependentGraphicTests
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
		public void GetIndependentGraphicFromModel_ThrowsArgumentNullException_WhenTheModelIsNull()
		{
			var service = CreateService();

			_ = Assert.Throws<ArgumentNullException>(() => service.GetIndependentGraphicFromModel(null!));
		}

		[Fact]
		public void GetIndependentGraphicFromModel_Throws_WhenTheModelHasNoGraphic()
		{
			var graphicService = new Mock<IGraphicService>();
			var service = new IndependentGraphicService(new Mock<IPositionService>().Object, graphicService.Object, CreateLoggingService().Object);
			var model = CreateModel(1);
			model.Graphic = null!;

			_ = Assert.Throws<ArgumentException>(() => service.GetIndependentGraphicFromModel(model));
			graphicService.Verify(e => e.GetGraphicFromModel(It.IsAny<GraphicBaseModel>()), Times.Never);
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
				Transform = DrawTransform.IDENTITY,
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

		[Theory]
		[InlineData(0, 0, true)]
		[InlineData(95, 95, true)]
		[InlineData(100, 0, false)]
		[InlineData(-10, -10, false)]
		[InlineData(500, 500, false)]
		public void Draw_DrawsTheGraphic_OnlyWhenItOverlapsTheVisibleArea(float x, float y, bool expectedDrawn)
		{
			var graphic = new Mock<IAmAGraphic>();
			graphic.SetupGet(e => e.Dimensions).Returns(new SubArea { Width = 10, Height = 10 });
			var independentGraphic = new IndependentGraphic
			{
				DrawLayer = 0,
				Position = new Position { Coordinates = new Vector2(x, y) },
				Graphic = graphic.Object,
				Transform = DrawTransform.IDENTITY,
			};
			var drawContext = CreateDrawContext(new Mock<IDrawingService>());
			drawContext.VisibleArea = new Rectangle(0, 0, 100, 100);

			independentGraphic.Draw(CreateGameTime(16), drawContext);

			var expectedTimes = expectedDrawn ? Times.Once() : Times.Never();
			graphic.Verify(e => e.Draw(It.IsAny<GameTime>(), drawContext, new Vector2(x, y), DrawTransform.IDENTITY), expectedTimes);
		}

		[Fact]
		public void Draw_DrawsWithItsTransform_AndCullsByTheTransformedBounds()
		{
			var graphic = new Mock<IAmAGraphic>();
			graphic.SetupGet(e => e.Dimensions).Returns(new SubArea { Width = 10, Height = 10 });
			// The origin is the right edge, so the graphic reaches back to x 95, inside the visible area, from a position outside it.
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(1, 0), Tint = Color.Red };
			var independentGraphic = new IndependentGraphic
			{
				DrawLayer = 0,
				Position = new Position { Coordinates = new Vector2(105, 50) },
				Graphic = graphic.Object,
				Transform = transform,
			};
			var drawContext = CreateDrawContext(new Mock<IDrawingService>());
			drawContext.VisibleArea = new Rectangle(0, 0, 100, 100);

			independentGraphic.Draw(CreateGameTime(16), drawContext);

			graphic.Verify(e => e.Draw(It.IsAny<GameTime>(), drawContext, new Vector2(105, 50), transform), Times.Once);
		}

		[Fact]
		public void ToModel_KeepsTheTransform()
		{
			var graphic = new Mock<IAmAGraphic>();
			graphic.Setup(e => e.ToModel()).Returns(new SimpleImageModel { TextureName = "Texture" });
			var independentGraphic = new IndependentGraphic
			{
				DrawLayer = 0,
				Position = new Position { Coordinates = Vector2.Zero },
				Graphic = graphic.Object,
				Transform = DrawTransform.IDENTITY with { Rotation = 2, FlipVertically = true },
			};

			var model = independentGraphic.ToModel();

			Assert.Equal(2f, model.Transform!.Rotation);
			Assert.True(model.Transform.FlipVertically);
		}

		[Fact]
		public void GetIndependentGraphicFromModel_BuildsTheTransformWithTheGraphicService()
		{
			var graphicService = new Mock<IGraphicService>();
			graphicService.Setup(e => e.GetGraphicFromModel(It.IsAny<GraphicBaseModel>())).Returns(new Mock<IAmAImage>().Object);
			var transform = DrawTransform.IDENTITY with { Rotation = 3 };
			graphicService.Setup(e => e.GetDrawTransformFromModel(It.IsAny<DrawTransformModel>())).Returns(transform);
			var positionService = new Mock<IPositionService>();
			positionService.Setup(e => e.GetPositionFromModel(It.IsAny<PositionModel>())).Returns(new Position { Coordinates = Vector2.Zero });
			var service = new IndependentGraphicService(positionService.Object, graphicService.Object, CreateLoggingService().Object);
			var model = CreateModel(0);
			model.Transform = new DrawTransformModel { Rotation = 3 };

			var result = service.GetIndependentGraphicFromModel(model);

			Assert.Equal(transform, result.Transform);
		}

		[Fact]
		public void GetIndependentGraphicFromModel_UsesTheIdentity_WhenTheModelHasNoTransform()
		{
			var service = CreateService();

			var result = service.GetIndependentGraphicFromModel(CreateModel(0));

			Assert.Equal(DrawTransform.IDENTITY, result.Transform);
		}
	}
}
