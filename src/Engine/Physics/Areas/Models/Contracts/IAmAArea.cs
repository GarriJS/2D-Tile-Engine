using Engine.Physics.Positions.Models.Contracts;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.Contracts
{
	/// <summary>
	/// Represents an area: a size at a position.
	/// </summary>
	/// <remarks>
	/// An area is only geometry and is not drawn on its own. To see it, wrap it in an <see cref="AreaOutline"/>, which holds
	/// the draw layer and color and can be added as a drawable or a debug drawable.
	/// </remarks>
	public interface IAmAArea : IHavePosition
	{
		/// <summary>
		/// Gets the width.
		/// </summary>
		public float Width { get; }

		/// <summary>
		/// Gets the height.
		/// </summary>
		public float Height { get; }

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
		/// Gets the bounds as a rectangle, cut to whole pixels.
		/// </summary>
		/// <remarks>
		/// Each area defines its own, as the position is not always the top left corner.
		/// </remarks>
		public Rectangle Bounds { get; }

		/// <summary>
		/// Determines if the area contains the coordinate. The left and top edges are inside and the right and bottom edges are
		/// not, like <see cref="Rectangle"/> and <see cref="Bounds"/>, so areas side by side never both contain a point.
		/// </summary>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the area contains the coordinate.</returns>
		public bool Contains(Vector2 coordinate);

		/// <summary>
		/// Draws a one pixel wide outline of the area at its position.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="color">The color of the outline.</param>
		public void DrawOutline(GameTime gameTime, DrawContext drawContext, Color color);
	}
}
