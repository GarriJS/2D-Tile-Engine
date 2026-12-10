using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Engine.DiskModels;
using Engine.DiskModels.Drawing.Abstract;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// The saved form of a user interface node.
	/// </summary>
	public abstract class UiNodeModel : BaseDiskModel
	{
		/// <summary>
		/// Gets or sets the id.
		/// </summary>
		public string Id { get; set; }

		/// <summary>
		/// Gets or sets the width.
		/// </summary>
		public UiLength Width { get; set; }

		/// <summary>
		/// Gets or sets the height.
		/// </summary>
		public UiLength Height { get; set; }

		/// <summary>
		/// Gets or sets the min width.
		/// </summary>
		public float? MinWidth { get; set; }

		/// <summary>
		/// Gets or sets the max width.
		/// </summary>
		public float? MaxWidth { get; set; }

		/// <summary>
		/// Gets or sets the min height.
		/// </summary>
		public float? MinHeight { get; set; }

		/// <summary>
		/// Gets or sets the max height.
		/// </summary>
		public float? MaxHeight { get; set; }

		/// <summary>
		/// Gets or sets the margin.
		/// </summary>
		public UiEdges Margin { get; set; }

		/// <summary>
		/// Gets or sets the anchor.
		/// </summary>
		public UiAnchor Anchor { get; set; }

		/// <summary>
		/// Gets or sets the offset x.
		/// </summary>
		public float OffsetX { get; set; }

		/// <summary>
		/// Gets or sets the offset y.
		/// </summary>
		public float OffsetY { get; set; }

		/// <summary>
		/// Gets or sets the visible.
		/// </summary>
		public bool Visible { get; set; } = true;

		/// <summary>
		/// Gets or sets the enabled.
		/// </summary>
		public bool Enabled { get; set; } = true;

		/// <summary>
		/// Gets or sets the tooltip.
		/// </summary>
		public string Tooltip { get; set; }

		/// <summary>
		/// The name of the function to run when the node is clicked.
		/// </summary>
		public string ClickEventName { get; set; }

		/// <summary>
		/// Gets or sets the background.
		/// </summary>
		public ImageBaseModel Background { get; set; }
	}
}
