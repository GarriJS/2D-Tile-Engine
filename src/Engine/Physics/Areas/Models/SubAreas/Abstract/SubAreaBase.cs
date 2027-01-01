using Engine.Core.Files.Models.Contracts;
using Engine.Debugging.Models.Contracts;
using Engine.DiskModels.Physics.Abstract;
using Engine.Monogame;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.SubAreas.Abstract
{
	/// <summary>
	/// Represents a size with no position of its own, which its owner places at a location. Testing, measuring and drawing all
	/// follow <see cref="GetTopLeft"/>, so each kind of sub area only decides where it sits relative to that location and how
	/// it is saved.
	/// </summary>
	public abstract class SubAreaBase : IAmSubDrawable, IAmDebugSubDrawable, ICanBeSerialized<SubAreaBaseModel>
	{
		/// <summary>
		/// Gets or sets the width.
		/// </summary>
		public required float Width { get; set; }

		/// <summary>
		/// Gets or sets the height.
		/// </summary>
		public required float Height { get; set; }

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
		/// Gets the top left corner of the sub area when it is placed at the location.
		/// </summary>
		/// <param name="location">The location the sub area is placed at.</param>
		/// <returns>The top left corner.</returns>
		public abstract Vector2 GetTopLeft(Vector2 location);

		/// <summary>
		/// Determines if the sub area, placed at the location, contains the coordinate. The left and top edges are inside and the
		/// right and bottom edges are not, like <see cref="Rectangle"/>, so areas side by side never both contain a point.
		/// </summary>
		/// <param name="location">The location the sub area is placed at.</param>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the sub area contains the coordinate.</returns>
		public bool Contains(Vector2 location, Vector2 coordinate)
		{
			var topLeft = this.GetTopLeft(location);
			var result = AreaGeometry.Contains(topLeft, this.Size, coordinate);

			return result;
		}

		/// <summary>
		/// Converts the sub area, placed at the location, to a rectangle cut to whole pixels.
		/// </summary>
		/// <param name="location">The location the sub area is placed at.</param>
		/// <returns>The rectangle.</returns>
		public Rectangle ToRectangle(Vector2 location)
		{
			var topLeft = this.GetTopLeft(location);
			var result = topLeft.ToPixelRectangle(this.Size);

			return result;
		}

		/// <inheritdoc />
		/// <remarks>Draws a one pixel wide outline of the sub area, placed at the coordinates moved by the offset.</remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var topLeft = this.GetTopLeft(coordinates + offset);
			AreaGeometry.DrawOutline(drawContext, topLeft, this.Size, color);
		}

		/// <inheritdoc />
		/// <remarks>Draws a one pixel wide outline of the sub area, placed at the coordinates moved by the offset.</remarks>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var topLeft = this.GetTopLeft(coordinates + offset);
			AreaGeometry.DrawOutline(drawContext, topLeft, this.Size, color);
		}

		/// <inheritdoc />
		public abstract SubAreaBaseModel ToModel();
	}
}
