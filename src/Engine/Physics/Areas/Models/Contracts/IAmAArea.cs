using Engine.Debugging.Models.Contracts;
using Engine.Physics.Positions.Models.Contracts;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.Contracts
{
	/// <summary>
	/// Represents an area: a size at a position.
	/// </summary>
	/// <remarks>
	/// It knows where it is, so it can be drawn on its own: as a drawable that outlines it every frame, or as a debug drawable
	/// that outlines it only in debug mode. Either way the outline is drawn in <see cref="OutlineColor"/>.
	/// </remarks>
	public interface IAmAArea : IHavePosition, IAmDrawable, IAmDebugDrawable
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
		/// Gets or sets the color the outline is drawn in.
		/// </summary>
		public Color OutlineColor { get; set; }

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
		public Rectangle Bounds
		{
			get => new()
			{
				X = (int)this.Position.X,
				Y = (int)this.Position.Y,
				Width = (int)this.Width,
				Height = (int)this.Height,
			};
		}

		/// <summary>
		/// Determines if the area contains the coordinate. The left and top edges are inside and the right and bottom edges are
		/// not, like <see cref="Rectangle"/> and <see cref="Bounds"/>, so areas side by side never both contain a point.
		/// </summary>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the area contains the coordinate.</returns>
		public bool Contains(Vector2 coordinate);
	}
}
