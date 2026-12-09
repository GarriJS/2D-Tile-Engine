using Engine.Debugging.Models.Contracts;
using Engine.Physics.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Represents a FPS counter.
	/// </summary>
	sealed internal class FpsCounter : IAmDebugDrawable
	{
		/// <summary>
		/// Gets or sets the draw layer.
		/// </summary>
		required public int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the FPS text.
		/// </summary>
		public string FpsText { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets the last frame time.
		/// </summary>
		required public double? LastFrameTime { get; set; }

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
			if (false == this.LastFrameTime.HasValue)
				this.LastFrameTime = gameTime.TotalGameTime.TotalMilliseconds;
			else
			{
				var frameDelta = gameTime.TotalGameTime.TotalMilliseconds - this.LastFrameTime.Value;
				this.LastFrameTime = gameTime.TotalGameTime.TotalMilliseconds;
				this.FpsText = $"FPS: {Math.Round(1000.0 / frameDelta)}";
			}

			drawContext.WritingService.Draw(this.Font, this.FpsText, this.Position.Coordinates, Color.MonoGameOrange);
		}
	}
}
