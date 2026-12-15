using Common.UserInterface.Layout;
using Common.UserInterface.Services.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using System;

namespace Common.UserInterface.Nodes
{
	/// <summary>
	/// A box which toggles when clicked.
	/// </summary>
	public sealed class UiCheckboxNode : UiNode
	{
		/// <summary>
		/// The size used when none is given.
		/// </summary>
		public const float DefaultSize = 24;

		/// <summary>
		/// Gets or sets the is checked.
		/// </summary>
		public bool IsChecked { get; set; }

		/// <summary>
		/// Gets or sets the checked image.
		/// </summary>
		public ImageBaseModel CheckedImage { get; init; }

		/// <summary>
		/// Gets or sets the unchecked image.
		/// </summary>
		public ImageBaseModel UncheckedImage { get; init; }

		/// <inheritdoc />
		public override bool IsInteractive => true;

		/// <summary>
		/// Occurs after a click has toggled the box.
		/// </summary>
		public event Action<UiCheckboxNode> CheckedChanged;

		/// <inheritdoc />
		protected override void OnClick()
		{
			this.IsChecked = false == this.IsChecked;
			this.CheckedChanged?.Invoke(this);
		}

		/// <inheritdoc />
		protected override UiSize MeasureContent(UiSize available, IUiTextMeasurer textMeasurer) => new(DefaultSize, DefaultSize);
	}
}
