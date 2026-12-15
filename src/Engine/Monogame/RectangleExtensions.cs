using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.Monogame
{
	/// <summary>
	/// Provides extensions to the Monogame rectangle.
	/// </summary>
	public static class RectangleExtensions
	{
		/// <summary>
		/// Gets four rectangles representing the edges of the rectangle.
		/// </summary>
		/// <param name="rect">The initial rectangle.</param>
		/// <param name="thickness">The thickness of the edge rectangles.</param>
		/// <returns>The top, bottom, left and right edge rectangles, in that order.</returns>
		public static IEnumerable<Rectangle> GetEdgeRectangles(this Rectangle rect, int thickness)
		{
			var top = new Rectangle(rect.X, rect.Y, rect.Width, thickness);
			var bottom = new Rectangle(rect.X, rect.Bottom - thickness, rect.Width, thickness);
			var left = new Rectangle(rect.X, rect.Y, thickness, rect.Height);
			var right = new Rectangle(rect.Right - thickness, rect.Y, thickness, rect.Height);

			yield return top;

			yield return bottom;

			yield return left;

			yield return right;
		}
	}
}
