using Engine.Core.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.RunTime.Services.Contracts
{
	/// <summary>
	/// Draws a string at a screen or world position, in the sprite batch of the draw that is running. Use it for plain strings;
	/// text that wraps, is edited or is saved is a <see cref="Graphics.Models.SimpleText"/>.
	/// </summary>
	public interface IWritingService : IDoConfiguration
	{
		/// <summary>
		/// Draws the text in the named font, into the draw that is running.
		/// </summary>
		/// <param name="fontName">The font name.</param>
		/// <param name="text">The text, which may hold new lines.</param>
		/// <param name="position">The top left corner of the text.</param>
		/// <param name="color">The color.</param>
		/// <exception cref="System.InvalidOperationException">Thrown when no font with the name is loaded.</exception>
		public void Draw(string fontName, string text, Vector2 position, Color color);

		/// <summary>
		/// Draws the text in the font, into the draw that is running.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="text">The text, which may hold new lines.</param>
		/// <param name="position">The top left corner of the text.</param>
		/// <param name="color">The color.</param>
		public void Draw(SpriteFont font, string text, Vector2 position, Color color);
	}
}
