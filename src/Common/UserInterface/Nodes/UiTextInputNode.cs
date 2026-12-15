using Common.UserInterface.Layout;
using Common.UserInterface.Services.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using Microsoft.Xna.Framework;
using System;

namespace Common.UserInterface.Nodes
{
	/// <summary>
	/// A single line of editable text. Its size depends on the character limit, not on what has been typed.
	/// </summary>
	public sealed class UiTextInputNode : UiNode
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

		/// <summary>
		/// Gets or sets where the caret sits in the text.
		/// </summary>
		public int CaretIndex { get; set; }

		/// <summary>
		/// Whether the node is receiving typed text.
		/// </summary>
		public bool IsActive { get; set; }

		/// <summary>
		/// Occurs when the node is clicked and so asks to receive typed text.
		/// </summary>
		public event Action<UiTextInputNode> Activated;

		/// <inheritdoc />
		public override bool IsInteractive => true;

		/// <inheritdoc />
		protected override void OnClick() => this.Activated?.Invoke(this);

		/// <inheritdoc />
		protected override UiSize MeasureContent(UiSize available, IUiTextMeasurer textMeasurer)
		{
			var widest = textMeasurer.Measure(this.FontName, "W");

			var result = new UiSize(widest.X * this.MaxCharacters, widest.Y);

			return result;
		}
	}
}
