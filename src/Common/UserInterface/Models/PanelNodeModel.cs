using Common.UserInterface.Enums;
using Common.UserInterface.Layout;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// The saved form of a panel.
	/// </summary>
	public class PanelNodeModel : UiNodeModel
	{
		/// <summary>
		/// Gets or sets the direction.
		/// </summary>
		public UiDirection Direction { get; set; }

		/// <summary>
		/// Gets or sets the gap.
		/// </summary>
		public float Gap { get; set; }

		/// <summary>
		/// Gets or sets the padding.
		/// </summary>
		public UiEdges Padding { get; set; }

		/// <summary>
		/// Gets or sets the justify.
		/// </summary>
		public UiJustify Justify { get; set; }

		/// <summary>
		/// Gets or sets the align.
		/// </summary>
		public UiAlign Align { get; set; }

		/// <summary>
		/// Gets or sets the wrap.
		/// </summary>
		public bool Wrap { get; set; }

		/// <summary>
		/// Gets or sets the scrollable.
		/// </summary>
		public bool Scrollable { get; set; }

		/// <summary>
		/// Gets or sets the children.
		/// </summary>
		public UiNodeModel[] Children { get; set; }
	}
}
