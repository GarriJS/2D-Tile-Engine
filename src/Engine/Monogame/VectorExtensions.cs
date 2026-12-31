using Microsoft.Xna.Framework;
using System;

namespace Engine.Monogame
{
	/// <summary>
	/// Provides extensions to the Monogame vector, for cutting positions to whole pixels. Every cut to pixels goes through
	/// here and rounds down, because a plain <c>(int)</c> cast rounds towards zero and puts negative coordinates one pixel off.
	/// </summary>
	public static class VectorExtensions
	{
		/// <summary>
		/// Gets the pixel the coordinates are in, rounding each coordinate down.
		/// </summary>
		/// <param name="coordinates">The coordinates.</param>
		/// <returns>The pixel.</returns>
		public static Point ToPixelPoint(this Vector2 coordinates)
		{
			var result = new Point
			{
				X = (int)MathF.Floor(coordinates.X),
				Y = (int)MathF.Floor(coordinates.Y),
			};

			return result;
		}

		/// <summary>
		/// Gets the rectangle of whole pixels for the area with the top left corner and size. Each edge is rounded down on its
		/// own, rather than the size, so two areas that touch still touch once they are cut to pixels.
		/// </summary>
		/// <param name="topLeft">The top left corner.</param>
		/// <param name="size">The width and height.</param>
		/// <returns>The rectangle.</returns>
		public static Rectangle ToPixelRectangle(this Vector2 topLeft, Vector2 size)
		{
			var topLeftPixel = topLeft.ToPixelPoint();
			var bottomRightPixel = (topLeft + size).ToPixelPoint();
			var result = new Rectangle
			{
				X = topLeftPixel.X,
				Y = topLeftPixel.Y,
				Width = bottomRightPixel.X - topLeftPixel.X,
				Height = bottomRightPixel.Y - topLeftPixel.Y,
			};

			return result;
		}
	}
}
