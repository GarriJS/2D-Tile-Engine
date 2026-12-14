using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enum;
using Engine.Graphics.Models;
using Engine.Graphics.Services;
using Engine.Physics.Models.SubAreas;
using Engine.Physics.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using System.Runtime.CompilerServices;

namespace EngineTests.Graphics
{
	public class ImageServiceTests
	{
		private delegate bool TryCheckoutTextureCallback(string textureName, object holder, out Texture2D texture);

		private static Texture2D CreateTexture()
		{
			// A texture needs a graphics device to be created, which these tests do not have, and they never draw it.
			var result = (Texture2D)RuntimeHelpers.GetUninitializedObject(typeof(Texture2D));

			return result;
		}

		private static ImageService CreateImageService(Mock<ITextureService> textureService)
		{
			var areaService = new Mock<IAreaService>();
			areaService.Setup(e => e.GetSubAreaFromModel(It.IsAny<SubAreaModel>()))
					   .Returns((SubAreaModel e) => new SubArea { Width = e.Width, Height = e.Height });
			var graphicService = new GraphicService(areaService.Object, new Mock<IModelProcessingService>().Object);
			var result = new ImageService(textureService.Object, graphicService, new Mock<IGraphicsDeviceService>().Object);

			return result;
		}

		private static Mock<ITextureService> CreateTextureService(Texture2D texture, List<object> holders)
		{
			var result = new Mock<ITextureService>();
			result.Setup(e => e.TryCheckoutTexture("hero", It.IsAny<object>(), out It.Ref<Texture2D>.IsAny))
				  .Returns(new TryCheckoutTextureCallback((string textureName, object holder, out Texture2D foundTexture) =>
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
					TextureRegionType = TextureRegionType.Simple,
					TextureBox = new Rectangle(0, 0, 16, 16),
				},
			};

			return result;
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
				TextureRegions = [[new TextureRegionModel { TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(0, 0, 10, 10) }]],
			};

			var result = imageService.GetImageFromModel<CompositeImage>(model);

			Assert.Same(texture, result.Texture);
			Assert.Same(result, Assert.Single(holders));
		}

		[Fact]
		public void GetImageFromModel_UsesTheDebugTexture_WhenTheTextureIsNotFound()
		{
			var debugTexture = CreateTexture();
			var textureService = new Mock<ITextureService>();
			textureService.SetupGet(e => e.DebugTexture).Returns(debugTexture);
			var imageService = CreateImageService(textureService);

			var result = imageService.GetImageFromModel<SimpleImage>(CreateSimpleImageModel("missing"));

			Assert.Same(debugTexture, result.Texture);
		}
	}
}
