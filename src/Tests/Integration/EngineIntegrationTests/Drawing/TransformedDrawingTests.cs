using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Models;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Drawing
{
	[Collection(EngineCollection.Name)]
	public sealed class TransformedDrawingTests(EngineHost engineHost)
	{
		/// <summary>
		/// The name of the texture whose four pixels are red, lime, blue and white, from the top left, reading across.
		/// </summary>
		private const string QuadrantsTextureName = "integration_transform_quadrants";

		/// <summary>
		/// Renders a 20 by 20 image of the quadrants texture with the transform, its origin drawn at (50, 50).
		/// </summary>
		/// <param name="screenshotName">The screenshot name.</param>
		/// <param name="transform">The transform.</param>
		/// <returns>The rendered image.</returns>
		private RenderedImage RenderQuadrants(string screenshotName, DrawTransform transform)
		{
			var imageModel = new SimpleImageModel
			{
				TextureName = QuadrantsTextureName,
				TextureRegion = new TextureRegionModel
				{
					TextureRegionMode = TextureRegionMode.Fill,
					TextureBox = new Rectangle(0, 0, 2, 2),
					DisplayArea = new SubAreaModel
					{
						Width = 20,
						Height = 20,
					},
				},
			};

			var result = engineHost.Invoke(e =>
			{
				RegisterTexture(e, QuadrantsTextureName, 2, [Color.Red, Color.Lime, Color.Blue, Color.White]);
				IAmAGraphic image = e.Services.GetRequiredService<IImageService>().GetImageFromModel(imageModel);
				var drawContext = e.Services.GetRequiredService<DrawContext>();

				return Render(e, screenshotName, () =>
				{
					drawContext.DrawingService.BeginDraw();
					image.Draw(new GameTime(), drawContext, new Vector2(50, 50), transform);
					drawContext.DrawingService.EndDraw();
				});
			});

			return result;
		}

		[SkippableFact]
		public void Draw_MirrorsTheImage_WhenFlippedHorizontally()
		{
			engineHost.SkipIfUnavailable();
			var transform = DrawTransform.IDENTITY with { FlipHorizontally = true };

			var image = this.RenderQuadrants(nameof(Draw_MirrorsTheImage_WhenFlippedHorizontally), transform);

			Assert.Equal(Color.Lime, image.GetPixel(50, 50));
			Assert.Equal(Color.Red, image.GetPixel(69, 50));
			Assert.Equal(Color.White, image.GetPixel(50, 69));
			Assert.Equal(Color.Blue, image.GetPixel(69, 69));
			Assert.Equal(Background, image.GetPixel(70, 50));
		}

		[SkippableFact]
		public void Draw_TurnsTheImageClockwiseAroundItsCenter_WhenRotatedAQuarterTurn()
		{
			engineHost.SkipIfUnavailable();
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 0.5f), Rotation = MathHelper.PiOver2 };

			var image = this.RenderQuadrants(nameof(Draw_TurnsTheImageClockwiseAroundItsCenter_WhenRotatedAQuarterTurn), transform);

			// The image is centered on (50, 50), and a quarter turn clockwise moves the top left quadrant to the top right.
			Assert.Equal(Color.Blue, image.GetPixel(45, 45));
			Assert.Equal(Color.Red, image.GetPixel(55, 45));
			Assert.Equal(Color.Lime, image.GetPixel(55, 55));
			Assert.Equal(Color.White, image.GetPixel(45, 55));
			Assert.Equal(Background, image.GetPixel(62, 50));
		}

		[SkippableFact]
		public void Draw_DoublesTheImageAroundItsBottomMiddle_WhenScaled()
		{
			engineHost.SkipIfUnavailable();
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 1), Scale = new Vector2(2, 2) };

			var image = this.RenderQuadrants(nameof(Draw_DoublesTheImageAroundItsBottomMiddle_WhenScaled), transform);

			// The image grows to 40 by 40 with its bottom middle on (50, 50), so it spans 30 to 70 across and 10 to 50 down.
			Assert.Equal(Color.Red, image.GetPixel(30, 10));
			Assert.Equal(Color.Lime, image.GetPixel(69, 10));
			Assert.Equal(Color.White, image.GetPixel(69, 49));
			Assert.Equal(Background, image.GetPixel(50, 50));
			Assert.Equal(Background, image.GetPixel(29, 30));
		}
	}
}
