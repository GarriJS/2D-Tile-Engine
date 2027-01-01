using Engine.Debugging.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Shows how many frames are drawn each second, measured in real time, in the top left corner of the screen in debug mode.
	/// </summary>
	internal sealed class FpsCounter : IAmDebugDrawable
	{
		/// <inheritdoc />
		public required int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the FPS text.
		/// </summary>
		public string FpsText { get; set; } = string.Empty;

		/// <summary>
		/// Gets the meter that counts the draws in real time.
		/// </summary>
		public required RateMeter RateMeter { get; init; }

		/// <summary>
		/// Gets or sets the position.
		/// </summary>
		public required Position Position { get; set; }

		/// <summary>
		/// Gets or sets the font.
		/// </summary>
		public required SpriteFont Font { get; set; }

		/// <inheritdoc />
		/// <remarks>Counts the draw, and changes the text about once a second.</remarks>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			if ((true == this.RateMeter.Tick()) &&
				(this.RateMeter.Rate is double rate))
				this.FpsText = $"FPS: {Math.Round(rate)}";

			drawContext.WritingService.Write(this.Font, this.FpsText, this.Position.Coordinates, Color.MonoGameOrange);
		}
	}
}
