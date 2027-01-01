using Engine.DiskModels.Drawing;
using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Drawing
{
	[Collection(EngineCollection.Name)]
	public sealed class CompositeImageDrawingTests(EngineHost engineHost)
	{
		/// <summary>
		/// The name the nine-slice texture is registered under.
		/// </summary>
		private const string TextureName = "integration_nine_slice";

		/// <summary>
		/// The width and height of each of the nine parts of the texture, in pixels.
		/// </summary>
		private const int PartSize = 2;

		/// <summary>
		/// Where the image is drawn.
		/// </summary>
		private static readonly Vector2 DrawPosition = new(10, 10);

		/// <summary>
		/// Gets the color of each of the nine parts, row by row: a distinct color for each corner, one for the top and bottom
		/// edges, one for the left and right edges, and white for the middle.
		/// </summary>
		private static Color[][] PartColors { get; } =
		[
			[Color.Red, Color.Cyan, Color.Lime],
			[Color.Orange, Color.White, Color.Orange],
			[Color.Blue, Color.Cyan, Color.Yellow],
		];

		/// <summary>
		/// Builds the 6 by 6 pixel texture: three rows and columns of 2 by 2 pixel parts.
		/// </summary>
		/// <returns>The texture's pixels, row by row.</returns>
		private static Color[] CreateTextureColors()
		{
			var width = PartSize * 3;
			var result = new Color[width * width];

			for (var y = 0; y < width; y++)
				for (var x = 0; x < width; x++)
					result[(y * width) + x] = PartColors[y / PartSize][x / PartSize];

			return result;
		}

		/// <summary>
		/// Builds the composite image model: one stretching texture region per part.
		/// </summary>
		/// <returns>The model.</returns>
		private static CompositeImageModel CreateModel()
		{
			var textureRegions = new TextureRegionModel[3][];

			for (var row = 0; row < 3; row++)
			{
				textureRegions[row] = new TextureRegionModel[3];

				for (var column = 0; column < 3; column++)
					textureRegions[row][column] = new TextureRegionModel
					{
						TextureRegionMode = TextureRegionMode.Fill,
						TextureBox = new Rectangle(column * PartSize, row * PartSize, PartSize, PartSize),
					};
			}

			var result = new CompositeImageModel
			{
				TextureName = TextureName,
				TextureRegions = textureRegions,
			};

			return result;
		}

		[SkippableTheory]
		[InlineData(6, 6)]
		[InlineData(20, 12)]
		[InlineData(40, 30)]
		public void CompositeImage_KeepsItsCornersAndStretchesItsMiddle_AtTheRequestedSize(int width, int height)
		{
			engineHost.SkipIfUnavailable();

			var (image, dimensions) = engineHost.Invoke(e =>
			{
				RegisterTexture(e, TextureName, PartSize * 3, CreateTextureColors());
				var compositeImage = e.Services.GetRequiredService<IImageService>().GetImageFromModel<CompositeImage>(CreateModel());
				var requestedSize = new SubArea
				{
					Width = width,
					Height = height,
				};
				compositeImage.SetDrawDimensions(requestedSize);
				var drawContext = e.Services.GetRequiredService<DrawContext>();
				var rendered = Render(e, $"CompositeImage_At{width}x{height}", () =>
				{
					drawContext.DrawingService.BeginDraw();
					compositeImage.Draw(new GameTime(), drawContext, DrawPosition, Color.White);
					drawContext.DrawingService.EndDraw();
				});
				var size = (compositeImage.Dimensions.Width, compositeImage.Dimensions.Height);

				return (rendered, size);
			});

			var left = (int)DrawPosition.X;
			var top = (int)DrawPosition.Y;
			var right = left + width - 1;
			var bottom = top + height - 1;
			Assert.Equal(((float)width, (float)height), dimensions);
			Assert.Equal(Color.Red, image.GetPixel(left, top));
			Assert.Equal(Color.Lime, image.GetPixel(right, top));
			Assert.Equal(Color.Blue, image.GetPixel(left, bottom));
			Assert.Equal(Color.Yellow, image.GetPixel(right, bottom));
			Assert.Equal(Color.White, image.GetPixel(left + (width / 2), top + (height / 2)));
			// The corners keep their size: the pixel just inside each corner is already the edge.
			Assert.Equal(Color.Cyan, image.GetPixel(left + PartSize, top));
			Assert.Equal(Color.Orange, image.GetPixel(left, top + PartSize));
			Assert.Equal(Background, image.GetPixel(right + 1, bottom + 1));
		}

		[SkippableFact]
		public void CompositeImage_IsDrawnAtTheSizeOfItsCorners_WhenAskedForLess()
		{
			engineHost.SkipIfUnavailable();

			var (image, dimensions) = engineHost.Invoke(e =>
			{
				RegisterTexture(e, TextureName, PartSize * 3, CreateTextureColors());
				var compositeImage = e.Services.GetRequiredService<IImageService>().GetImageFromModel<CompositeImage>(CreateModel());
				var requestedSize = new SubArea
				{
					Width = 1,
					Height = 1,
				};
				compositeImage.SetDrawDimensions(requestedSize);
				var drawContext = e.Services.GetRequiredService<DrawContext>();
				var rendered = Render(e, "CompositeImage_AskedForLessThanItsCorners", () =>
				{
					drawContext.DrawingService.BeginDraw();
					compositeImage.Draw(new GameTime(), drawContext, DrawPosition, Color.White);
					drawContext.DrawingService.EndDraw();
				});
				var size = (compositeImage.Dimensions.Width, compositeImage.Dimensions.Height);

				return (rendered, size);
			});

			var left = (int)DrawPosition.X;
			var top = (int)DrawPosition.Y;
			var cornersSize = PartSize * 2;
			Assert.Equal(((float)cornersSize, (float)cornersSize), dimensions);
			Assert.Equal(Color.Red, image.GetPixel(left, top));
			Assert.Equal(Color.Yellow, image.GetPixel(left + cornersSize - 1, top + cornersSize - 1));
			Assert.Equal(Background, image.GetPixel(left + cornersSize, top));
		}
	}
}
