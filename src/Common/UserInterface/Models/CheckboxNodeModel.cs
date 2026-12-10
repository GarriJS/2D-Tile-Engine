using Engine.DiskModels.Drawing.Abstract;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// The saved form of a checkbox.
	/// </summary>
	public sealed class CheckboxNodeModel : UiNodeModel
	{
		/// <summary>
		/// Gets or sets the is checked.
		/// </summary>
		public bool IsChecked { get; set; }

		/// <summary>
		/// Gets or sets the checked image.
		/// </summary>
		public ImageBaseModel CheckedImage { get; set; }

		/// <summary>
		/// Gets or sets the unchecked image.
		/// </summary>
		public ImageBaseModel UncheckedImage { get; set; }
	}
}
