using Engine.Controls.Typing.Models;
using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Models.Contracts;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents text drawn in one font and color, line by line. It can't be edited; <see cref="WritableText"/> adds that.
	/// </summary>
	public class SimpleText : IAmAGraphicText, ICanBeSerialized<GraphicalTextModel>
	{
		/// <inheritdoc />
		public required int? MaxLineCharacterCount { get; set; }

		/// <inheritdoc />
		public required int? MaxLinesCount { get; set; }

		/// <inheritdoc />
		public required string FontName { get; set; }

		/// <inheritdoc />
		public required List<TextLine> TextLines { get; set; }

		/// <inheritdoc />
		public required Color TextColor { get; set; }

		/// <inheritdoc />
		public required SpriteFont Font { get; set; }

		/// <inheritdoc />
		public virtual Vector2 GetTextDimensions(bool includeFontHeightWhenEmpty = false)
		{
			var result = Vector2.Zero;

			foreach (var textLine in this.TextLines)
			{
				var lineDimensions = this.GetTextDimensions(textLine.Text, includeFontHeightWhenEmpty: true);
				result.Y += lineDimensions.Y;

				if (result.X < lineDimensions.X)
					result.X = lineDimensions.X;
			}

			if ((true == includeFontHeightWhenEmpty) &&
				(0 >= result.Y))
			{
				var dummyMeasure = this.Font.MeasureString("A");
				result.Y = dummyMeasure.Y;
			}

			return result;
		}

		/// <summary>
		/// Gets the text dimensions.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="includeFontHeightWhenEmpty">A value indicating whether the font height should be returned when the text is empty.</param>
		/// <returns>The text dimensions.</returns>
		public Vector2 GetTextDimensions(string text, bool includeFontHeightWhenEmpty = false)
		{
			var result = this.Font.MeasureString(text);

			if ((true == includeFontHeightWhenEmpty) &&
				(0 >= result.Y))
			{
				var dummyMeasure = this.Font.MeasureString("A");
				result.Y = dummyMeasure.Y;
			}

			return result;
		}

		/// <summary>
		/// Gets the line offset height.
		/// </summary>
		/// <param name="lineNumber">The number.</param>
		/// <returns>The line offset height.</returns>
		public float GetLineOffsetHeight(int lineNumber)
		{
			float result = 0;

			for (var i = 0; i < lineNumber; i++)
			{
				var textLines = this.TextLines[i];
				var lineDimensions = this.GetTextDimensions(textLines.Text, includeFontHeightWhenEmpty: true);
				result += lineDimensions.Y;
			}

			return result;
		}

		/// <inheritdoc />
		public virtual void Write(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Vector2 offset = default)
		{
			if (0 == this.TextLines.Count)
				return;

			var textOffset = coordinates + offset;

			foreach (var textLine in this.TextLines)
			{
				drawContext.WritingService.Write(this.Font, textLine.Text, textOffset, this.TextColor);
				var lineDimensions = this.GetTextDimensions(textLine.Text, includeFontHeightWhenEmpty: true);
				textOffset.Y += lineDimensions.Y;
			}
		}

		/// <inheritdoc />
		public virtual GraphicalTextModel ToModel()
		{
			var textLineModels = this.GetTextLineModels();
			var result = new SimpleTextModel
			{
				TextColor = this.TextColor,
				FontName = this.FontName,
				MaxLineCharacterCount = this.MaxLineCharacterCount,
				MaxLinesCount = this.MaxLinesCount,
				TextLines = textLineModels
			};

			return result;
		}

		/// <summary>
		/// Gets the serialization models of the text lines.
		/// </summary>
		/// <returns>The text line models.</returns>
		protected TextLineModel[] GetTextLineModels()
		{
			var result = this.TextLines.Select(e => e.ToModel())
									   .ToArray();

			return result;
		}
	}
}
