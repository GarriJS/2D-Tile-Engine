using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Monogame;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.SubAreas
{
	/// <summary>
	/// Represents a sub area.
	/// </summary>
	public class SubArea : ICanBeSerialized<SubAreaModel>
	{
		/// <summary>
		/// Gets or sets the width.
		/// </summary>
		public float Width { get; set; }

		/// <summary>
		/// Gets or sets the height.
		/// </summary>
		public float Height { get; set; }

		/// <summary>
		/// Gets the width and height as a vector.
		/// </summary>
		public Vector2 Size
		{
			get => new()
			{
				X = this.Width,
				Y = this.Height,
			};
		}

		/// <summary>
		/// Draws a one pixel wide outline of the sub area.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		public virtual void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var thisRectangle = new Rectangle
			{
				X = (int)(coordinates.X + offset.X),
				Y = (int)(coordinates.Y + offset.Y),
				Width = (int)this.Width,
				Height = (int)this.Height
			};
			var sideRectangles = thisRectangle.GetEdgeRectangles(1);

			foreach (var sideRectangle in sideRectangles)
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <summary>
		/// Determines if the sub area, placed at the location, contains the coordinate. The left and top edges are inside and the
		/// right and bottom edges are not, like <see cref="Rectangle"/>, so areas side by side never both contain a point.
		/// </summary>
		/// <param name="location">The location the sub area is placed at.</param>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the sub area contains the coordinate.</returns>
		public virtual bool Contains(Vector2 location, Vector2 coordinate)
		{
			var result = AreaContains(location, this.Size, coordinate);

			return result;
		}

		/// <summary>
		/// Determines if the area with the top left corner and size contains the coordinate. The left and top edges are inside and
		/// the right and bottom edges are not.
		/// </summary>
		/// <param name="topLeft">The top left corner.</param>
		/// <param name="size">The width and height.</param>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the area contains the coordinate.</returns>
		internal static bool AreaContains(Vector2 topLeft, Vector2 size, Vector2 coordinate)
		{
			var result = (topLeft.X <= coordinate.X) &&
						 (topLeft.X + size.X > coordinate.X) &&
						 (topLeft.Y <= coordinate.Y) &&
						 (topLeft.Y + size.Y > coordinate.Y);

			return result;
		}

		/// <summary>
		/// Determines if two areas, each given by its top left corner and size, overlap. Areas that only touch along an edge do
		/// not overlap, because the right and bottom edges are outside an area, as in <see cref="AreaContains"/>.
		/// </summary>
		/// <param name="topLeft">The top left corner of the first area.</param>
		/// <param name="size">The width and height of the first area.</param>
		/// <param name="otherTopLeft">The top left corner of the other area.</param>
		/// <param name="otherSize">The width and height of the other area.</param>
		/// <returns>A value indicating whether the areas overlap.</returns>
		internal static bool AreasOverlap(Vector2 topLeft, Vector2 size, Vector2 otherTopLeft, Vector2 otherSize)
		{
			var result = (topLeft.X < otherTopLeft.X + otherSize.X) &&
						 (otherTopLeft.X < topLeft.X + size.X) &&
						 (topLeft.Y < otherTopLeft.Y + otherSize.Y) &&
						 (otherTopLeft.Y < topLeft.Y + size.Y);

			return result;
		}

		/// <summary>
		/// Converts the sub area to a rectangle.
		/// </summary>
		/// <param name="location">The location of the rectangle.</param>
		/// <returns>The rectangle.</returns>
		public virtual Rectangle ToRectangle(Vector2? location)
		{
			location ??= default;
			var result = new Rectangle
			{
				X = (int)location.Value.X,
				Y = (int)location.Value.Y,
				Width = (int)this.Width,
				Height = (int)this.Height
			};

			return result;
		}

		/// <inheritdoc />
		public virtual SubAreaModel ToModel()
		{
			var result = new SubAreaModel
			{
				Width = this.Width,
				Height = this.Height
			};

			return result;
		}

		/// <summary>
		/// Gets the width and height as text, for debugging.
		/// </summary>
		/// <returns>The sub area as text.</returns>
		public override string ToString()
		{
			var result = "{Width:" + this.Width + " Height:" + this.Height + "}";

			return result;
		}
	}
}
