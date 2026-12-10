using Engine.Physics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents a text cursor.
	/// </summary>
	public sealed class TextCursor : IAmSubDrawable, IHaveASubArea
	{
		/// <summary>
		/// Get or sets a value indicating whether the text cursor should blink.
		/// </summary>
		public required bool Blink { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the text cursor is visible.
		/// </summary>
		public required bool IsVisible { get; set; }

		/// <summary>
		/// Gets or sets the current blink time in milliseconds.
		/// </summary>
		public required double ElaspedFrameDuration { get; set; }

		/// <summary>
		/// Gets or sets the color.
		/// </summary>
		public required Color Color { get; set; }

		/// <summary>
		/// Gets or sets the position.
		/// </summary>
		public required TextPosition Position { get; set; }

		/// <summary>
		/// Gets or sets the area.
		/// </summary>
		public required SubArea SubArea { get; set; }

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			if (this.Blink)
			{
				this.ElaspedFrameDuration += gameTime.ElapsedGameTime.TotalMilliseconds;

				if (this.ElaspedFrameDuration >= 500) // blink time is always 1/2 a second
				{
					this.IsVisible = false == this.IsVisible;
					this.ElaspedFrameDuration = 0;
				}
			}
			else if (false == this.IsVisible)
				this.IsVisible = true;

			if (false == this.IsVisible)
				return;

			drawContext.DrawingService.DrawRectangle(this.SubArea.ToRectangle(coordinates + offset), color);
		}
	}
}
