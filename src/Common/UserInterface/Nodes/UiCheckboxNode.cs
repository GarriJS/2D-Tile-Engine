using Common.UserInterface.Layout;
using Common.UserInterface.Services.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using System;

namespace Common.UserInterface.Nodes
{
	/// <summary>
	/// A box which toggles when clicked.
	/// </summary>
	sealed public class UiCheckboxNode : UiNode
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

		override public bool IsInteractive => true;

		/// <summary>
		/// Occurs after a click has toggled the box.
		/// </summary>
		public event Action<UiCheckboxNode> CheckedChanged;

		override protected void OnClick()
		{
			this.IsChecked = false == this.IsChecked;
			this.CheckedChanged?.Invoke(this);
		}

		override protected UiSize MeasureContent(UiSize available, IUiTextMeasurer textMeasurer) => new(DefaultSize, DefaultSize);
	}
}
