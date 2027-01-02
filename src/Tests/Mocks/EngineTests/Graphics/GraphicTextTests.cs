using Engine.Core.Fonts.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Constants;
using Engine.Graphics.Models;
using Engine.Graphics.Services;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;
using static EngineTests.Graphics.TextTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class GraphicTextTests
	{
		private readonly Mock<IFontService> _fontService = new();
		private readonly Mock<ILoggingService> _loggingService = CreateLoggingService();
		private readonly SpriteFont _font = CreateFont();
		private readonly GraphicTextService _graphicTextService;

		public GraphicTextTests()
		{
			this._fontService.Setup(e => e.GetSpriteFont("mono")).Returns(this._font);
			this._graphicTextService = new GraphicTextService(this._fontService.Object, this._loggingService.Object);
		}

		private static T CreateModel<T>(string fontName = "mono") where T : GraphicalTextBaseModel, new()
		{
			var result = new T
			{
				TextColor = Color.Red,
				FontName = fontName,
				MaxLineCharacterCount = 20,
				MaxLinesCount = 3,
				TextLines =
				[
					new TextLineModel { Text = "first", IsManualBreak = true },
					new TextLineModel { Text = "second", IsManualBreak = false },
				],
			};

			return result;
		}

		private static void AssertMatches(GraphicalTextBaseModel expected, GraphicalTextBaseModel actual)
		{
			Assert.Equal(expected.TextColor, actual.TextColor);
			Assert.Equal(expected.FontName, actual.FontName);
			Assert.Equal(expected.MaxLineCharacterCount, actual.MaxLineCharacterCount);
			Assert.Equal(expected.MaxLinesCount, actual.MaxLinesCount);
			Assert.Equal(expected.TextLines.Select(e => (e.Text, e.IsManualBreak)), actual.TextLines.Select(e => (e.Text, e.IsManualBreak)));
		}

		[Fact]
		public void ToModel_KeepsTheTextAndLimits_ForSimpleText()
		{
			var model = CreateModel<SimpleTextModel>();
			var text = this._graphicTextService.GetSimpleTextFromModel(model);

			var result = text!.ToModel();

			Assert.IsType<SimpleTextModel>(result);
			AssertMatches(model, result);
		}

		[Fact]
		public void ToModel_ReturnsAWritableTextModel_ForWritableText()
		{
			var model = CreateModel<WritableTextModel>();
			var text = this._graphicTextService.GetWritableTextFromModel(model);

			var result = text!.ToModel();

			Assert.IsType<WritableTextModel>(result);
			AssertMatches(model, result);
		}

		[Fact]
		public void GetSimpleTextFromModel_BuildsTextWithNoLines_WhenTheModelHasNoTextLines()
		{
			var model = CreateModel<SimpleTextModel>();
			model.TextLines = null!;

			var result = this._graphicTextService.GetSimpleTextFromModel(model);

			Assert.Empty(result.TextLines);
		}

		[Fact]
		public void GetWritableTextFromModel_BuildsOneEmptyLine_WhenTheModelHasNoTextLines()
		{
			var model = CreateModel<WritableTextModel>();
			model.TextLines = null!;

			var result = this._graphicTextService.GetWritableTextFromModel(model);

			var line = Assert.Single(result.TextLines);
			Assert.Equal(string.Empty, line.Text);
		}

		[Fact]
		public void MeasureString_ThrowsAndLogs_WhenTheFontIsNotLoaded()
		{
			var exception = Assert.Throws<InvalidOperationException>(() => this._graphicTextService.MeasureString("missing", "text"));

			this._loggingService.Verify(e => e.LogAsError(nameof(GraphicTextService), exception), Times.Once);
		}

		[Fact]
		public void GetWritableTextFromModel_PutsTheCursorAtTheEndOfTheLastLine()
		{
			var model = CreateModel<WritableTextModel>();

			var result = this._graphicTextService.GetWritableTextFromModel(model);

			Assert.Equal((1, 6), (result!.TextCursor.Position.Line, result.TextCursor.Position.Index));
		}

		[Fact]
		public void GetWritableTextFromModel_MakesTheCursorAsHighAsALineOfTheFont()
		{
			var model = CreateModel<WritableTextModel>();

			var result = this._graphicTextService.GetWritableTextFromModel(model);

			Assert.Equal(LineHeight, result!.TextCursor.SubArea.Height);
			Assert.Equal(TextConstants.TEXT_CURSOR_WIDTH, result.TextCursor.SubArea.Width);
		}

		[Fact]
		public void GetWritableTextFromModel_UsesTheDefaultColors_WhenTheModelGivesNone()
		{
			var model = CreateModel<WritableTextModel>();

			var result = this._graphicTextService.GetWritableTextFromModel(model);

			Assert.Equal(TextConstants.DEFAULT_TEXT_HIGHLIGHT_COLOR, result!.TextHighlightingState.TextHighlightColor);
			Assert.Equal(TextConstants.DEFAULT_TEXT_CURSOR_COLOR, result.TextCursor.Color);
		}

		[Fact]
		public void GetWritableTextFromModel_UsesTheModelColors_AndToModelKeepsThem()
		{
			var model = CreateModel<WritableTextModel>();
			model.TextHighlightColor = Color.Yellow;
			model.TextCursorColor = Color.Green;
			var text = this._graphicTextService.GetWritableTextFromModel(model);

			var result = Assert.IsType<WritableTextModel>(text!.ToModel());

			Assert.Equal(Color.Yellow, text.TextHighlightingState.TextHighlightColor);
			Assert.Equal(Color.Green, text.TextCursor.Color);
			Assert.Equal(Color.Yellow, result.TextHighlightColor);
			Assert.Equal(Color.Green, result.TextCursorColor);
		}

		[Fact]
		public void GetWritableTextFromModel_GivesOneEmptyLine_WhenTheModelHasNoLines()
		{
			var model = CreateModel<WritableTextModel>();
			model.TextLines = [];

			var result = this._graphicTextService.GetWritableTextFromModel(model);

			var textLine = Assert.Single(result!.TextLines);
			Assert.Equal(string.Empty, textLine.Text);
			Assert.Equal((0, 0), (result.TextCursor.Position.Line, result.TextCursor.Position.Index));
		}

		[Fact]
		public void GetSimpleTextFromModel_Throws_WhenTheFontIsNotLoaded()
		{
			this._fontService.Setup(e => e.DebugSpriteFont).Returns(this._font);
			var model = CreateModel<SimpleTextModel>("missing");

			var exception = Assert.Throws<InvalidOperationException>(() => this._graphicTextService.GetSimpleTextFromModel(model));

			Assert.Contains("'missing'", exception.Message);
		}

		[Fact]
		public void GetSimpleTextFromModel_LogsTheFontName_WhenTheFontIsNotLoaded()
		{
			var model = CreateModel<SimpleTextModel>("missing");

			_ = Record.Exception(() => this._graphicTextService.GetSimpleTextFromModel(model));

			this._loggingService.Verify(e => e.LogAsError(nameof(GraphicTextService), It.Is<InvalidOperationException>(exception => exception.Message.Contains("'missing'"))), Times.Once);
		}

		[Fact]
		public void GetGraphicTextFromModel_Throws_WhenTheModelIsNull()
		{
			_ = Assert.Throws<ArgumentNullException>(() => this._graphicTextService.GetGraphicTextFromModel(null!));
		}

		[Fact]
		public void GetGraphicTextFromModel_ThrowsAndLogs_WhenTheTextIsNotTheTypeAskedFor()
		{
			var model = CreateModel<SimpleTextModel>();

			var exception = Assert.Throws<InvalidCastException>(() => this._graphicTextService.GetGraphicTextFromModel<WritableText>(model));

			this._loggingService.Verify(e => e.LogAsError(nameof(GraphicTextService), exception), Times.Once);
		}
	}
}
