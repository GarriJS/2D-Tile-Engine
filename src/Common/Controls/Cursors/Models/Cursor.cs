using Engine.Graphics.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Common.Controls.Cursors.Models
{
	/// <summary>
	/// Represents a picture that follows the mouse, drawn at the shared cursor position plus its offset. Its updater can move
	/// that offset each frame, such as to snap the cursor to the tile grid.
	/// </summary>
	public sealed class Cursor : IHaveAGraphic, IAmDrawable
	{
		/// <inheritdoc />
		public required int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the update order.
		/// </summary>
		public required int UpdateOrder { get; set; }

		/// <summary>
		/// Gets or sets the cursor name.
		/// </summary>
		public required string CursorName { get; set; }

		/// <summary>
		/// Gets or sets the offset.
		/// </summary>
		public required Vector2 Offset { get; set; }

		/// <summary>
		/// Gets or sets the position.
		/// </summary>
		public required Position Position { get; set; }

		/// <inheritdoc />
		public required IAmAGraphic Graphic { get; set; }

		/// <summary>
		/// Gets or sets the cursor updater.
		/// </summary>
		public required Action<Cursor, GameTime> CursorUpdater { get; set; }

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			this.Graphic.Draw(gameTime, drawContext, this.Position.Coordinates, Color.White, this.Offset);
		}

		/// <summary>
		/// Updates the cursor by running its <see cref="CursorUpdater"/>.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void Update(GameTime gameTime)
		{
			this.CursorUpdater?.Invoke(this, gameTime);
		}
	}
}
