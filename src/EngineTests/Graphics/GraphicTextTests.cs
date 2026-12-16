using Engine.Core.Fonts.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Services;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.Graphics
{
	public class GraphicTextTests
	{
		private readonly GraphicTextService _graphicTextService = new(new Mock<IFontService>().Object, new Mock<ILoggingService>().Object);

		private static T CreateModel<T>() where T : GraphicalTextModel, new()
		{
			var result = new T
			{
				TextColor = Color.Red,
				FontName = "mono",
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

		private static void AssertMatches(GraphicalTextModel expected, GraphicalTextModel actual)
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
	}
}
