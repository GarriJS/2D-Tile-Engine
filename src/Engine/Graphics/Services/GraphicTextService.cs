using Engine.Controls.Typing.Models;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Models.SubAreas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Represents a graphic text service.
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
			IAmGraphicText? text = model switch
			{
				WritableTextModel writableTextModel => this.GetWritableTextFromModel(writableTextModel),
				SimpleTextModel simpleTextModel => this.GetSimpleTextFromModel(simpleTextModel),
				_ => null
			};

			if (text is null)
			{
				this._loggingService.Log(LogLevel.Error, nameof(GraphicTextService), $"No text could be made from a {model?.GetType().Name ?? "null model"}.");

				return default;
			}

			return (T)text;
		}

		/// <inheritdoc />
		public SimpleText? GetSimpleTextFromModel(SimpleTextModel? model)
		{
			if (model is null)
				return null;

			var font = this.GetFontOrDebugFont(model.FontName);
			var textLines = new List<TextLine>(model.TextLines.Length);

			for (var i = 0; i < model.TextLines.Length; i++)
			{
				var textLine = this.GetTextLineFromModel(model.TextLines[i]);

				if (textLine is not null)
					textLines.Add(textLine);
			}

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
		public WritableText? GetWritableTextFromModel(WritableTextModel? model, int? maxLineWidth = null)
		{
			if (model is null)
				return null;

			var font = this.GetFontOrDebugFont(model.FontName);
			var textLines = new List<TextLine>(model.TextLines.Length);

			for (var i = 0; i < model.TextLines.Length; i++)
			{
				var textLine = this.GetTextLineFromModel(model.TextLines[i]);

				if (textLine is not null)
					textLines.Add(textLine);
			}

			var lastLineLength = textLines.LastOrDefault()?.Text.Length ?? 0;
			var result = new WritableText
			{
				TextIsBeingEdited = false,
				MaxLinesCount = model.MaxLinesCount,
				MaxLineCharacterCount = model.MaxLineCharacterCount,
				FontName = model.FontName,
				TextLines = textLines,
				TextColor = model.TextColor,
				Font = font,
				TextHighlightingState = new TextHighlightingState
				{
					TextAnchor = null,
					TextHighlightColor = new Color(
						Color.DarkSlateBlue.R,
						Color.DarkSlateBlue.G,
						Color.DarkSlateBlue.B,
						(byte)51)
				},
				StartAnchor = default,
				EndAnchor = default,
				TextCursor = new TextCursor
				{
					Blink = true,
					IsVisible = true,
					ElapsedFrameDuration = 0,
					Color = Color.DarkSlateGray,
					Position = new TextPosition
					{
						Index = lastLineLength,
						Line = textLines?.Count - 1 ?? 0
					},
					SubArea = new SubArea
					{
						Width = 2,
						Height = 15
					}
				}
			};

			return result;
		}

		/// <summary>
		/// Gets the font with the name, or the debug font when there is none by that name.
		/// </summary>
		/// <param name="fontName">The font name.</param>
		/// <returns>The font. It is only null when no debug font is loaded either, which text can be built without but not drawn.</returns>
				private SpriteFont GetFontOrDebugFont(string fontName)
		{
			var result = this._fontService.GetSpriteFont(fontName) ?? this._fontService.DebugSpriteFont!;

			return result;
		}
	}
}
