using Engine.Monogame;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas
{
	/// <summary>
	/// Contains the rectangle code shared by areas, sub areas and collision areas: testing and drawing outlines. Every area's left and top edges are inside it and its right and bottom edges are not, like
	/// <see cref="Rectangle"/>, so areas side by side never both contain a point and never overlap.
	/// </summary>
	internal static class AreaGeometry
	{
		/// <summary>
		/// Determines if the area with the top left corner and size contains the coordinate.
		/// </summary>
		/// <param name="topLeft">The top left corner.</param>
		/// <param name="size">The width and height.</param>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the area contains the coordinate.</returns>
		internal static bool Contains(Vector2 topLeft, Vector2 size, Vector2 coordinate)
		{
			var result = (topLeft.X <= coordinate.X) &&
						 (topLeft.X + size.X > coordinate.X) &&
						 (topLeft.Y <= coordinate.Y) &&
						 (topLeft.Y + size.Y > coordinate.Y);

			return result;
		}

		/// <summary>
		/// Determines if two areas, each given by its top left corner and size, overlap. Areas that only touch along an edge do
		/// not overlap.
		/// </summary>
		/// <param name="topLeft">The top left corner of the first area.</param>
		/// <param name="size">The width and height of the first area.</param>
		/// <param name="otherTopLeft">The top left corner of the other area.</param>
		/// <param name="otherSize">The width and height of the other area.</param>
		/// <returns>A value indicating whether the areas overlap.</returns>
		internal static bool Overlaps(Vector2 topLeft, Vector2 size, Vector2 otherTopLeft, Vector2 otherSize)
		{
			var result = (topLeft.X < otherTopLeft.X + otherSize.X) &&
						 (otherTopLeft.X < topLeft.X + size.X) &&
						 (topLeft.Y < otherTopLeft.Y + otherSize.Y) &&
						 (otherTopLeft.Y < topLeft.Y + size.Y);

			return result;
		}

		/// <summary>
		/// Draws a one pixel wide outline of the area with the top left corner and size, cut to whole pixels.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="topLeft">The top left corner.</param>
		/// <param name="size">The width and height.</param>
		/// <param name="color">The color.</param>
		internal static void DrawOutline(DrawContext drawContext, Vector2 topLeft, Vector2 size, Color color)
		{
			var rectangle = topLeft.ToPixelRectangle(size);

			// The same edges as RectangleExtensions.GetEdgeRectangles, drawn directly, as its iterator would allocate for every
			// outline drawn each frame.
			var top = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, 1);
			var bottom = new Rectangle(rectangle.X, rectangle.Bottom - 1, rectangle.Width, 1);
			var left = new Rectangle(rectangle.X, rectangle.Y, 1, rectangle.Height);
			var right = new Rectangle(rectangle.Right - 1, rectangle.Y, 1, rectangle.Height);
			drawContext.DrawingService.DrawRectangle(top, color);
			drawContext.DrawingService.DrawRectangle(bottom, color);
			drawContext.DrawingService.DrawRectangle(left, color);
			drawContext.DrawingService.DrawRectangle(right, color);
		}
	}
}
