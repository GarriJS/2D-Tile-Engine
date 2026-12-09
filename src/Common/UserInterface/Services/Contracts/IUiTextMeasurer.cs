using Microsoft.Xna.Framework;

namespace Common.UserInterface.Services.Contracts
{
	/// <summary>
	/// Measures text. Layout depends only on this, so it can run without a window or loaded fonts.
	/// </summary>
	public interface IUiTextMeasurer
	{
		Vector2 Measure(string fontName, string text);
	}
}
