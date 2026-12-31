using Engine.Core.Fonts.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.RunTime.Services
{
	/// <summary>
	/// Draws strings with the drawing service's sprite batch, looking fonts up by name in the font service.
	/// </summary>
	/// <param name="drawingService">The drawing service.</param>
	/// <param name="fontService">The font service.</param>
	public sealed class WritingService(IDrawingService drawingService, IFontService fontService) : IWritingService
	{
		private readonly IDrawingService _drawingService = drawingService;
		private readonly IFontService _fontService = fontService;

		/// <summary>
		/// Gets the spritebatch.
		/// </summary>
		private SpriteBatch SpriteBatch { get; set; } = null!;

		/// <inheritdoc />
		public void ConfigureService()
		{
			this.SpriteBatch = this._drawingService.SpriteBatch;
		}

		/// <inheritdoc />
		public void Draw(string fontName, string text, Vector2 position, Color color)
		{
			var font = this._fontService.GetSpriteFont(fontName) ?? throw new InvalidOperationException($"No font named '{fontName}' is loaded.");
			this.Draw(font, text, position, color);
		}

		/// <inheritdoc />
		public void Draw(SpriteFont font, string text, Vector2 position, Color color)
		{
			this.SpriteBatch.DrawString(font, text, position, color);
		}
	}
}
