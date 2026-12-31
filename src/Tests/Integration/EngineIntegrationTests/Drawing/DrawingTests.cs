using Engine.Cameras.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Drawing
{
	[Collection(EngineCollection.Name)]
	public sealed class DrawingTests(EngineHost engineHost)
	{
		[SkippableFact]
		public void DrawingService_DrawRectangle_FillsOnlyTheRectangle()
		{
			Skip.IfNot(engineHost.IsAvailable, engineHost.UnavailableReason);
			var rectangle = new Rectangle(10, 20, 30, 40);

			var image = engineHost.Invoke(e => Render(e, nameof(DrawingService_DrawRectangle_FillsOnlyTheRectangle), () =>
			{
				var drawingService = e.Services.GetRequiredService<IDrawingService>();
				drawingService.BeginDraw();
				drawingService.DrawRectangle(rectangle, Color.Red);
				drawingService.EndDraw();
			}));

			Assert.Equal(Color.Red, image.GetPixel(rectangle.Left, rectangle.Top));
			Assert.Equal(Color.Red, image.GetPixel(rectangle.Right - 1, rectangle.Bottom - 1));
			Assert.Equal(Background, image.GetPixel(rectangle.Right, rectangle.Bottom));
			Assert.Equal(Background, image.GetPixel(rectangle.Left - 1, rectangle.Top));
		}

		[SkippableFact]
		public void ImageService_FilledSimpleImage_StretchesItsTextureWithoutBlurring()
		{
			Skip.IfNot(engineHost.IsAvailable, engineHost.UnavailableReason);
			Color[] quadrants = [Color.Red, Color.Lime, Color.Blue, Color.White];
			var imageModel = new SimpleImageModel
			{
				TextureName = "integration_quadrants",
				TextureRegion = new TextureRegionModel
				{
					TextureRegionType = TextureRegionType.Fill,
					TextureBox = new Rectangle(0, 0, 2, 2),
					DisplayArea = new SubAreaModel
					{
						Width = 20,
						Height = 20,
					},
				},
			};

			var image = engineHost.Invoke(e =>
			{
				RegisterTexture(e, imageModel.TextureName, 2, quadrants);
				var simpleImage = e.Services.GetRequiredService<IImageService>().GetImageFromModel(imageModel);
				var drawContext = e.Services.GetRequiredService<DrawContext>();

				return Render(e, nameof(ImageService_FilledSimpleImage_StretchesItsTextureWithoutBlurring), () =>
				{
					drawContext.DrawingService.BeginDraw();
					simpleImage.Draw(new GameTime(), drawContext, new Vector2(50, 50), Color.White);
					drawContext.DrawingService.EndDraw();
				});
			});

			// Each texel covers a 10 pixel square, and point sampling keeps every edge sharp.
			Assert.Equal(Color.Red, image.GetPixel(50, 50));
			Assert.Equal(Color.Red, image.GetPixel(59, 59));
			Assert.Equal(Color.Lime, image.GetPixel(60, 50));
			Assert.Equal(Color.Blue, image.GetPixel(50, 60));
			Assert.Equal(Color.White, image.GetPixel(69, 69));
			Assert.Equal(Background, image.GetPixel(70, 70));
		}

		[SkippableFact]
		public void WorldDrawService_DrawsThroughTheCamera_WithTheCameraPositionAtTheScreenCenter()
		{
			Skip.IfNot(engineHost.IsAvailable, engineHost.UnavailableReason);
			var drawable = new DrawableRectangle
			{
				DrawLayer = 0,
				Rectangle = new Rectangle(1000, 1000, 10, 10),
				Color = Color.Yellow,
			};

			var image = engineHost.Invoke(e =>
			{
				var worldDrawService = e.Services.GetRequiredService<IRuntimeWorldDrawService>();
				var camera = e.Services.GetRequiredService<ICameraService>().Camera;
				var cameraCoordinates = camera.Position.Coordinates;
				camera.Position.Coordinates = new Vector2(1000, 1000);
				worldDrawService.AddDrawable(drawable);

				try
				{
					return Render(e, nameof(WorldDrawService_DrawsThroughTheCamera_WithTheCameraPositionAtTheScreenCenter), () =>
					{
						((IDrawable)worldDrawService).Draw(new GameTime());
					});
				}
				finally
				{
					worldDrawService.RemoveDrawable(drawable);
					camera.Position.Coordinates = cameraCoordinates;
				}
			});

			var screenCenterX = EngineHost.WindowWidth / 2;
			var screenCenterY = EngineHost.WindowHeight / 2;
			Assert.Equal(Color.Yellow, image.GetPixel(screenCenterX, screenCenterY));
			Assert.Equal(Color.Yellow, image.GetPixel(screenCenterX + 9, screenCenterY + 9));
			Assert.Equal(Background, image.GetPixel(screenCenterX - 1, screenCenterY - 1));
			Assert.Equal(Background, image.GetPixel(screenCenterX + 10, screenCenterY + 10));
		}
	}
}
