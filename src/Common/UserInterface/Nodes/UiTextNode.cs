using Common.UserInterface.Layout;
using Common.UserInterface.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Common.UserInterface.Nodes
{
	/// <summary>
	/// A piece of text. Lines are separated by new line characters.
	/// </summary>
	sealed public class UiTextNode : UiNode
	{
		private string _text = string.Empty;

		/// <summary>
		/// Changing the text lays the screen out again.
		/// </summary>
		public string Text { get => this._text; set => this.SetLayoutValue(ref this._text, value ?? string.Empty); }

		/// <summary>
		/// Gets or sets the font name.
		/// </summary>
		public string FontName { get; init; }

		/// <summary>
		/// Gets or sets the text color.
		/// </summary>
		public Color TextColor { get; init; }

		override protected UiSize MeasureContent(UiSize available, IUiTextMeasurer textMeasurer)
		{
			var size = textMeasurer.Measure(this.FontName, this.Text);

			return new UiSize(size.X, size.Y);
		}
	}
}
