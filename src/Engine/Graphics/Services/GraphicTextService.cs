using Engine.Controls.Typing.Models;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Constants;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Builds and measures text with the fonts the font service holds.
	/// </summary>
	/// <param name="fontService">The font service.</param>
	/// <param name="loggingService">The logging service.</param>
	public sealed class GraphicTextService(IFontService fontService, ILoggingService loggingService) : IGraphicTextService
	{
		private readonly IFontService _fontService = fontService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <inheritdoc />
		public Vector2 MeasureString(string fontName, string text)
		{
			var font = this._fontService.GetSpriteFont(fontName) ?? throw new InvalidOperationException($"No font named '{fontName}' is loaded.");
			var result = font.MeasureString(text);

			return result;
		}

		/// <inheritdoc />
		public Vector2 MeasureString(SpriteFont font, string text)
		{
			var result = font.MeasureString(text);

			return result;
		}

		/// <inheritdoc />
		public Vector2 MeasureTextLines(string fontName, IList<string> textLines)
		{
			var font = this._fontService.GetSpriteFont(fontName) ?? throw new InvalidOperationException($"No font named '{fontName}' is loaded.");
			var result = this.MeasureTextLines(font, textLines);

			return result;
		}

		/// <inheritdoc />
		public Vector2 MeasureTextLines(SpriteFont font, IList<string> textLines)
		{
			var result = new Vector2(0, 0);

			foreach (var textLine in textLines)
			{
				var textLineMeasurement = this.MeasureString(font, textLine);
				result.X = MathHelper.Max(result.X, textLineMeasurement.X);
				result.Y += textLineMeasurement.Y;
			}

			return result;
		}

		/// <inheritdoc />
		public TextLine? GetTextLineFromModel(TextLineModel? model)
		{
			if (model is null)
				return null;

			var result = new TextLine
			{
				IsManualBreak = model.IsManualBreak,
				Text = model.Text
			};

			return result;
		}

		/// <inheritdoc />
		public IAmGraphicText? GetGraphicTextFromModel(GraphicalTextModel? model)
		{
			var result = this.GetGraphicTextFromModel<IAmGraphicText>(model);

			return result;
		}

		/// <inheritdoc />
		public T? GetGraphicTextFromModel<T>(GraphicalTextModel? model) where T : IAmGraphicText
		{
			if (model is null)
				return default;

			IAmGraphicText? text = model switch
			{
				WritableTextModel writableTextModel => this.GetWritableTextFromModel(writableTextModel),
				SimpleTextModel simpleTextModel => this.GetSimpleTextFromModel(simpleTextModel),
				_ => null
			};

			if (text is null)
				throw this._loggingService.LogAsError(nameof(GraphicTextService), new ArgumentException($"No text can be made from a {model.GetType().Name}. The graphic text service makes text from a {nameof(SimpleTextModel)} or a {nameof(WritableTextModel)}.", nameof(model)));

			if (text is not T result)
				throw this._loggingService.LogAsError(nameof(GraphicTextService), new ArgumentException($"A {model.GetType().Name} makes a {text.GetType().Name}, which is not the {typeof(T).Name} asked for.", nameof(model)));

			return result;
		}

		/// <inheritdoc />
		public SimpleText? GetSimpleTextFromModel(SimpleTextModel? model)
		{
			if (model is null)
				return null;

			var font = this.GetFont(model.FontName);
			var textLines = this.GetTextLinesFromModels(model.TextLines);
			var result = new SimpleText
			{
				MaxLineCharacterCount = model.MaxLineCharacterCount,
				MaxLinesCount = model.MaxLinesCount,
				FontName = model.FontName,
				TextLines = textLines,
				TextColor = model.TextColor,
				Font = font
			};

			return result;
		}

		/// <inheritdoc />
		public WritableText? GetWritableTextFromModel(WritableTextModel? model)
		{
			if (model is null)
				return null;

			var font = this.GetFont(model.FontName);
			var textLines = this.GetTextLinesFromModels(model.TextLines);

			if (0 == textLines.Count)
			{
				var emptyLine = new TextLine
				{
					IsManualBreak = true,
					Text = string.Empty,
				};
				textLines.Add(emptyLine);
			}

			var lastLine = textLines[^1];
			var textHighlightingState = new TextHighlightingState
			{
				TextAnchor = null,
				TextHighlightColor = model.TextHighlightColor ?? TextConstants.DEFAULT_TEXT_HIGHLIGHT_COLOR,
			};
			var cursorPosition = new TextPosition
			{
				Index = lastLine.Text.Length,
				Line = textLines.Count - 1
			};
			var cursorSubArea = new SubArea
			{
				Width = TextConstants.TEXT_CURSOR_WIDTH,
				Height = font.LineSpacing,
			};
			var textCursor = new TextCursor
			{
				Blink = true,
				IsVisible = true,
				ElapsedFrameDuration = 0,
				Color = model.TextCursorColor ?? TextConstants.DEFAULT_TEXT_CURSOR_COLOR,
				Position = cursorPosition,
				SubArea = cursorSubArea,
			};
			var result = new WritableText
			{
				TextIsBeingEdited = false,
				MaxLinesCount = model.MaxLinesCount,
				MaxLineCharacterCount = model.MaxLineCharacterCount,
				FontName = model.FontName,
				TextLines = textLines,
				TextColor = model.TextColor,
				Font = font,
				TextHighlightingState = textHighlightingState,
				StartAnchor = default,
				EndAnchor = default,
				TextCursor = textCursor,
			};

			return result;
		}

		/// <summary>
		/// Gets the text lines from their models, skipping missing ones.
		/// </summary>
		/// <param name="models">The text line models.</param>
		/// <returns>The text lines.</returns>
		private List<TextLine> GetTextLinesFromModels(TextLineModel[] models)
		{
			var result = new List<TextLine>(models.Length);

			foreach (var model in models)
			{
				var textLine = this.GetTextLineFromModel(model);

				if (textLine is not null)
					result.Add(textLine);
			}

			return result;
		}

		/// <summary>
		/// Gets the font with the name.
		/// </summary>
		/// <param name="fontName">The font name.</param>
		/// <returns>The font.</returns>
		/// <exception cref="InvalidOperationException">Thrown, and logged, when the font is not loaded.</exception>
		private SpriteFont GetFont(string fontName)
		{
			// Without this, the text would be built with no font and fail far from here, the first time it is measured or drawn.
			var result = this._fontService.GetSpriteFont(fontName) ??
						 throw this._loggingService.LogAsError(nameof(GraphicTextService), new InvalidOperationException($"No font named '{fontName}' is loaded."));

			return result;
		}
	}
}
