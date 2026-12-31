using Engine.Controls.Typing.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Engine.Graphics.Models.Contracts
{
	/// <summary>
	/// Represents text that can be drawn, with its font, color, lines and limits. Like a graphic, it has no position of its
	/// own.
	/// </summary>
	public interface IAmGraphicText : IAmSubWritable
	{
		/// <summary>
		/// Gets or sets the max line character count.
		/// </summary>
		public int? MaxLineCharacterCount { get; set; }

		/// <summary>
		/// Gets or sets the max line count.
		/// </summary>
		public int? MaxLinesCount { get; set; }

		/// <summary>
		/// Gets the font name.
		/// </summary>
		public string FontName { get; }

		/// <summary>
		/// Gets the text lines.
		/// </summary>
		public List<TextLine> TextLines { get; }

		/// <summary>
		/// Gets the text color
		/// </summary>
		public Color TextColor { get; }

		/// <summary>
		/// Gets the font.
		/// </summary>
		public SpriteFont Font { get; }

		/// <summary>
		/// Gets the text dimensions. Every line is at least one font height high, so empty lines keep their space.
		/// </summary>
		/// <param name="includeFontHeightWhenEmpty">A value indicating whether the font height should be returned when the text contains no lines.</param>
		/// <returns>The text dimensions.</returns>
		public Vector2 GetTextDimensions(bool includeFontHeightWhenEmpty = false);
	}
}
