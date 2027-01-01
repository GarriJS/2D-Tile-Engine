using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enums;
using Engine.Graphics.Services;
using Engine.Physics.Areas.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Graphics
{
	public class GraphicServiceTests
	{
		private static GraphicService CreateGraphicService()
		{
			var result = new GraphicService(new Mock<IAreaService>().Object, new Mock<IModelProcessingService>().Object, CreateLoggingService().Object);

			return result;
		}

		private static TextureRegionModel CreateTextureRegionModel(TextureRegionType textureRegionType, int width, int height)
		{
			var result = new TextureRegionModel
			{
				TextureRegionType = textureRegionType,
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
			var model = CreateTextureRegionModel(TextureRegionType.Tile, width, height);

			var exception = Assert.Throws<ArgumentException>(() => graphicService.GetTextureRegionFromModel(model));

			Assert.Contains("must be above 0", exception.Message);
		}

		[Fact]
		public void GetTextureRegionFromModel_BuildsATiledRegion_WhenItsTextureBoxHasASize()
		{
			var graphicService = CreateGraphicService();
			var model = CreateTextureRegionModel(TextureRegionType.Tile, 16, 8);

			var result = graphicService.GetTextureRegionFromModel(model);

			Assert.Equal(new Rectangle(0, 0, 16, 8), result.TextureBox);
		}

		[Fact]
		public void GetTextureRegionFromModel_AllowsAnEmptyTextureBox_WhenTheRegionIsNotTiled()
		{
			var graphicService = CreateGraphicService();
			var model = CreateTextureRegionModel(TextureRegionType.Simple, 0, 0);

			var result = graphicService.GetTextureRegionFromModel(model);

			Assert.Equal(0, result.TextureBox.Width);
		}
	}
}
