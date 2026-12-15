using Microsoft.Xna.Framework;

namespace Common.UserInterface.Services.Contracts
{
	/// <summary>
	/// Measures text. Layout depends only on this, so it can run without a window or loaded fonts.
	/// </summary>
	public interface IUiTextMeasurer
	{
		/// <summary>
		/// Measures a piece of text.
		/// </summary>
		/// <param name="fontName">The font name.</param>
		/// <param name="text">The text.</param>
		/// <returns>The size of the text in pixels.</returns>
		public Vector2 Measure(string fontName, string text);
	}
}
