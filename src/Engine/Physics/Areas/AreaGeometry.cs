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
		/// Gets the box where two areas, each given by its top left corner and size, overlap.
		/// </summary>
		/// <param name="topLeft">The top left corner of the first area.</param>
		/// <param name="size">The width and height of the first area.</param>
		/// <param name="otherTopLeft">The top left corner of the other area.</param>
		/// <param name="otherSize">The width and height of the other area.</param>
		/// <returns>The top left corner and size of the overlap, with no size when the areas don't overlap.</returns>
		internal static (Vector2 TopLeft, Vector2 Size) GetIntersection(Vector2 topLeft, Vector2 size, Vector2 otherTopLeft, Vector2 otherSize)
		{
			var intersectionTopLeft = Vector2.Max(topLeft, otherTopLeft);
			var bottomRight = Vector2.Min(topLeft + size, otherTopLeft + otherSize);
			var intersectionSize = Vector2.Max(Vector2.Zero, bottomRight - intersectionTopLeft);
			var result = (intersectionTopLeft, intersectionSize);

			return result;
		}

		/// <summary>
		/// Gets the shortest move that takes the first area out of the other: along whichever axis they overlap less, away
		/// from the other area's center. Overlaps equal on both axes move along the horizontal one, and areas centered on the
		/// same point move left or up.
		/// </summary>
		/// <param name="topLeft">The top left corner of the first area.</param>
		/// <param name="size">The width and height of the first area.</param>
		/// <param name="otherTopLeft">The top left corner of the other area.</param>
		/// <param name="otherSize">The width and height of the other area.</param>
		/// <param name="intersectionSize">The size of their overlap, from <see cref="GetIntersection"/>.</param>
		/// <returns>The move, which is zero when the areas don't overlap.</returns>
		internal static Vector2 GetSeparation(Vector2 topLeft, Vector2 size, Vector2 otherTopLeft, Vector2 otherSize, Vector2 intersectionSize)
		{
			var center = topLeft + (size / 2);
			var otherCenter = otherTopLeft + (otherSize / 2);

			if (intersectionSize.X <= intersectionSize.Y)
			{
				var horizontalResult = new Vector2
				{
					X = (center.X <= otherCenter.X) ? -intersectionSize.X : intersectionSize.X,
					Y = 0,
				};

				return horizontalResult;
			}

			var result = new Vector2
			{
				X = 0,
				Y = (center.Y <= otherCenter.Y) ? -intersectionSize.Y : intersectionSize.Y,
			};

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
