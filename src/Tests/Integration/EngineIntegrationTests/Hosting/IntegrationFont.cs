using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Builds the font the test engine writes with, in code, so the tests need no content. Every glyph is a solid block of
	/// the same size, so where text lands can be checked pixel by pixel.
	/// </summary>
	/// <remarks>
	/// A glyph is <see cref="GlyphWidth"/> by <see cref="GlyphHeight"/> pixels, glyphs are <see cref="Spacing"/> apart, and
	/// lines are <see cref="LineSpacing"/> apart. A space is blank, and a character the font lacks is drawn as <c>?</c>.
	/// </remarks>
	public static class IntegrationFont
	{
		/// <summary>
		/// The name the font is registered under, which is also the engine's debug font.
		/// </summary>
		public const string Name = "integration_font";

		/// <summary>
		/// The width of every glyph, in pixels.
		/// </summary>
		public const int GlyphWidth = 4;

		/// <summary>
		/// The height of every glyph, in pixels.
		/// </summary>
		public const int GlyphHeight = 6;

		/// <summary>
		/// The space between glyphs, in pixels.
		/// </summary>
		public const int Spacing = 1;

		/// <summary>
		/// The distance from one line to the next, in pixels.
		/// </summary>
		public const int LineSpacing = 8;

		/// <summary>
		/// The characters the font has, in order, as MonoGame needs them sorted. They cover the debug counters' text and the
		/// letters the tests write.
		/// </summary>
		private const string Characters = " .0123456789:?ABFPST";

		/// <summary>
		/// Creates the font on the graphics device. The caller owns its texture and must dispose it.
		/// </summary>
		/// <param name="graphicsDevice">The graphics device.</param>
		/// <returns>The font.</returns>
		public static SpriteFont Create(GraphicsDevice graphicsDevice)
		{
			var textureWidth = Characters.Length * GlyphWidth;
			var pixels = new Color[textureWidth * GlyphHeight];
			var glyphBounds = new List<Rectangle>();
			var croppings = new List<Rectangle>();
			var kernings = new List<Vector3>();

			for (var index = 0; index < Characters.Length; index++)
			{
				var glyphBox = new Rectangle(index * GlyphWidth, 0, GlyphWidth, GlyphHeight);
				var cropping = new Rectangle(0, 0, GlyphWidth, GlyphHeight);
				var kerning = new Vector3(0, GlyphWidth, 0);
				glyphBounds.Add(glyphBox);
				croppings.Add(cropping);
				kernings.Add(kerning);

				// The space stays transparent; every other glyph is solid white, so it draws in whatever color the text has.
				if (' ' == Characters[index])
					continue;

				for (var y = 0; y < GlyphHeight; y++)
					for (var x = 0; x < GlyphWidth; x++)
						pixels[(y * textureWidth) + glyphBox.X + x] = Color.White;
			}

			var texture = new Texture2D(graphicsDevice, textureWidth, GlyphHeight);
			texture.SetData(pixels);
			var characters = Characters.ToList();
			var result = new SpriteFont(texture, glyphBounds, croppings, characters, LineSpacing, Spacing, kernings, '?');

			return result;
		}
	}
}
