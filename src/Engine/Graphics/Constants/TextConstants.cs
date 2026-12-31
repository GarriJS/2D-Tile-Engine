using Microsoft.Xna.Framework;

namespace Engine.Graphics.Constants
{
	/// <summary>
	/// Contains constants for drawing and editing text.
	/// </summary>
	public static class TextConstants
	{
		/// <summary>
		/// Gets the highlight color writable text uses when its model gives none. It is see-through, so the text shows.
		/// </summary>
		public static Color DEFAULT_TEXT_HIGHLIGHT_COLOR { get; } = new Color(Color.DarkSlateBlue.R, Color.DarkSlateBlue.G, Color.DarkSlateBlue.B, (byte)51);

		/// <summary>
		/// Gets the text cursor color writable text uses when its model gives none.
		/// </summary>
		public static Color DEFAULT_TEXT_CURSOR_COLOR { get; } = Color.DarkSlateGray;

		/// <summary>
		/// Gets the width of the text cursor in pixels. Its height is the line height of the font.
		/// </summary>
		public static int TEXT_CURSOR_WIDTH { get; } = 2;

		/// <summary>
		/// Gets how long a blinking text cursor stays shown, and then hidden, in milliseconds.
		/// </summary>
		public static double TEXT_CURSOR_BLINK_MILLISECONDS { get; } = 500;
	}
}
