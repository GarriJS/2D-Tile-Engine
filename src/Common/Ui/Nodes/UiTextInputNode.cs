using Common.Ui.Layout;
using Common.Ui.Services.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using Microsoft.Xna.Framework;

namespace Common.Ui.Nodes
{
	/// <summary>
	/// A single line of editable text. Its size depends on the character limit, not on what has been typed.
	/// </summary>
	sealed public class UiTextInputNode : UiNode
	{
		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		public string Text { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets the max characters.
		/// </summary>
		public int MaxCharacters { get; init; }

		/// <summary>
		/// Gets or sets the font name.
		/// </summary>
		public string FontName { get; init; }

		/// <summary>
		/// Gets or sets the text color.
		/// </summary>
		public Color TextColor { get; init; }

		/// <summary>
		/// Gets or sets the active background.
		/// </summary>
		public ImageBaseModel ActiveBackground { get; init; }

		override public bool IsInteractive => true;

		override protected UiSize MeasureContent(UiSize available, IUiTextMeasurer textMeasurer)
		{
			var widest = textMeasurer.Measure(this.FontName, "W");

			return new UiSize(widest.X * this.MaxCharacters, widest.Y);
		}
	}
}
