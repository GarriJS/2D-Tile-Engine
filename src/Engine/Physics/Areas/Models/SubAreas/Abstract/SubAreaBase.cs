using Engine.Core.Files.Models.Contract;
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
			var result = new Rectangle
			{
				X = (int)topLeft.X,
				Y = (int)topLeft.Y,
				Width = (int)this.Width,
				Height = (int)this.Height
			};

			return result;
		}

		/// <inheritdoc />
		/// <remarks>Draws a one pixel wide outline of the sub area, placed at the coordinates moved by the offset.</remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			this.DrawOutline(drawContext, coordinates + offset, color);
		}

		/// <inheritdoc />
		/// <remarks>Draws a one pixel wide outline of the sub area, placed at the coordinates moved by the offset.</remarks>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			this.DrawOutline(drawContext, coordinates + offset, color);
		}

		/// <summary>
		/// Draws a one pixel wide outline of the sub area, placed at the location.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="location">The location the sub area is placed at.</param>
		/// <param name="color">The color.</param>
		private void DrawOutline(DrawContext drawContext, Vector2 location, Color color)
		{
			var thisRectangle = this.ToRectangle(location);
			var sideRectangles = thisRectangle.GetEdgeRectangles(1);

			foreach (var sideRectangle in sideRectangles)
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <inheritdoc />
		public abstract SubAreaBaseModel ToModel();
	}
}
