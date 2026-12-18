using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using System;

namespace Engine.Graphics.Services.Contracts
{
	/// <summary>
	/// Represents an image service, which builds images from their models.
	/// </summary>
	public interface IImageService
	{
		/// <summary>
		/// Gets the image from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The image.</returns>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of image the service can build, a simple image has no texture region, or a
		/// composite image does not have valid texture regions.
		/// </exception>
		public IAmAImage GetImageFromModel(ImageBaseModel model);

		/// <summary>
		/// Gets the image from the model.
		/// </summary>
		/// <typeparam name="T">The type of image.</typeparam>
		/// <param name="model">The model.</param>
		/// <returns>The image.</returns>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of image the service can build, a simple image has no texture region, or a
		/// composite image does not have valid texture regions.
		/// </exception>
		public T GetImageFromModel<T>(ImageBaseModel model) where T : IAmAImage;
	}
}
