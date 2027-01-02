using Engine.DiskModels.Drawing;
using Engine.Graphics.Models;
using System;

namespace Engine.Graphics.Services.Contracts
{
	/// <summary>
	/// Builds independent graphics, graphics with a position and draw layer of their own, from their models.
	/// </summary>
	public interface IIndependentGraphicService
	{
		/// <summary>
		/// Gets the independent graphic from the model, with a new position built from the model's.
		/// </summary>
		/// <param name="independentGraphicModel">The independent graphic model.</param>
		/// <param name="drawLayer">The draw layer, which replaces the one in the model when given.</param>
		/// <returns>The independent graphic.</returns>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown, and logged, when the model has no graphic. Building the graphic and the transform can also throw what
		/// <see cref="IGraphicService.GetGraphicFromModel"/> and <see cref="IGraphicService.GetDrawTransformFromModel"/> throw.
		/// A model with no transform is drawn with <see cref="DrawTransform.IDENTITY"/>.
		/// </exception>
		public IndependentGraphic GetIndependentGraphicFromModel(IndependentGraphicModel independentGraphicModel, int? drawLayer = null);
	}
}
