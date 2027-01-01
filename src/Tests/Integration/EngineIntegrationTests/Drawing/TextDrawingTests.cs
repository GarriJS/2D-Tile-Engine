using Engine.DiskModels.Drawing;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Drawing
{
	[Collection(EngineCollection.Name)]
	public sealed class TextDrawingTests(EngineHost engineHost)
	{
		/// <summary>
		/// Where the text is drawn.
		/// </summary>
		private static readonly Vector2 TextPosition = new(10, 10);

		[SkippableFact]
		public void WritingService_DrawsEachCharacterAsAGlyph_FromTheGivenPosition()
		{
			engineHost.SkipIfUnavailable();

			var image = engineHost.Invoke(e => Render(e, nameof(WritingService_DrawsEachCharacterAsAGlyph_FromTheGivenPosition), () =>
			{
				var drawingService = e.Services.GetRequiredService<IDrawingService>();
				var writingService = e.Services.GetRequiredService<IWritingService>();
				drawingService.BeginDraw();
				writingService.Write(IntegrationFont.Name, "AB", TextPosition, Color.Red);
				drawingService.EndDraw();
			}));

			var left = (int)TextPosition.X;
			var top = (int)TextPosition.Y;
			var secondGlyphLeft = left + IntegrationFont.GlyphWidth + IntegrationFont.Spacing;
			Assert.Equal(Color.Red, image.GetPixel(left, top));
			Assert.Equal(Color.Red, image.GetPixel(left + IntegrationFont.GlyphWidth - 1, top + IntegrationFont.GlyphHeight - 1));
			Assert.Equal(Background, image.GetPixel(left + IntegrationFont.GlyphWidth, top));
			Assert.Equal(Color.Red, image.GetPixel(secondGlyphLeft, top));
			Assert.Equal(Background, image.GetPixel(secondGlyphLeft + IntegrationFont.GlyphWidth, top));
			Assert.Equal(Background, image.GetPixel(left, top + IntegrationFont.GlyphHeight));
		}

		[SkippableFact]
		public void WritingService_Throws_WhenNoFontHasTheName()
		{
			engineHost.SkipIfUnavailable();

			var exception = engineHost.Invoke(e =>
			{
				var drawingService = e.Services.GetRequiredService<IDrawingService>();
				var writingService = e.Services.GetRequiredService<IWritingService>();
				drawingService.BeginDraw();

				try
				{
					var thrown = Record.Exception(() => writingService.Write("no_such_font", "AB", TextPosition, Color.Red));

					return thrown;
				}
				finally
				{
					drawingService.EndDraw();
				}
			});

			Assert.IsType<InvalidOperationException>(exception);
		}

		[SkippableFact]
		public void GraphicTextService_MeasureString_AddsUpTheGlyphsAndTheSpacingBetweenThem()
		{
			engineHost.SkipIfUnavailable();

			var size = engineHost.Invoke(e => e.Services.GetRequiredService<IGraphicTextService>().MeasureString(IntegrationFont.Name, "ABA"));

			var expectedWidth = (IntegrationFont.GlyphWidth * 3) + (IntegrationFont.Spacing * 2);
			Assert.Equal(new Vector2(expectedWidth, IntegrationFont.LineSpacing), size);
		}

		[SkippableFact]
		public void SimpleText_WritesEachLine_OneLineSpacingBelowTheLineBefore()
		{
			engineHost.SkipIfUnavailable();
			var model = new SimpleTextModel
			{
				FontName = IntegrationFont.Name,
				TextColor = Color.Yellow,
				TextLines =
				[
					new TextLineModel { Text = "AB", IsManualBreak = true },
					new TextLineModel { Text = "A", IsManualBreak = true },
				],
			};

			var image = engineHost.Invoke(e =>
			{
				var simpleText = e.Services.GetRequiredService<IGraphicTextService>().GetSimpleTextFromModel(model)!;
				var drawContext = e.Services.GetRequiredService<DrawContext>();

				return Render(e, nameof(SimpleText_WritesEachLine_OneLineSpacingBelowTheLineBefore), () =>
				{
					drawContext.DrawingService.BeginDraw();
					simpleText.Write(new GameTime(), drawContext, TextPosition);
					drawContext.DrawingService.EndDraw();
				});
			});

			var left = (int)TextPosition.X;
			var top = (int)TextPosition.Y;
			var secondLineTop = top + IntegrationFont.LineSpacing;
			var secondGlyphLeft = left + IntegrationFont.GlyphWidth + IntegrationFont.Spacing;
			Assert.Equal(Color.Yellow, image.GetPixel(left, top));
			Assert.Equal(Color.Yellow, image.GetPixel(secondGlyphLeft, top));
			Assert.Equal(Color.Yellow, image.GetPixel(left, secondLineTop));
			Assert.Equal(Background, image.GetPixel(secondGlyphLeft, secondLineTop));
			Assert.Equal(Background, image.GetPixel(left, top + IntegrationFont.GlyphHeight));
		}

		[SkippableFact]
		public void WritableText_DrawsItsCursorAfterTheLastCharacter_WhileBeingEdited()
		{
			engineHost.SkipIfUnavailable();
			var model = new WritableTextModel
			{
				FontName = IntegrationFont.Name,
				TextColor = Color.Yellow,
				TextCursorColor = Color.Lime,
				TextLines =
				[
					new TextLineModel { Text = "AB", IsManualBreak = true },
				],
			};

			var image = engineHost.Invoke(e =>
			{
				var writableText = e.Services.GetRequiredService<IGraphicTextService>().GetWritableTextFromModel(model)!;
				writableText.TextIsBeingEdited = true;
				var drawContext = e.Services.GetRequiredService<DrawContext>();

				return Render(e, nameof(WritableText_DrawsItsCursorAfterTheLastCharacter_WhileBeingEdited), () =>
				{
					drawContext.DrawingService.BeginDraw();
					writableText.Write(new GameTime(), drawContext, TextPosition);
					drawContext.DrawingService.EndDraw();
				});
			});

			var left = (int)TextPosition.X;
			var top = (int)TextPosition.Y;
			var textWidth = (IntegrationFont.GlyphWidth * 2) + IntegrationFont.Spacing;
			Assert.Equal(Color.Yellow, image.GetPixel(left, top));
			Assert.Equal(Color.Lime, image.GetPixel(left + textWidth, top + 1));
		}
	}
}
