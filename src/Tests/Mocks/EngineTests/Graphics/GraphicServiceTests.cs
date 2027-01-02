using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Engine.Graphics.Services;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class GraphicServiceTests
	{
		private static GraphicService CreateGraphicService()
		{
			var result = new GraphicService(new Mock<IAreaService>().Object, new Mock<IModelProcessingService>().Object, CreateLoggingService().Object);

			return result;
		}

		private static TextureRegionModel CreateTextureRegionModel(TextureRegionMode textureRegionMode, int width, int height)
		{
			var result = new TextureRegionModel
			{
				TextureRegionMode = textureRegionMode,
				TextureBox = new Rectangle(0, 0, width, height),
			};

			return result;
		}

		[Fact]
		public void GetGraphicFromModel_Throws_WhenTheModelIsNull()
		{
			var graphicService = CreateGraphicService();

			_ = Assert.Throws<ArgumentNullException>(() => graphicService.GetGraphicFromModel(null!));
		}

		[Fact]
		public void GetGraphicFromModel_ThrowsAndLogs_WhenNoProcessorMakesAGraphicFromTheModel()
		{
			var loggingService = CreateLoggingService();
			var graphicService = new GraphicService(new Mock<IAreaService>().Object, new Mock<IModelProcessingService>().Object, loggingService.Object);
			var model = new SimpleImageModel
			{
				TextureName = "hero",
			};

			var exception = Assert.Throws<ArgumentException>(() => graphicService.GetGraphicFromModel(model));

			Assert.Contains(nameof(SimpleImageModel), exception.Message);
			loggingService.Verify(e => e.LogAsError(nameof(GraphicService), exception), Times.Once);
		}

		[Theory]
		[InlineData(0, 16)]
		[InlineData(16, 0)]
		[InlineData(-4, 16)]
		public void GetTextureRegionFromModel_Throws_WhenATiledRegionHasNoTextureBoxSize(int width, int height)
		{
			var graphicService = CreateGraphicService();
			var model = CreateTextureRegionModel(TextureRegionMode.Tile, width, height);

			var exception = Assert.Throws<ArgumentException>(() => graphicService.GetTextureRegionFromModel(model));

			Assert.Contains("must be above 0", exception.Message);
		}

		[Fact]
		public void GetTextureRegionFromModel_BuildsATiledRegion_WhenItsTextureBoxHasASize()
		{
			var graphicService = CreateGraphicService();
			var model = CreateTextureRegionModel(TextureRegionMode.Tile, 16, 8);

			var result = graphicService.GetTextureRegionFromModel(model);

			Assert.Equal(new Rectangle(0, 0, 16, 8), result.TextureBox);
		}

		[Fact]
		public void GetTextureRegionFromModel_AllowsAnEmptyTextureBox_WhenTheRegionIsNotTiled()
		{
			var graphicService = CreateGraphicService();
			var model = CreateTextureRegionModel(TextureRegionMode.Simple, 0, 0);

			var result = graphicService.GetTextureRegionFromModel(model);

			Assert.Equal(0, result.TextureBox.Width);
		}

		[Fact]
		public void GetTextureRegionFromModel_UsesTheTextureBoxSize_AndWarns_WhenASimpleRegionHasAnotherDisplayArea()
		{
			var loggingService = CreateLoggingService();
			var graphicService = new GraphicService(new Mock<IAreaService>().Object, new Mock<IModelProcessingService>().Object, loggingService.Object);
			var model = CreateTextureRegionModel(TextureRegionMode.Simple, 16, 8);
			model.DisplayArea = new SubAreaModel { Width = 30, Height = 40 };

			var result = graphicService.GetTextureRegionFromModel(model);

			Assert.Equal((16f, 8f), (result.DisplayArea.Width, result.DisplayArea.Height));
			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(GraphicService), It.Is<string>(m => m.Contains("ignored"))), Times.Once);
		}

		[Fact]
		public void GetTextureRegionFromModel_DoesNotWarn_WhenASimpleRegionsDisplayAreaMatchesItsTextureBox()
		{
			var loggingService = CreateLoggingService();
			var graphicService = new GraphicService(new Mock<IAreaService>().Object, new Mock<IModelProcessingService>().Object, loggingService.Object);
			var model = CreateTextureRegionModel(TextureRegionMode.Simple, 16, 8);
			model.DisplayArea = new SubAreaModel { Width = 16, Height = 8 };

			_ = graphicService.GetTextureRegionFromModel(model);

			loggingService.Verify(e => e.Log(It.IsAny<LogLevel>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
		}

		[Fact]
		public void GetTextureRegionFromModel_UsesTheModelsDisplayArea_WhenTheRegionFills()
		{
			var areaService = new Mock<IAreaService>();
			_ = areaService.Setup(e => e.GetSubAreaFromModel(It.IsAny<SubAreaModel>()))
						   .Returns((SubAreaModel e) => new SubArea { Width = e.Width, Height = e.Height });
			var graphicService = new GraphicService(areaService.Object, new Mock<IModelProcessingService>().Object, CreateLoggingService().Object);
			var model = CreateTextureRegionModel(TextureRegionMode.Fill, 16, 8);
			model.DisplayArea = new SubAreaModel { Width = 30, Height = 40 };

			var result = graphicService.GetTextureRegionFromModel(model);

			Assert.Equal((30f, 40f), (result.DisplayArea.Width, result.DisplayArea.Height));
		}

		[Fact]
		public void GetDrawTransformFromModel_CopiesEveryValue()
		{
			var model = new DrawTransformModel
			{
				Rotation = 1,
				ScaleX = 2,
				ScaleY = 3,
				OriginX = 0.5f,
				OriginY = 1,
				FlipHorizontally = true,
				FlipVertically = true,
				Tint = Color.Red,
			};

			var result = CreateGraphicService().GetDrawTransformFromModel(model);

			Assert.Equal((1f, new Vector2(2, 3), new Vector2(0.5f, 1)), (result.Rotation, result.Scale, result.Origin));
			Assert.Equal((true, true, Color.Red), (result.FlipHorizontally, result.FlipVertically, result.Tint));
		}

		[Theory]
		[InlineData(0f, 1f)]
		[InlineData(1f, -1f)]
		[InlineData(float.NaN, 1f)]
		[InlineData(1f, float.PositiveInfinity)]
		public void GetDrawTransformFromModel_Throws_WhenAScaleIsNotAboveZero(float scaleX, float scaleY)
		{
			var model = new DrawTransformModel { ScaleX = scaleX, ScaleY = scaleY };

			var exception = Assert.Throws<ArgumentException>(() => CreateGraphicService().GetDrawTransformFromModel(model));

			Assert.Contains("scale", exception.Message);
		}

		[Fact]
		public void GetDrawTransformFromModel_Throws_WhenTheRotationIsNotANumber()
		{
			var model = new DrawTransformModel { Rotation = float.NaN };

			var exception = Assert.Throws<ArgumentException>(() => CreateGraphicService().GetDrawTransformFromModel(model));

			Assert.Contains("rotation", exception.Message);
		}
	}
}
