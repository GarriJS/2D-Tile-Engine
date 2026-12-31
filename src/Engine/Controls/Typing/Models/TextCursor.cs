using Engine.Graphics.Constants;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents the blinking bar that shows where typing goes in text being edited. Its owner places and draws it.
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
		public required double ElapsedFrameDuration { get; set; }

		/// <summary>
		/// Gets or sets the color.
		/// </summary>
		public required Color Color { get; set; }

		/// <summary>
		/// Gets or sets the position.
		/// </summary>
		public required TextPosition Position { get; set; }

		/// <inheritdoc />
		public required SubArea SubArea { get; set; }

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			if (true == this.Blink)
			{
				this.ElapsedFrameDuration += gameTime.ElapsedGameTime.TotalMilliseconds;

				if (this.ElapsedFrameDuration >= TextConstants.TEXT_CURSOR_BLINK_MILLISECONDS)
				{
					this.IsVisible = false == this.IsVisible;
					this.ElapsedFrameDuration = 0;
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
