using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class TransformedImageDrawingTests
	{
		private readonly Mock<IDrawingService> _drawingService = new();

		private static TextureRegion CreateRegion(TextureRegionMode mode, Rectangle textureBox, float width, float height)
		{
			var result = new TextureRegion
			{
				TextureRegionMode = mode,
				TextureBox = textureBox,
				DisplayArea = new SubArea { Width = width, Height = height },
			};

			return result;
		}

		private static SimpleImage CreateSimpleImage(TextureRegionMode mode, float width, float height)
		{
			var result = new SimpleImage
			{
				TextureName = "hero",
				Texture = null!,
				TextureRegion = CreateRegion(mode, new Rectangle(0, 0, 16, 16), width, height),
			};

			return result;
		}

		private void Draw(IAmAGraphic graphic, Vector2 coordinates, DrawTransform transform)
		{
			graphic.Draw(new GameTime(), CreateDrawContext(this._drawingService), coordinates, transform);
		}

		[Fact]
		public void SimpleImage_DrawsAsBefore_MovedByTheOrigin_WhenOnlyMoved()
		{
			var image = CreateSimpleImage(TextureRegionMode.Simple, 16, 16);
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 1), Tint = Color.Red };

			this.Draw(image, new Vector2(50, 50), transform);

			this._drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Vector2(42, 34), new Rectangle(0, 0, 16, 16), Color.Red), Times.Once);
			this._drawingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void SimpleImage_DrawsIntoAWholePixelRectangle_WhenFlipped()
		{
			var image = CreateSimpleImage(TextureRegionMode.Fill, 32, 16);
			var transform = DrawTransform.IDENTITY with { FlipHorizontally = true };

			this.Draw(image, new Vector2(10, 20), transform);

			this._drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Rectangle(10, 20, 32, 16), new Rectangle(0, 0, 16, 16), Color.White, SpriteEffects.FlipHorizontally), Times.Once);
		}

		[Fact]
		public void SimpleImage_ScalesAroundTheOrigin_WhenScaled()
		{
			var image = CreateSimpleImage(TextureRegionMode.Simple, 16, 16);
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 0.5f), Scale = new Vector2(2, 2) };

			this.Draw(image, new Vector2(50, 50), transform);

			this._drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Rectangle(34, 34, 32, 32), new Rectangle(0, 0, 16, 16), Color.White, SpriteEffects.None), Times.Once);
		}

		[Fact]
		public void SimpleImage_TurnsAroundTheOrigin_WhenRotated()
		{
			var image = CreateSimpleImage(TextureRegionMode.Simple, 16, 16);
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 0.5f), Rotation = MathHelper.PiOver2 };

			this.Draw(image, new Vector2(50, 50), transform);

			this._drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Vector2(50, 50), new Rectangle(0, 0, 16, 16), Color.White, MathHelper.PiOver2, new Vector2(8, 8), Vector2.One, SpriteEffects.None), Times.Once);
		}

		[Fact]
		public void SimpleImage_FoldsAFilledRegionsStretchIntoTheScale_WhenRotated()
		{
			var image = CreateSimpleImage(TextureRegionMode.Fill, 32, 16);
			var transform = DrawTransform.IDENTITY with { Rotation = 1, Scale = new Vector2(1, 3) };

			this.Draw(image, Vector2.Zero, transform);

			this._drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), Vector2.Zero, new Rectangle(0, 0, 16, 16), Color.White, 1, Vector2.Zero, new Vector2(2, 3), SpriteEffects.None), Times.Once);
		}

		[Fact]
		public void CompositeImage_MirrorsWhereEachRegionGoes_WhenFlipped()
		{
			var image = new CompositeImage
			{
				TextureName = "panel",
				Texture = null!,
				TextureRegions =
				[
					[
						CreateRegion(TextureRegionMode.Simple, new Rectangle(0, 0, 10, 10), 10, 10),
						CreateRegion(TextureRegionMode.Simple, new Rectangle(10, 0, 10, 10), 10, 10),
					],
				],
			};
			var transform = DrawTransform.IDENTITY with { FlipHorizontally = true };

			this.Draw(image, Vector2.Zero, transform);

			this._drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Rectangle(10, 0, 10, 10), new Rectangle(0, 0, 10, 10), Color.White, SpriteEffects.FlipHorizontally), Times.Once);
			this._drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Rectangle(0, 0, 10, 10), new Rectangle(10, 0, 10, 10), Color.White, SpriteEffects.FlipHorizontally), Times.Once);
		}

		[Fact]
		public void TiledRegion_DrawsEveryRepeat_WhenTransformed()
		{
			var image = new SimpleImage
			{
				TextureName = "grass",
				Texture = null!,
				TextureRegion = CreateRegion(TextureRegionMode.Tile, new Rectangle(0, 0, 10, 10), 30, 20),
			};
			var drawContext = CreateDrawContext(this._drawingService);
			drawContext.VisibleArea = new Rectangle(0, 0, 5, 5);
			var transform = DrawTransform.IDENTITY with { FlipVertically = true };

			image.Draw(new GameTime(), drawContext, Vector2.Zero, transform);

			this._drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Rectangle>(), new Rectangle(0, 0, 10, 10), Color.White, SpriteEffects.FlipVertically), Times.Exactly(6));
		}

		[Fact]
		public void Animation_DrawsItsCurrentFrameWithTheTransform()
		{
			var frame = new Mock<IAmAImage>();
			var animation = new SimpleAnimation
			{
				RandomState = 1,
				CurrentFrameIndex = 0,
				CurrentFrameDuration = 100,
				FrameMinDuration = null,
				FrameMaxDuration = null,
				ElapsedFrameDuration = 0,
				Frames = [frame.Object],
			};
			var drawContext = CreateDrawContext(this._drawingService);
			var transform = DrawTransform.IDENTITY with { Rotation = 2 };

			animation.Draw(new GameTime(), drawContext, new Vector2(3, 4), transform);

			frame.Verify(e => e.Draw(It.IsAny<GameTime>(), drawContext, new Vector2(3, 4), transform), Times.Once);
		}
	}
}
