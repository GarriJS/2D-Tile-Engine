using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Common.Controls.Cursors.Models
{
	/// <summary>
	/// Represents a cursor.
	/// </summary>
	public sealed class Cursor : IHaveAGraphic, IAmDrawable, IAmSubUpdateable
	{
		/// <summary>
		/// Gets or sets the draw layer.
		/// </summary>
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

		/// <summary>
		/// Gets the SimpleText.
		/// </summary>
		public required IAmAGraphic Graphic { get; set; }

		/// <summary>
		/// Gets or sets the cursor updater.
		/// </summary>
		public required Action<Cursor, GameTime> CursorUpdater { get; set; }

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>\
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			this.Graphic.Draw(gameTime, drawContext, this.Position.Coordinates, Color.White, this.Offset);
		}

		/// <summary>
		/// Updates the updateable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void Update(GameTime gameTime)
		{
			this.CursorUpdater?.Invoke(this, gameTime);
		}

		/// <summary>
		/// Disposes of the draw data texture.
		/// </summary>
		public void Dispose()
		{
			this.Graphic.Dispose();
		}
	}
}
