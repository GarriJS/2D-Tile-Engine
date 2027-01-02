using Engine.Controls.Typing.Models;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Engine.Graphics.Services.Contracts
{
	/// <summary>
	/// Builds drawable text from its models and measures text in a font, by font or by font name.
	/// </summary>
	public interface IGraphicTextService
	{
		/// <summary>
		/// Measures how much room the string takes when drawn in the named font.
		/// </summary>
		/// <param name="fontName">The font name.</param>
		/// <param name="text">The text.</param>
		/// <returns>The width and height, in pixels.</returns>
		/// <exception cref="InvalidOperationException">Thrown, and logged, when no font with the name is loaded.</exception>
		public Vector2 MeasureString(string fontName, string text);

		/// <summary>
		/// Measures how much room the string takes when drawn in the font.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="text">The text.</param>
		/// <returns>The width and height, in pixels.</returns>
		public Vector2 MeasureString(SpriteFont font, string text);

		/// <summary>
		/// Measures how much room the lines take when drawn one under another in the named font.
		/// </summary>
		/// <param name="fontName">The font name.</param>
		/// <param name="textLines">The text lines.</param>
		/// <returns>The width of the widest line and the heights of all the lines added up, in pixels.</returns>
		/// <exception cref="InvalidOperationException">Thrown, and logged, when no font with the name is loaded.</exception>
		public Vector2 MeasureTextLines(string fontName, IList<string> textLines);

		/// <summary>
		/// Measures how much room the lines take when drawn one under another in the font.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="textLines">The text lines.</param>
		/// <returns>The width of the widest line and the heights of all the lines added up, in pixels.</returns>
		public Vector2 MeasureTextLines(SpriteFont font, IList<string> textLines);

		/// <summary>
		/// Gets the text line from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The text line.</returns>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		public TextLine GetTextLineFromModel(TextLineModel model);

		/// <summary>
		/// Gets the graphic text from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The graphic text.</returns>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="ArgumentException">Thrown, and logged, when no text can be made from the model's type.</exception>
		/// <exception cref="InvalidOperationException">Thrown, and logged, when the model's font is not loaded.</exception>
		public IAmAGraphicText GetGraphicTextFromModel(GraphicalTextBaseModel model);

		/// <summary>
		/// Gets the graphic text from the model.
		/// </summary>
		/// <typeparam name="T">The type of graphic text.</typeparam>
		/// <param name="model">The model.</param>
		/// <returns>The graphic text.</returns>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="ArgumentException">Thrown, and logged, when no text can be made from the model's type.</exception>
		/// <exception cref="InvalidCastException">Thrown, and logged, when the text the model makes is not a <typeparamref name="T"/>.</exception>
		/// <exception cref="InvalidOperationException">Thrown, and logged, when the model's font is not loaded.</exception>
		public T GetGraphicTextFromModel<T>(GraphicalTextBaseModel model) where T : IAmAGraphicText;

		/// <summary>
		/// Gets the simple text from the model.
		/// </summary>
		/// <param name="model">The graphic text model.</param>
		/// <returns>The simple text.</returns>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="InvalidOperationException">Thrown, and logged, when the model's font is not loaded.</exception>
		public SimpleText GetSimpleTextFromModel(SimpleTextModel model);

		/// <summary>
		/// Gets the writable text from the model, with the cursor at the end of its last line. A model with no lines gives
		/// one empty line, so the cursor has a line to sit on. The cursor is as high as a line of the font, and the highlight
		/// and cursor colors fall back to the defaults in <see cref="Constants.TextConstants"/> when the model gives none.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The writable text.</returns>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="InvalidOperationException">Thrown, and logged, when the model's font is not loaded.</exception>
		public WritableText GetWritableTextFromModel(WritableTextModel model);
	}
}
