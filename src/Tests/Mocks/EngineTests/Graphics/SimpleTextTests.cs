using Engine.Graphics.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Graphics.TextTestHelpers;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class SimpleTextTests
	{
		private static SimpleText CreateText(params string[] lines)
		{
			var result = new SimpleText
			{
				MaxLineCharacterCount = null,
				MaxLinesCount = null,
				FontName = "test",
				TextLines = CreateTextLines(lines),
				TextColor = Color.Red,
				Font = CreateFont(),
			};

			return result;
		}

		[Fact]
		public void GetTextDimensions_UsesTheWidestLine_AndAddsUpTheLineHeights()
		{
			var text = CreateText("ab", "abcd", "a");

			var result = text.GetTextDimensions();

			Assert.Equal(new Vector2(4 * GlyphWidth, 3 * LineHeight), result);
		}

		[Fact]
		public void GetTextDimensions_CountsAnEmptyLine_AsOneLineHigh()
		{
			var text = CreateText("a", string.Empty, "b");

			var result = text.GetTextDimensions();

			Assert.Equal(new Vector2(GlyphWidth, 3 * LineHeight), result);
		}

		[Theory]
		[InlineData(false, 0)]
		[InlineData(true, 10)]
		public void GetTextDimensions_GivesTheFontHeight_ForNoText_OnlyWhenAsked(bool includeFontHeightWhenEmpty, float expectedHeight)
		{
			var text = CreateText();

			var result = text.GetTextDimensions(includeFontHeightWhenEmpty);

			Assert.Equal(new Vector2(0, expectedHeight), result);
		}

		[Theory]
		[InlineData(false, 0)]
		[InlineData(true, 10)]
		public void GetTextDimensions_GivesTheFontHeight_ForAnEmptyString_OnlyWhenAsked(bool includeFontHeightWhenEmpty, float expectedHeight)
		{
			var text = CreateText();

			var result = text.GetTextDimensions(string.Empty, includeFontHeightWhenEmpty);

			Assert.Equal(new Vector2(0, expectedHeight), result);
		}

		[Fact]
		public void GetLineOffsetHeight_CountsAnEmptyLine_AsOneLineHigh()
		{
			var text = CreateText("a", string.Empty, "b");

			var result = text.GetLineOffsetHeight(2);

			Assert.Equal(2 * LineHeight, result);
		}

		[Fact]
		public void GetLineOffsetHeight_IsZero_ForTheFirstLine()
		{
			var text = CreateText("a", "b");

			var result = text.GetLineOffsetHeight(0);

			Assert.Equal(0, result);
		}

		[Fact]
		public void Write_WritesEachLine_BelowTheOneBefore()
		{
			var writingService = new Mock<IWritingService>();
			var text = CreateText("ab", "cd");

			text.Write(CreateGameTime(16), CreateDrawContext(new Mock<IDrawingService>(), writingService), new Vector2(5, 7), new Vector2(1, 1));

			writingService.Verify(e => e.Write(text.Font, "ab", new Vector2(6, 8), Color.Red), Times.Once);
			writingService.Verify(e => e.Write(text.Font, "cd", new Vector2(6, 8 + LineHeight), Color.Red), Times.Once);
			writingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void Write_KeepsTheSpaceOfAnEmptyLine()
		{
			var writingService = new Mock<IWritingService>();
			var text = CreateText("ab", string.Empty, "cd");

			text.Write(CreateGameTime(16), CreateDrawContext(new Mock<IDrawingService>(), writingService), Vector2.Zero);

			writingService.Verify(e => e.Write(text.Font, "cd", new Vector2(0, 2 * LineHeight), Color.Red), Times.Once);
		}

		[Fact]
		public void Write_WritesNothing_WhenThereAreNoLines()
		{
			var writingService = new Mock<IWritingService>();
			var text = CreateText();

			text.Write(CreateGameTime(16), CreateDrawContext(new Mock<IDrawingService>(), writingService), Vector2.Zero);

			writingService.VerifyNoOtherCalls();
		}
	}
}
