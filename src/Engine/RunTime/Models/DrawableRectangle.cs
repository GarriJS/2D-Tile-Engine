using Engine.Debugging.Models.Contracts;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models
{
	/// <summary>
	/// Represents a filled, single-color rectangle that can be added to a draw runtime, such as to mark bounds while
	/// debugging.
	/// </summary>
	public sealed class DrawableRectangle : IAmDrawable, IAmDebugDrawable
	{
		/// <inheritdoc />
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

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			drawContext.DrawingService.DrawRectangle(this.Rectangle, this.Color);
		}

		/// <inheritdoc />
		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			drawContext.DrawingService.DrawRectangle(this.Rectangle, this.DebugColor);
		}
	}
}
