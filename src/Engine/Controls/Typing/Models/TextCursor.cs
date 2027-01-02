using Engine.Graphics.Constants;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents the blinking bar that shows where typing goes in text being edited. Its owner places and draws it.
	/// </summary>
	public sealed class TextCursor : IAmSubDrawable, IHaveASubArea
	{
		/// <summary>
		/// The game time the blink was last advanced to, or null before the cursor is first drawn.
		/// </summary>
		private TimeSpan? _advancedTo;

		/// <summary>
		/// Gets or sets a value indicating whether the text cursor should blink.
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
		/// <remarks>
		/// The blink follows the game clock, as <see cref="Graphics.Models.Abstract.AnimationBase"/> does, so a cursor drawn more than once
		/// in a frame does not blink faster.
		/// </remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			if (true == this.Blink)
			{
				var elapsed = this.AdvanceTo(gameTime);
				this.ElapsedFrameDuration += elapsed.TotalMilliseconds;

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

		/// <summary>
		/// Advances the blink to the game time.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <returns>The game time passed since the blink was last advanced, or the frame's elapsed time the first time.</returns>
		private TimeSpan AdvanceTo(GameTime gameTime)
		{
			var result = gameTime.ElapsedGameTime;

			if ((this._advancedTo is not null) &&
				(gameTime.TotalGameTime >= this._advancedTo.Value))
				result = gameTime.TotalGameTime - this._advancedTo.Value;

			this._advancedTo = gameTime.TotalGameTime;

			return result;
		}
	}
}
