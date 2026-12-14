using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;

namespace Engine.Graphics.Services.Contracts
{
	/// <summary>
	/// Represents a image service.
	/// </summary>
	public interface IImageService
	{
		/// <summary>
		/// Gets the image from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The image.</returns>
		public IAmAImage GetImageFromModel(ImageBaseModel model);

		/// <summary>
		/// Gets the image from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The image.</returns>
		public T GetImageFromModel<T>(ImageBaseModel model) where T : IAmAImage;
	}
}
