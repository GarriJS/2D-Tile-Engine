using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using System;

namespace Engine.Graphics.Services.Contracts
{
	/// <summary>
	/// Builds simple and composite images from their models. Each image checks out its own texture, so the texture stays
	/// loaded for as long as the image is alive.
	/// </summary>
	public interface IImageService
	{
		/// <summary>
		/// Gets the image from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The image.</returns>
		/// <remarks>Every failure but a null model is logged as an error before it is thrown.</remarks>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of image the service can build, a simple image has no texture region, a
		/// composite image does not have valid texture regions (including a simple region in a middle row or column), or the model has no texture name or no texture with its texture name is registered.
		/// </exception>
		public IAmAImage GetImageFromModel(ImageBaseModel model);

		/// <summary>
		/// Gets the image from the model.
		/// </summary>
		/// <typeparam name="T">The type of image.</typeparam>
		/// <param name="model">The model.</param>
		/// <returns>The image.</returns>
		/// <remarks>Every failure but a null model is logged as an error before it is thrown.</remarks>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of image the service can build, a simple image has no texture region, a
		/// composite image does not have valid texture regions (including a simple region in a middle row or column), or the model has no texture name or no texture with its texture name is registered.
		/// </exception>
		/// <exception cref="InvalidCastException">Thrown when the model builds an image that is not of the type.</exception>
		public T GetImageFromModel<T>(ImageBaseModel model) where T : IAmAImage;
	}
}
