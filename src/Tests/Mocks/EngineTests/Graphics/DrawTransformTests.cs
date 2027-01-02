using Engine.DiskModels.Drawing;
using Engine.Graphics.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EngineTests.Graphics
{
	public sealed class DrawTransformTests
	{
		[Fact]
		public void Identity_DrawsAGraphicAsItIs()
		{
			var result = DrawTransform.IDENTITY;

			Assert.Equal(0, result.Rotation);
			Assert.Equal(Vector2.One, result.Scale);
			Assert.Equal(Vector2.Zero, result.Origin);
			Assert.False(result.FlipHorizontally);
			Assert.False(result.FlipVertically);
			Assert.Equal(Color.White, result.Tint);
			Assert.True(result.IsMoveOnly);
		}

		[Fact]
		public void IsMoveOnly_IsTrue_ForAnOriginAndATint()
		{
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 1), Tint = Color.Red };

			Assert.True(transform.IsMoveOnly);
		}

		[Fact]
		public void IsMoveOnly_IsFalse_ForARotationAScaleOrAFlip()
		{
			Assert.False((DrawTransform.IDENTITY with { Rotation = 1 }).IsMoveOnly);
			Assert.False((DrawTransform.IDENTITY with { Scale = new Vector2(2, 1) }).IsMoveOnly);
			Assert.False((DrawTransform.IDENTITY with { FlipHorizontally = true }).IsMoveOnly);
			Assert.False((DrawTransform.IDENTITY with { FlipVertically = true }).IsMoveOnly);
		}

		[Theory]
		[InlineData(false, false, SpriteEffects.None)]
		[InlineData(true, false, SpriteEffects.FlipHorizontally)]
		[InlineData(false, true, SpriteEffects.FlipVertically)]
		[InlineData(true, true, SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically)]
		public void Effects_FollowTheFlips(bool flipHorizontally, bool flipVertically, SpriteEffects expected)
		{
			var transform = DrawTransform.IDENTITY with { FlipHorizontally = flipHorizontally, FlipVertically = flipVertically };

			Assert.Equal(expected, transform.Effects);
		}

		[Fact]
		public void GetTopLeft_PutsTheOriginAtTheCoordinates()
		{
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 1) };

			var result = transform.GetTopLeft(new Vector2(50, 50), new Vector2(10, 20));

			Assert.Equal(new Vector2(45, 30), result);
		}

		[Fact]
		public void GetBounds_IsTheWholePixelBox_ForTheIdentity()
		{
			var result = DrawTransform.IDENTITY.GetBounds(new Vector2(1.5f, 2.5f), new Vector2(10, 10));

			Assert.Equal(new Rectangle(1, 2, 10, 10), result);
		}

		[Fact]
		public void GetBounds_ScalesAroundTheOrigin()
		{
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 0.5f), Scale = new Vector2(2, 2) };

			var result = transform.GetBounds(new Vector2(50, 50), new Vector2(10, 20));

			Assert.Equal(new Rectangle(40, 30, 20, 40), result);
		}

		[Fact]
		public void GetBounds_IsTheSame_WhenFlipped()
		{
			var flipped = DrawTransform.IDENTITY with { FlipHorizontally = true, FlipVertically = true };

			var result = flipped.GetBounds(new Vector2(5, 5), new Vector2(10, 20));

			Assert.Equal(new Rectangle(5, 5, 10, 20), result);
		}

		[Fact]
		public void GetBounds_TurnsWithTheRotation()
		{
			var transform = DrawTransform.IDENTITY with { Origin = new Vector2(0.5f, 0.5f), Rotation = MathHelper.PiOver2 };

			var result = transform.GetBounds(new Vector2(50, 50), new Vector2(10, 20));

			// A quarter turn swaps the width and height; the bounds may grow by a pixel from rounding the corners outwards.
			Assert.InRange(result.Left, 39, 40);
			Assert.InRange(result.Right, 60, 61);
			Assert.InRange(result.Top, 44, 45);
			Assert.InRange(result.Bottom, 55, 56);
		}

		[Fact]
		public void ToModel_KeepsEveryValue()
		{
			var transform = new DrawTransform
			{
				Rotation = 1.5f,
				Scale = new Vector2(2, 3),
				Origin = new Vector2(0.5f, 1),
				FlipHorizontally = true,
				FlipVertically = false,
				Tint = Color.Red,
			};

			var result = transform.ToModel();

			Assert.Equal((1.5f, 2f, 3f, 0.5f, 1f), (result.Rotation, result.ScaleX, result.ScaleY, result.OriginX, result.OriginY));
			Assert.Equal((true, false, Color.Red), (result.FlipHorizontally, result.FlipVertically, result.Tint));
		}

		[Fact]
		public void DrawTransformModel_DefaultsToTheIdentity()
		{
			var model = new DrawTransformModel();

			Assert.Equal((0f, 1f, 1f, 0f, 0f), (model.Rotation, model.ScaleX, model.ScaleY, model.OriginX, model.OriginY));
			Assert.Equal((false, false, Color.White), (model.FlipHorizontally, model.FlipVertically, model.Tint));
		}
	}
}
