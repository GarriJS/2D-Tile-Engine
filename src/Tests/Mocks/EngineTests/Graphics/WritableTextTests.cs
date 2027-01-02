using Engine.Controls.Typing.Models;
using Engine.Graphics.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Controls.Typing.TypingTestHelpers;
using static EngineTests.Graphics.TextTestHelpers;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class WritableTextTests
	{
		private readonly Mock<IDrawingService> _drawingService = new();
		private readonly Mock<IWritingService> _writingService = new();

		private static WritableText CreateText(TextPosition cursorPosition, TextPosition? highlightAnchor, params string[] lines)
		{
			var highlightingState = new TextHighlightingState
			{
				TextAnchor = highlightAnchor,
				TextHighlightColor = Color.Yellow,
			};
			var textCursor = new TextCursor
			{
				Blink = false,
				IsVisible = true,
				ElapsedFrameDuration = 0,
				Color = Color.White,
				Position = cursorPosition,
				SubArea = new SubArea { Width = 2, Height = 6 },
			};
			var result = new WritableText
			{
				MaxLineCharacterCount = null,
				MaxLinesCount = null,
				FontName = "test",
				TextLines = CreateTextLines(lines),
				TextColor = Color.Red,
				Font = CreateFont(),
				TextIsBeingEdited = false,
				TextHighlightingState = highlightingState,
				StartAnchor = default,
				EndAnchor = default,
				TextCursor = textCursor,
			};

			return result;
		}

		private void Write(WritableText text, Vector2 coordinates)
		{
			var drawContext = CreateDrawContext(this._drawingService, this._writingService);
			text.Write(CreateGameTime(16), drawContext, coordinates);
		}

		private void VerifyHighlighted(Rectangle rectangle)
		{
			this._drawingService.Verify(e => e.DrawRectangle(rectangle, Color.Yellow), Times.Once);
		}

		[Fact]
		public void Write_WritesEachLine_BelowTheOneBefore_CountingEmptyLinesAsOneLineHigh()
		{
			var text = CreateText(At(0, 0), null, "ab", string.Empty, "cd");

			this.Write(text, new Vector2(5, 7));

			this._writingService.Verify(e => e.Write(text.Font, "ab", new Vector2(5, 7), Color.Red), Times.Once);
			this._writingService.Verify(e => e.Write(text.Font, string.Empty, new Vector2(5, 7 + LineHeight), Color.Red), Times.Once);
			this._writingService.Verify(e => e.Write(text.Font, "cd", new Vector2(5, 7 + (2 * LineHeight)), Color.Red), Times.Once);
			this._drawingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void UpdateText_EditsTheNewLines_WhenTheTextLinesAreReplaced()
		{
			var text = CreateText(At(0, 0), null, "ab");
			text.UpdateText([], [], "x");
			text.TextLines = CreateTextLines("cd");
			text.TextCursor.Position = At(0, 2);

			text.UpdateText([], [], "y");

			Assert.Equal("cdy", Assert.Single(text.TextLines).Text);
		}

		[Fact]
		public void Write_HighlightsTheSelectedPartOfALine()
		{
			var text = CreateText(At(0, 3), At(0, 1), "abcd");
			text.UpdateText([], []);

			this.Write(text, new Vector2(5, 7));

			this.VerifyHighlighted(new Rectangle(5 + GlyphWidth, 7, 2 * GlyphWidth, LineHeight));
		}

		[Fact]
		public void Write_HighlightsEveryLineOfASelectionAcrossLines()
		{
			var text = CreateText(At(2, 1), At(0, 2), "abcd", "efg", "hijk");
			text.UpdateText([], []);

			this.Write(text, Vector2.Zero);

			this.VerifyHighlighted(new Rectangle(2 * GlyphWidth, 0, 2 * GlyphWidth, LineHeight));
			this.VerifyHighlighted(new Rectangle(0, LineHeight, 3 * GlyphWidth, LineHeight));
			this.VerifyHighlighted(new Rectangle(0, 2 * LineHeight, GlyphWidth, LineHeight));
		}

		[Fact]
		public void Write_DrawsTheHighlight_UnderTheText()
		{
			var text = CreateText(At(0, 3), At(0, 1), "abcd");
			text.UpdateText([], []);
			var drawOrder = new List<string>();
			this._drawingService.Setup(e => e.DrawRectangle(It.IsAny<Rectangle>(), Color.Yellow))
								.Callback(() => drawOrder.Add("highlight"));
			this._writingService.Setup(e => e.Write(text.Font, "abcd", It.IsAny<Vector2>(), Color.Red))
								.Callback(() => drawOrder.Add("text"));

			this.Write(text, Vector2.Zero);

			Assert.Equal(["highlight", "text"], drawOrder);
		}

		[Fact]
		public void Write_DrawsTheCursor_AfterTheTextBeforeIt_WhenEditing()
		{
			var text = CreateText(At(1, 2), null, "abcd", "efg");
			text.TextIsBeingEdited = true;

			this.Write(text, new Vector2(5, 7));

			// The cursor is centred on the height of its line.
			var cursor = new Rectangle(5 + (2 * GlyphWidth), 7 + LineHeight + 2, 2, 6);
			this._drawingService.Verify(e => e.DrawRectangle(cursor, Color.White), Times.Once);
		}

		[Fact]
		public void Write_DoesNotDrawTheCursor_WhenNotEditing()
		{
			var text = CreateText(At(0, 1), null, "abcd");

			this.Write(text, Vector2.Zero);

			this._drawingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void UpdateText_DropsTheCharactersTheFontCannotDraw()
		{
			var text = CreateText(At(0, 1), null, "ac");

			text.UpdateText([], [], "b\u00e9\u20ac");

			Assert.Equal("abc", text.TextLines[0].Text);
		}

		[Fact]
		public void UpdateText_TypesIntoEmptyText_AndKeepsTheHighlightColor()
		{
			var text = CreateText(At(0, 0), null);

			text.UpdateText([], [], "ab");

			Assert.Equal("ab", text.TextLines[0].Text);
			Assert.Equal((0, 2), (text.TextCursor.Position.Line, text.TextCursor.Position.Index));
			Assert.Equal(Color.Yellow, text.TextHighlightingState.TextHighlightColor);
		}

		[Fact]
		public void UpdateText_TypesAtTheCursor_AndMovesIt()
		{
			var text = CreateText(At(0, 1), null, "ac");

			text.UpdateText([], [], "b");

			Assert.Equal("abc", text.TextLines[0].Text);
			Assert.Equal((0, 2), (text.TextCursor.Position.Line, text.TextCursor.Position.Index));
		}
	}
}
