using Common.DiskModels.UserInterface;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Typing.Models;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Graphics.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Represents a simple text with margin service.
	/// </summary>
	/// <remarks>
	/// Initializes the simple text with margin service.
	/// </remarks>
	/// <param name="fontService">The font service.</param>
	/// <param name="uiMarginService">The ui margin service.</param>
	/// <param name="graphicTextService">The graphic text service.</param>
	sealed public class GraphicalTextWithMarginService(IFontService fontService, IUiMarginService uiMarginService, IGraphicTextService graphicTextService) : ISimpleTextWithMarginService
	{
		readonly private IFontService _fontService = fontService;
		readonly private IUiMarginService _uiMarginService = uiMarginService;
		readonly private IGraphicTextService _graphicTextService = graphicTextService;

		/// <summary>
		/// Gets the simple text with margin from the model.
		/// </summary>
		/// <param name="model">The simple text with margin.</param>
		/// <returns>The simple text with margin.</returns>
		public SimpleTextWithMargin GetSimpleTextWithMarginFromModel(SimpleTextWithMarginModel model)
		{
			if (model is null)
				return null;

            var font = this._fontService.GetSpriteFont(model.FontName);
			font ??= this._fontService.DebugSpriteFont;
			var margin = this._uiMarginService.GetUiMarginFromModel(model.Margin);
            var textLines = new List<TextLine>(model.TextLines.Length);

            for (int i = 0; i < model.TextLines.Length; i++)
                textLines.Add(this._graphicTextService.GetTextLineFromModel(model.TextLines[i]));

            var result = new SimpleTextWithMargin
			{
				MaxLineCharacterCount = null,
				MaxLinesCount = null,
				FontName = model.FontName,
				TextLines = textLines,
				TextColor = model.TextColor,
				Font = font,
				Margin = margin
			};

			return result;
		}
	}
}
