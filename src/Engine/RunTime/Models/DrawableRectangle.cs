using Engine.Debugging.Models.Contracts;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models
{
	/// <summary>
	/// Represents a drawable rectangle.
	/// </summary>
	public sealed class DrawableRectangle : IAmDrawable, IAmDebugDrawable
	{
		/// <summary>
		/// Gets or sets the draw layer.
		/// </summary>
		public required int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the color.
		/// </summary>
		public Color Color { get; set; } = Color.MonoGameOrange;

		/// <summary>
		/// Gets or sets the color.
		/// </summary>
		public Color DebugColor { get; set; } = Color.MonoGameOrange;

		/// <summary>
		/// Gets or sets the rectangle.
		/// </summary>
		public required Rectangle Rectangle { get; set; }

		/// <summary>
		/// Draws the drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			drawContext.DrawingService.DrawRectangle(this.Rectangle, this.Color);
		}

		/// <summary>
		/// Draws the debug drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			drawContext.DrawingService.DrawRectangle(this.Rectangle, this.DebugColor);
		}
	}
}
