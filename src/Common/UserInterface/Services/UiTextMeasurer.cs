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

		/// <inheritdoc />
		public Vector2 Measure(string fontName, string text)
		{
			var result = this._graphicTextService.MeasureString(fontName, text ?? string.Empty);

			return result;
		}
	}
}
