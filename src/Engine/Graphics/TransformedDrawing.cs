using Engine.Graphics.Models;
using Engine.Monogame;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Graphics
{
	/// <summary>
	/// Draws one piece of an image, such as a region of a composite image or a repeat of a tiled one, with the whole image's
	/// transform, so the pieces flip, scale and rotate together around the image's origin.
	/// </summary>
	internal static class TransformedDrawing
	{
		/// <summary>
		/// Draws the piece. Without rotation it is drawn into a whole-pixel rectangle, so pieces stay sharp and still touch;
		/// with rotation it is drawn at the exact position.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="texture">The texture.</param>
		/// <param name="sourceRectangle">The part of the texture the piece shows.</param>
		/// <param name="pieceTopLeft">The piece's top left, relative to the image's top left, before flipping.</param>
		/// <param name="pieceSize">The size the piece is drawn at, before scaling.</param>
		/// <param name="imageSize">The size of the whole image, before scaling.</param>
		/// <param name="coordinates">The coordinates the image's origin is drawn at.</param>
		/// <param name="transform">The image's transform.</param>
		internal static void DrawPiece(DrawContext drawContext, Texture2D texture, Rectangle sourceRectangle, Vector2 pieceTopLeft, Vector2 pieceSize, Vector2 imageSize, Vector2 coordinates, DrawTransform transform)
		{
			if ((0 >= sourceRectangle.Width) ||
				(0 >= sourceRectangle.Height))
				return;

			// Flipping mirrors the piece's place in the image as well as its pixels, so the whole image mirrors.
			var mirroredTopLeft = new Vector2
			{
				X = (true == transform.FlipHorizontally) ? imageSize.X - (pieceTopLeft.X + pieceSize.X) : pieceTopLeft.X,
				Y = (true == transform.FlipVertically) ? imageSize.Y - (pieceTopLeft.Y + pieceSize.Y) : pieceTopLeft.Y,
			};
			var pivot = transform.Origin * imageSize;

			if (0 == transform.Rotation)
			{
				var topLeft = coordinates + ((mirroredTopLeft - pivot) * transform.Scale);
				var size = pieceSize * transform.Scale;
				var destinationRectangle = topLeft.ToPixelRectangle(size);
				drawContext.DrawingService.Draw(texture, destinationRectangle, sourceRectangle, transform.Tint, transform.Effects);

				return;
			}

			// The sprite batch scales and turns around an origin in source pixels, so the image's pivot is given in the piece's
			// own source pixels, and the piece's stretch is folded into its scale.
			var sourceSize = new Vector2
			{
				X = sourceRectangle.Width,
				Y = sourceRectangle.Height,
			};
			var pieceStretch = pieceSize / sourceSize;
			var origin = (pivot - mirroredTopLeft) / pieceStretch;
			var scale = pieceStretch * transform.Scale;
			drawContext.DrawingService.Draw(texture, coordinates, sourceRectangle, transform.Tint, transform.Rotation, origin, scale, transform.Effects);
		}
	}
}
