using Engine.Core.Fonts.Services.Contracts;
using Engine.Debugging.Services.Contracts;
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
	/// <param name="loggingService">The logging service.</param>
	public sealed class WritingService(IDrawingService drawingService, IFontService fontService, ILoggingService loggingService) : IWritingService
	{
		private readonly IDrawingService _drawingService = drawingService;
		private readonly IFontService _fontService = fontService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <summary>
		/// The drawing service's sprite batch, set in <see cref="Configure"/>.
		/// </summary>
		private SpriteBatch _spriteBatch = null!;

		/// <inheritdoc />
		public void Configure()
		{
			this._spriteBatch = this._drawingService.SpriteBatch;
		}

		/// <inheritdoc />
		public void Write(string fontName, string text, Vector2 position, Color color)
		{
			var font = this._fontService.GetSpriteFont(fontName) ??
					   throw this._loggingService.LogAsError(nameof(WritingService), new InvalidOperationException($"No font named '{fontName}' is loaded."));

			this.Write(font, text, position, color);
		}

		/// <inheritdoc />
		public void Write(SpriteFont font, string text, Vector2 position, Color color)
		{
			this._spriteBatch.DrawString(font, text, position, color);
		}
	}
}
