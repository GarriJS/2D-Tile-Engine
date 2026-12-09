using Engine.Core.Fonts.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.RunTime.Services

{   /// <summary>
	/// Represents a writing service.
	/// </summary>
	/// <remarks>
	/// Initializes the writing service.
	/// </remarks>
	/// <param name="drawingService">The drawing service.</param>
	/// <param name="fontService">The font service.</param>
	public sealed class WritingService(IDrawingService drawingService, IFontService fontService) : IWritingService
	{
		private readonly IDrawingService _drawingService = drawingService;
		private readonly IFontService _fontService = fontService;

		/// <summary>
		/// Gets the spritebatch.
		/// </summary>
		private SpriteBatch SpriteBatch { get; set; }
	
		/// <summary>
		/// Configures the service.
		/// </summary>
		public void ConfigureService()
		{
			this.SpriteBatch = this._drawingService.SpriteBatch;
		}

		/// <summary>
		/// Draws the text.
		/// </summary>
		/// <param name="fontName">The font name.</param>
		/// <param name="text">The text.</param>
		/// <param name="position">The position.</param>
		/// <param name="color">The color.</param>
		public void Draw(string fontName, string text, Vector2 position, Color color)
		{
			var font = this._fontService.GetSpriteFont(fontName);
			Draw(font, text, position, color);
		}

		/// <summary>
		/// Draws the text.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="text">The text.</param>
		/// <param name="position">The position.</param>
		/// <param name="color">The color.</param>
		public void Draw(SpriteFont font, string text, Vector2 position, Color color)
		{
			this.SpriteBatch.DrawString(font, text, position, color);
		}
	}
}
