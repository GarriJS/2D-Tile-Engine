using Engine.DiskModels.Drawing;

namespace Common.UserInterface.Nodes
{
	/// <summary>
	/// A clickable panel. Its caption or icon are ordinary child nodes.
	/// </summary>
	public sealed class UiButtonNode : UiPanelNode
	{
		/// <summary>
		/// Gets or sets the click animation.
		/// </summary>
		public TriggeredAnimationModel ClickAnimation { get; init; }

		/// <inheritdoc />
		public override bool IsInteractive => true;
	}
}
