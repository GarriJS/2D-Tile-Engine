using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;

namespace Engine.Graphics.Services.Contracts
{
	/// <summary>
	/// Builds a graphic from any graphic model when the caller doesn't know which kind it is (image, animation, or a kind a
	/// module adds), by handing it to the processor registered for the model's type. Also builds texture regions.
	/// </summary>
	public interface IGraphicService
	{
		/// <summary>
		/// Gets the graphic from the model, through the model processor added for the model's type.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The graphic.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="System.ArgumentException">Thrown, and logged, when no processor that makes a graphic is added for the model's type.</exception>
		public IAmAGraphic GetGraphicFromModel(GraphicBaseModel model);

		/// <summary>
		/// Gets the texture region from the model.
		/// </summary>
		/// <param name="textureRegionModel">The texture region model.</param>
		/// <returns>
		/// The texture region. Without a display area in the model, it is drawn at the size of its texture box. A simple region's
		/// display area is always its texture box size; a different one in the model is logged as a warning and ignored.
		/// </returns>
		/// <exception cref="System.ArgumentException">Thrown, and logged, when the region is tiled and its texture box has no width or height.</exception>
		public TextureRegion GetTextureRegionFromModel(TextureRegionModel textureRegionModel);

		/// <summary>
		/// Gets the draw transform from the model.
		/// </summary>
		/// <param name="drawTransformModel">The draw transform model.</param>
		/// <returns>The draw transform.</returns>
		/// <exception cref="System.ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown, and logged, when the rotation or origin is not a number or is infinite, or a scale is not above 0.
		/// </exception>
		public DrawTransform GetDrawTransformFromModel(DrawTransformModel drawTransformModel);
	}
}
