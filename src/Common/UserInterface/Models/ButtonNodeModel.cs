using Engine.DiskModels.Drawing;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// The saved form of a button.
	/// </summary>
	sealed public class ButtonNodeModel : PanelNodeModel
	{
		/// <summary>
		/// Gets or sets the click animation.
		/// </summary>
		public TriggeredAnimationModel ClickAnimation { get; set; }
	}
}
