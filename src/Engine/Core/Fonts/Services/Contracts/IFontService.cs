using Engine.Core.Contracts;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Fonts.Services.Contracts
{
	/// <summary>
	/// Gives sprite fonts by name. Every registered font is loaded with the content and kept for the whole game, so looking one
	/// up never loads anything.
	/// </summary>
	public interface IFontService : ILoadContent
	{
		/// <summary>
		/// Gets the font used when a font is missing, or null when no font matches the debug font name.
		/// </summary>
		public SpriteFont? DebugSpriteFont { get; }

		/// <summary>
		/// Gets the sprite font. A name with no font is logged as a warning, but no name is not.
		/// </summary>
		/// <param name="spriteFontName">The sprite font name, or null for none.</param>
		/// <returns>The sprite font, or null when there is no font with the name.</returns>
		public SpriteFont? GetSpriteFont(string? spriteFontName);

		/// <summary>
		/// Sets the debug sprite font to the font with the name. A name with no font, or no name, leaves no debug font.
		/// </summary>
		/// <param name="spriteFontName">The sprite font name, or null for none.</param>
		public void SetDebugSpriteFont(string? spriteFontName);
	}
}
