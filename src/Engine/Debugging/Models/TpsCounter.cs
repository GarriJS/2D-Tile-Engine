using Engine.Debugging.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Shows how many updates (ticks) run each second, measured in real time, under the FPS counter in debug mode.
	/// </summary>
	internal sealed class TpsCounter : IAmDebugDrawable, IAmDebugUpdateable
	{
		/// <inheritdoc />
		public required int DrawLayer { get; set; }

		/// <inheritdoc />
		public required int UpdateOrder { get; set; }

		/// <summary>
		/// Gets or sets the TPS text.
		/// </summary>
		public string TpsText { get; set; } = string.Empty;

		/// <summary>
		/// Gets the meter that counts the updates in real time.
		/// </summary>
		public required RateMeter RateMeter { get; init; }

		/// <summary>
		/// Gets or sets the position, which the debug service puts one line of the font below the FPS counter.
		/// </summary>
		public required Position Position { get; set; }

		/// <summary>
		/// Gets or sets the font.
		/// </summary>
		public required SpriteFont Font { get; set; }

		/// <inheritdoc />
		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			drawContext.WritingService.Write(this.Font, this.TpsText, this.Position.Coordinates, Color.MonoGameOrange);
		}

		/// <inheritdoc />
		/// <remarks>Counts the update, and changes the text about once a second.</remarks>
		public void UpdateDebug(GameTime gameTime)
		{
			if ((true == this.RateMeter.Tick()) &&
				(this.RateMeter.Rate is double rate))
				this.TpsText = $"TPS: {Math.Round(rate)}";
		}
	}
}
