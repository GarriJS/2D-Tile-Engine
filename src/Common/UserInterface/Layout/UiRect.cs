using Microsoft.Xna.Framework;

namespace Common.UserInterface.Layout
{
	/// <summary>
	/// A rectangle in screen pixels. The right and bottom edges are exclusive.
	/// </summary>
	public readonly record struct UiRect(float X, float Y, float Width, float Height)
	{
		/// <summary>
		/// The x coordinate just past the right edge.
		/// </summary>
		public float Right => this.X + this.Width;

		/// <summary>
		/// The y coordinate just past the bottom edge.
		/// </summary>
		public float Bottom => this.Y + this.Height;

		/// <summary>
		/// Determines whether the point is inside the rectangle.
		/// </summary>
		public bool Contains(Vector2 point)
		{
			return (point.X >= this.X) && (point.X < this.Right) &&
				   (point.Y >= this.Y) && (point.Y < this.Bottom);
		}

		/// <summary>
		/// Shrinks the rectangle by the edges.
		/// </summary>
		public UiRect Deflate(UiEdges edges)
		{
			var result = new UiRect(
				this.X + edges.Left,
				this.Y + edges.Top,
				System.Math.Max(0, this.Width - edges.Horizontal),
				System.Math.Max(0, this.Height - edges.Vertical));

			return result;
		}
	}
}
