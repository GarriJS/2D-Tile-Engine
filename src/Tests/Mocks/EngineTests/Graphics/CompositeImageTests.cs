using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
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
	public sealed class CompositeImageTests
	{
		private static CompositeImageModel CreateModel(int rows, int columns)
		{
			var textureRegions = Enumerable.Range(0, rows)
										   .Select(row => Enumerable.Range(0, columns)
																	.Select(column => new TextureRegionModel
																	{
																		TextureRegionMode = TextureRegionMode.Fill,
																		TextureBox = new Rectangle(column * 10, row * 10, 10, 10),
																	})
																	.ToArray())
										   .ToArray();
			var result = new CompositeImageModel
			{
				TextureName = "panel",
				TextureRegions = textureRegions,
			};

			return result;
		}

		private static CompositeImage LoadImage(CompositeImageModel model)
		{
			var areaService = new Mock<IAreaService>();
			areaService.Setup(e => e.GetSubAreaFromModel(It.IsAny<SubAreaModel>()))
					   .Returns((SubAreaModel e) => new SubArea { Width = e.Width, Height = e.Height });
			var graphicService = new GraphicService(areaService.Object, new Mock<IModelProcessingService>().Object, CreateLoggingService().Object);
			// A texture needs a graphics device to be created, which these tests do not have, and they never draw it.
			var texture = (Texture2D?)RuntimeHelpers.GetUninitializedObject(typeof(Texture2D));
			var textureService = new Mock<ITextureService>();
			textureService.Setup(e => e.TryCheckoutTexture(It.IsAny<string>(), It.IsAny<object>(), out texture))
						  .Returns(true);
			var imageService = new ImageService(textureService.Object, graphicService, CreateLoggingService().Object);
			var result = imageService.GetImageFromModel<CompositeImage>(model);

			return result;
		}

		[Theory]
		[InlineData(2, 3)]
		[InlineData(3, 2)]
		[InlineData(1, 4)]
		[InlineData(4, 1)]
		public void GetImageFromModel_LoadsEveryRegion_WhenNotSquare(int rows, int columns)
		{
			var model = CreateModel(rows, columns);

			var result = LoadImage(model);

			Assert.Equal(rows, result.TextureRegions!.Length);
			Assert.All(result.TextureRegions, row => Assert.Equal(columns, row.Count(e => e is not null)));
			Assert.Equal((columns * 10f, rows * 10f), (result.Dimensions.Width, result.Dimensions.Height));
		}

		[Theory]
		[InlineData(3, 3)]
		[InlineData(3, 4)]
		[InlineData(4, 3)]
		[InlineData(5, 3)]
		public void SetDrawDimensions_StretchesOnlyTheMiddle_ToTheRequestedSize(int rows, int columns)
		{
			var image = LoadImage(CreateModel(rows, columns));

			image.SetDrawDimensions(new SubArea { Width = 100, Height = 80 });

			Assert.All(image.TextureRegions, row => Assert.Equal(100f, row.Sum(e => e.DisplayArea.Width), 3));
			Assert.All(Enumerable.Range(0, columns), column => Assert.Equal(80f, image.TextureRegions.Sum(e => e[column].DisplayArea.Height), 3));
			Assert.All(image.TextureRegions, row => Assert.Equal((10f, 10f), (row[0].DisplayArea.Width, row[^1].DisplayArea.Width)));
			Assert.All(image.TextureRegions[0].Concat(image.TextureRegions[^1]), e => Assert.Equal(10f, e.DisplayArea.Height));
		}

		[Theory]
		[InlineData(1, 1, 10, 10)]
		[InlineData(2, 2, 20, 20)]
		[InlineData(1, 3, 100, 10)]
		[InlineData(3, 1, 10, 80)]
		[InlineData(2, 3, 100, 20)]
		[InlineData(3, 2, 20, 80)]
		public void SetDrawDimensions_StretchesOnlyTheWayItHasAMiddle_WithOneOrTwoRowsOrColumns(int rows, int columns, float expectedWidth, float expectedHeight)
		{
			var image = LoadImage(CreateModel(rows, columns));

			image.SetDrawDimensions(new SubArea { Width = 100, Height = 80 });

			Assert.Equal((expectedWidth, expectedHeight), (image.Dimensions.Width, image.Dimensions.Height));
			Assert.All(image.TextureRegions, row => Assert.Equal(expectedWidth, row.Sum(e => e.DisplayArea.Width), 3));
			Assert.All(Enumerable.Range(0, columns), column => Assert.Equal(expectedHeight, image.TextureRegions.Sum(e => e[column].DisplayArea.Height), 3));
		}

		[Fact]
		public void Dimensions_FollowsSetDrawDimensions_WithoutBuildingANewObjectEachRead()
		{
			var image = LoadImage(CreateModel(3, 3));
			var dimensionsBefore = image.Dimensions;

			image.SetDrawDimensions(new SubArea { Width = 100, Height = 80 });

			Assert.Same(dimensionsBefore, image.Dimensions);
			Assert.Equal((100f, 80f), (image.Dimensions.Width, image.Dimensions.Height));
		}

		[Fact]
		public void Dimensions_IsTheSizeOfTheCorners_WhenAskedForLess()
		{
			var image = LoadImage(CreateModel(3, 3));

			image.SetDrawDimensions(new SubArea { Width = 5, Height = 5 });

			Assert.Equal((20f, 20f), (image.Dimensions.Width, image.Dimensions.Height));
		}

		[Fact]
		public void Dimensions_FollowsTheTextureRegions_WhenTheyAreReplaced()
		{
			var image = LoadImage(CreateModel(3, 3));
			var smallerImage = LoadImage(CreateModel(1, 2));

			image.TextureRegions = smallerImage.TextureRegions;

			Assert.Equal((20f, 10f), (image.Dimensions.Width, image.Dimensions.Height));
		}

		[Fact]
		public void ToModel_KeepsEveryTextureRegion()
		{
			var model = CreateModel(2, 3);
			var image = LoadImage(model);

			var result = Assert.IsType<CompositeImageModel>(image.ToModel());

			Assert.Equal("panel", result.TextureName);
			Assert.Equal(2, result.TextureRegions!.Length);
			Assert.All(result.TextureRegions, row => Assert.Equal(3, row.Length));
			Assert.Equal(model.TextureRegions![1][2].TextureBox, result.TextureRegions![1][2].TextureBox);
		}
	}
}
