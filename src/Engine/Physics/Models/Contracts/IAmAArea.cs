using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Models.Contracts
{
	/// <summary>
	/// Represents a area.
	/// </summary>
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
		public Vector2 Size { get => new() { X = this.Width, Y = this.Height }; }

		/// <summary>
		/// Gets the bounds as a rectangle, cut to whole pixels.
		/// </summary>
		public Rectangle Bounds { get => new() { X = (int)this.Position.X, Y = (int)this.Position.Y, Width = (int)this.Width, Height = (int)this.Height }; }

		/// <summary>
		/// The area to a sub area.
		/// </summary>
		public SubArea ToSubArea { get => new() { Width = this.Width, Height = this.Height }; }

		/// <summary>
		/// Determines if a the area contains the coordinate.
		/// </summary>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the area contains the coordinate.</returns>
		public bool Contains(Vector2 coordinate);

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default);
	}
}
