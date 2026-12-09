using Common.UserInterface.Services.Contracts;
using Engine.Graphics.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Measures text with the loaded fonts.
	/// </summary>
	/// <param name="graphicTextService">The graphic text service.</param>
	public sealed class UiTextMeasurer(IGraphicTextService graphicTextService) : IUiTextMeasurer
	{
		private readonly IGraphicTextService _graphicTextService = graphicTextService;

		/// <summary>
		/// Measures the text.
		/// </summary>
		/// <param name="fontName">The font name.</param>
		/// <param name="text">The text.</param>
		/// <returns>The size of the text.</returns>
		public Vector2 Measure(string fontName, string text)
		{
			var result = this._graphicTextService.MeasureString(fontName, text ?? string.Empty);

			return result;
		}
	}
}
