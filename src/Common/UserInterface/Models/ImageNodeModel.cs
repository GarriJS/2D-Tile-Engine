using Engine.DiskModels.Drawing.Abstract;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// The saved form of a picture.
	/// </summary>
	public sealed class ImageNodeModel : UiNodeModel
	{
		/// <summary>
		/// Gets or sets the image.
		/// </summary>
		public ImageBaseModel Image { get; set; }
	}
}
