using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Graphics.Services;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using System.Runtime.CompilerServices;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class ImageServiceTests
	{
		private delegate bool TryCheckoutTextureCallback(string textureName, object holder, out Texture2D? texture);

		private static Texture2D CreateTexture()
		{
			// A texture needs a graphics device to be created, which these tests do not have, and they never draw it.
			var result = (Texture2D)RuntimeHelpers.GetUninitializedObject(typeof(Texture2D));

			return result;
		}

		private static ImageService CreateImageService(Mock<ITextureService> textureService, Mock<ILoggingService>? loggingService = null)
		{
			var areaService = new Mock<IAreaService>();
			areaService.Setup(e => e.GetSubAreaFromModel(It.IsAny<SubAreaModel>()))
					   .Returns((SubAreaModel e) => new SubArea { Width = e.Width, Height = e.Height });
			var graphicService = new GraphicService(areaService.Object, new Mock<IModelProcessingService>().Object, CreateLoggingService().Object);
			loggingService ??= CreateLoggingService();
			var result = new ImageService(textureService.Object, graphicService, loggingService.Object);

			return result;
		}

		private static Mock<ITextureService> CreateTextureService(Texture2D texture, List<object> holders)
		{
			var result = new Mock<ITextureService>();
			result.Setup(e => e.TryCheckoutTexture("hero", It.IsAny<object>(), out It.Ref<Texture2D?>.IsAny))
				  .Returns(new TryCheckoutTextureCallback((textureName, holder, out foundTexture) =>
				  {
					  holders.Add(holder);
					  foundTexture = texture;

					  return true;
				  }));

			return result;
		}

		private static SimpleImageModel CreateSimpleImageModel(string textureName)
		{
			var result = new SimpleImageModel
			{
				TextureName = textureName,
				TextureRegion = new TextureRegionModel
				{
					TextureRegionMode = TextureRegionMode.Simple,
					TextureBox = new Rectangle(0, 0, 16, 16),
				},
			};

			return result;
		}

		[Theory]
		[InlineData(null)]
		[InlineData(" ")]
		public void GetImageFromModel_ThrowsAndLogs_WhenTheModelHasNoTextureName(string? textureName)
		{
			var loggingService = CreateLoggingService();
			var textureService = CreateTextureService(CreateTexture(), []);
			var imageService = CreateImageService(textureService, loggingService);
			var model = CreateSimpleImageModel(textureName!);

			var exception = Assert.Throws<ArgumentException>(() => imageService.GetImageFromModel(model));

			Assert.Contains("texture name", exception.Message);
			loggingService.Verify(e => e.LogAsError(nameof(ImageService), exception), Times.Once);
		}

		[Fact]
		public void GetImageFromModel_ChecksTheTextureOutWithTheImageAsTheHolder_ForASimpleImage()
		{
			var texture = CreateTexture();
			var holders = new List<object>();
			var imageService = CreateImageService(CreateTextureService(texture, holders));

			var result = imageService.GetImageFromModel<SimpleImage>(CreateSimpleImageModel("hero"));

			Assert.Same(texture, result.Texture);
			Assert.Same(result, Assert.Single(holders));
		}

		[Fact]
		public void GetImageFromModel_ChecksTheTextureOutWithTheImageAsTheHolder_ForACompositeImage()
		{
			var texture = CreateTexture();
			var holders = new List<object>();
			var imageService = CreateImageService(CreateTextureService(texture, holders));
			var model = new CompositeImageModel
			{
				TextureName = "hero",
				TextureRegions = [[new TextureRegionModel { TextureRegionMode = TextureRegionMode.Fill, TextureBox = new Rectangle(0, 0, 10, 10) }]],
			};

			var result = imageService.GetImageFromModel<CompositeImage>(model);

			Assert.Same(texture, result.Texture);
			Assert.Same(result, Assert.Single(holders));
		}

		public static TheoryData<string> InvalidCompositeRegionCases()
		{
			var result = new TheoryData<string>
			{
				"null",
				"no rows",
				"empty row",
				"null row",
				"null region",
			};

			return result;
		}

		private static TextureRegionModel[][] CreateInvalidCompositeRegions(string invalidCase)
		{
			var region = new TextureRegionModel { TextureRegionMode = TextureRegionMode.Fill, TextureBox = new Rectangle(0, 0, 10, 10) };
			TextureRegionModel[][] result = invalidCase switch
			{
				"null" => null!,
				"no rows" => [],
				"empty row" => [[region], []],
				"null row" => [[region], null!],
				"null region" => [[region, null!]],
				_ => throw new ArgumentOutOfRangeException(nameof(invalidCase)),
			};

			return result;
		}

		[Theory]
		[MemberData(nameof(InvalidCompositeRegionCases))]
		public void GetImageFromModel_ThrowsAClearError_BeforeCheckingOutTheTexture_WhenCompositeRegionsAreInvalid(string invalidCase)
		{
			var holders = new List<object>();
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), holders));
			var model = new CompositeImageModel
			{
				TextureName = "hero",
				TextureRegions = CreateInvalidCompositeRegions(invalidCase),
			};

			var exception = Assert.Throws<ArgumentException>(() => imageService.GetImageFromModel<CompositeImage>(model));

			Assert.Contains("Composite image does not have valid texture regions", exception.Message);
			Assert.Empty(holders);
		}

		private static TextureRegionModel CreateRegion(int width, int height)
		{
			var result = new TextureRegionModel
			{
				TextureRegionMode = TextureRegionMode.Fill,
				TextureBox = new Rectangle(0, 0, width, height),
			};

			return result;
		}

		public static TheoryData<string> MismatchedCompositeRegionCases()
		{
			var result = new TheoryData<string>
			{
				"column counts",
				"row widths",
				"column heights",
			};

			return result;
		}

		private static TextureRegionModel[][] CreateMismatchedCompositeRegions(string mismatchedCase)
		{
			TextureRegionModel[][] result = mismatchedCase switch
			{
				"column counts" => [[CreateRegion(10, 10)], [CreateRegion(10, 10), CreateRegion(10, 10)]],
				"row widths" => [[CreateRegion(10, 10), CreateRegion(10, 10)], [CreateRegion(10, 10), CreateRegion(20, 10)]],
				"column heights" => [[CreateRegion(10, 10), CreateRegion(10, 10)], [CreateRegion(10, 10), CreateRegion(10, 20)]],
				_ => throw new ArgumentOutOfRangeException(nameof(mismatchedCase)),
			};

			return result;
		}

		[Theory]
		[MemberData(nameof(MismatchedCompositeRegionCases))]
		public void GetImageFromModel_ThrowsBeforeCheckingOutTheTexture_WhenCompositeRegionsDoNotLineUp(string mismatchedCase)
		{
			var holders = new List<object>();
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), holders));
			var model = new CompositeImageModel
			{
				TextureName = "hero",
				TextureRegions = CreateMismatchedCompositeRegions(mismatchedCase),
			};

			var exception = Assert.Throws<ArgumentException>(() => imageService.GetImageFromModel<CompositeImage>(model));

			Assert.Contains("Composite image does not have valid texture regions", exception.Message);
			Assert.Empty(holders);
		}

		[Fact]
		public void GetImageFromModel_Throws_WhenAMiddleRegionOfACompositeImageIsSimple()
		{
			var holders = new List<object>();
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), holders));
			var simpleMiddle = new TextureRegionModel { TextureRegionMode = TextureRegionMode.Simple, TextureBox = new Rectangle(0, 0, 10, 10) };
			var model = new CompositeImageModel
			{
				TextureName = "hero",
				TextureRegions = [[CreateRegion(10, 10), simpleMiddle, CreateRegion(10, 10)]],
			};

			var exception = Assert.Throws<ArgumentException>(() => imageService.GetImageFromModel<CompositeImage>(model));

			Assert.Contains("row 0, column 1", exception.Message);
			Assert.Empty(holders);
		}

		[Fact]
		public void GetImageFromModel_AllowsSimpleCorners_OfACompositeImage()
		{
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), []));
			var simpleCorner = new TextureRegionModel { TextureRegionMode = TextureRegionMode.Simple, TextureBox = new Rectangle(0, 0, 10, 10) };
			var model = new CompositeImageModel
			{
				TextureName = "hero",
				TextureRegions = [[simpleCorner, CreateRegion(10, 10), simpleCorner]],
			};

			var result = imageService.GetImageFromModel<CompositeImage>(model);

			Assert.Equal(30f, result.Dimensions.Width);
		}

		[Fact]
		public void GetImageFromModel_ThrowsBeforeCheckingOutTheTexture_WhenASimpleImageHasNoTextureRegion()
		{
			var holders = new List<object>();
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), holders));
			var model = new SimpleImageModel
			{
				TextureName = "hero",
				TextureRegion = null!,
			};

			var exception = Assert.Throws<ArgumentException>(() => imageService.GetImageFromModel<SimpleImage>(model));

			Assert.Contains("texture region", exception.Message);
			Assert.Empty(holders);
		}

		[Fact]
		public void GetImageFromModel_ThrowsNamingTheModelType_ForAnImageModelItCannotBuild()
		{
			var holders = new List<object>();
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), holders));
			var model = new UnknownImageModel { TextureName = "hero" };

			var exception = Assert.Throws<ArgumentException>(() => imageService.GetImageFromModel(model));

			Assert.Contains(nameof(UnknownImageModel), exception.Message);
			Assert.Empty(holders);
		}

		[Fact]
		public void GetImageFromModel_BuildsTheTextureRegions_OfASimpleImage()
		{
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), []));
			var model = new SimpleImageModel
			{
				TextureName = "hero",
				TextureRegion = CreateRegion(16, 24),
			};

			var result = imageService.GetImageFromModel<SimpleImage>(model);

			Assert.Equal(new Rectangle(0, 0, 16, 24), result.TextureRegion.TextureBox);
			Assert.Equal((16f, 24f), (result.Dimensions.Width, result.Dimensions.Height));
		}

		[Fact]
		public void GetImageFromModel_Throws_WhenTheTextureIsNotFound()
		{
			var imageService = CreateImageService(new Mock<ITextureService>());

			var exception = Assert.Throws<ArgumentException>(() => imageService.GetImageFromModel<SimpleImage>(CreateSimpleImageModel("missing")));

			Assert.Contains("'missing'", exception.Message);
		}

		[Fact]
		public void GetImageFromModel_LogsTheTextureName_WhenTheTextureIsNotFound()
		{
			var loggingService = CreateLoggingService();
			var imageService = CreateImageService(new Mock<ITextureService>(), loggingService);

			_ = Record.Exception(() => imageService.GetImageFromModel<SimpleImage>(CreateSimpleImageModel("missing")));

			loggingService.Verify(e => e.LogAsError(nameof(ImageService), It.Is<ArgumentException>(exception => exception.Message.Contains("'missing'"))), Times.Once);
		}

		[Fact]
		public void GetImageFromModel_LogsNothing_WhenTheTextureIsFound()
		{
			var loggingService = CreateLoggingService();
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), []), loggingService);

			_ = imageService.GetImageFromModel<SimpleImage>(CreateSimpleImageModel("hero"));

			loggingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void GetImageFromModel_ThrowsAndLogs_WhenTheImageIsNotOfTheTypeAskedFor()
		{
			var loggingService = CreateLoggingService();
			var imageService = CreateImageService(CreateTextureService(CreateTexture(), []), loggingService);

			var exception = Assert.Throws<InvalidCastException>(() => imageService.GetImageFromModel<CompositeImage>(CreateSimpleImageModel("hero")));

			Assert.Contains(nameof(CompositeImage), exception.Message);
			loggingService.Verify(e => e.LogAsError(nameof(ImageService), It.IsAny<InvalidCastException>()), Times.Once);
		}
	}
}
