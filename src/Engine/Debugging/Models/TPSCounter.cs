using Engine.Debugging.Models.Contracts;
using Engine.Physics.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Represents a TPS counter.
	/// </summary>
	sealed internal class TpsCounter : IAmDebugDrawable, IAmDebugUpdateable
	{
		/// <summary>
		/// The draw offset.
		/// </summary>
		readonly private Vector2 Offset = new()
		{
			X = 0,
			Y = 20
		};

		/// <summary>
		/// Gets or sets the draw layer.
		/// </summary>
		required public int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the update order.
		/// </summary>
		required public int UpdateOrder { get; set; }

		/// <summary>
		/// Gets or sets the TPS text.
		/// </summary>
		public string TpsText { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets the last tick time.
		/// </summary>
		required public double? LastTickTime { get; set; }

		/// <summary>
		/// Gets or sets the position.
		/// </summary>
		required public Position Position { get; set; }

		/// <summary>
		/// Gets or sets the font.
		/// </summary>
		required public SpriteFont Font { get; set; }

		/// <summary>
		/// Draws the debug drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			drawContext.WritingService.Draw(this.Font, this.TpsText, this.Position.Coordinates + Offset, Color.MonoGameOrange);
		}

		/// <summary>
		/// Updates the debug updateable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void UpdateDebug(GameTime gameTime)
		{
			if (false == this.LastTickTime.HasValue)
				this.LastTickTime = gameTime.TotalGameTime.TotalMilliseconds;
			else
			{
				var updateDelta = gameTime.TotalGameTime.TotalMilliseconds - this.LastTickTime.Value;
				this.LastTickTime = gameTime.TotalGameTime.TotalMilliseconds;
				this.TpsText = $"TPS: {Math.Round(1000.0 / updateDelta)}";
			}
		}
	}
}
