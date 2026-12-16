using Engine.Controls.Typing.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Runtime.CompilerServices;

namespace EngineTests.Graphics
{
	/// <summary>
	/// Represents helpers shared by the tests that measure and write text.
	/// </summary>
	public static class TextTestHelpers
	{
		/// <summary>
		/// The width of every glyph of the test font.
		/// </summary>
		public static int GlyphWidth { get; } = 8;

		/// <summary>
		/// The height of a line of the test font.
		/// </summary>
		public static int LineHeight { get; } = 10;

		/// <summary>
		/// Creates a font in which every lower case letter is <see cref="GlyphWidth"/> wide and every line is
		/// <see cref="LineHeight"/> high, so measurements are easy to predict.
		/// </summary>
		/// <remarks>Measuring a font never touches its texture, so the font needs no graphics device.</remarks>
		/// <returns>The font.</returns>
		public static SpriteFont CreateFont()
		{
			var texture = (Texture2D)RuntimeHelpers.GetUninitializedObject(typeof(Texture2D));
			var characters = Enumerable.Range('a', 26)
									   .Select(e => (char)e)
									   .ToList();
			var glyphBounds = characters.Select(e => new Rectangle(0, 0, GlyphWidth, LineHeight))
										.ToList();
			var cropping = characters.Select(e => new Rectangle(0, 0, GlyphWidth, LineHeight))
									 .ToList();
			var kerning = characters.Select(e => new Vector3(0, GlyphWidth, 0))
									.ToList();
			var result = new SpriteFont(texture, glyphBounds, cropping, characters, LineHeight, 0, kerning, 'a');

			return result;
		}

		/// <summary>
		/// Creates text lines that each end in a manual break.
		/// </summary>
		/// <param name="lines">The text of each line.</param>
		/// <returns>The text lines.</returns>
		public static List<TextLine> CreateTextLines(params string[] lines)
		{
			var result = lines.Select(e => new TextLine { IsManualBreak = true, Text = e })
							  .ToList();

			return result;
		}
	}
}
