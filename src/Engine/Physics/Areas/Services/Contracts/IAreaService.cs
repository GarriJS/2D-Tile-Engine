using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Engine.DiskModels.Physics.Contracts;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Models.SubAreas.Abstract;
using Engine.Physics.Positions.Models;
using System;

namespace Engine.Physics.Areas.Services.Contracts
{
	/// <summary>
	/// Builds areas and sub areas from their models. An area can be given its owner's position instead of its own, so the
	/// area moves when the owner does.
	/// </summary>
	public interface IAreaService
	{
		/// <summary>
		/// Gets the area from the model.
		/// </summary>
		/// <param name="areaModel">The area model.</param>
		/// <returns>The area.</returns>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of area model the service builds, or an area collection model has a missing sub area.
		/// </exception>
		public IAmAArea GetAreaFromModel(IAmAAreaModel areaModel);

		/// <summary>
		/// Gets the area from the model.
		/// </summary>
		/// <typeparam name="T">The type of area.</typeparam>
		/// <param name="areaModel">The area model.</param>
		/// <param name="position">
		/// The position to place the area at, such as its owner's, so the two stay tied together. When given, the model's position
		/// is ignored; when null, a new position is built from the model.
		/// </param>
		/// <returns>The area.</returns>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of area model the service builds, or an area collection model has a missing sub area.
		/// </exception>
		/// <exception cref="InvalidCastException">Thrown when the model does not make an area of the type.</exception>
		public T GetAreaFromModel<T>(IAmAAreaModel areaModel, Position? position = null) where T : IAmAArea;

		/// <summary>
		/// Gets the sub area from the model.
		/// </summary>
		/// <param name="subAreaModel">The sub area model.</param>
		/// <returns>The sub area.</returns>
		public SubArea GetSubAreaFromModel(SubAreaModel subAreaModel);

		/// <summary>
		/// Gets the offset sub area from the model.
		/// </summary>
		/// <param name="offsetSubAreaModel">The offset sub area model.</param>
		/// <returns>The offset sub area.</returns>
		public OffsetSubArea GetOffsetSubAreaFromModel(OffsetSubAreaModel offsetSubAreaModel);

		/// <summary>
		/// Gets the sub area from the model, whichever kind of sub area model it is.
		/// </summary>
		/// <typeparam name="T">The type of sub area.</typeparam>
		/// <param name="subAreaModel">The sub area model.</param>
		/// <returns>The sub area.</returns>
		/// <exception cref="ArgumentException">Thrown when the model is not a kind of sub area model the service builds.</exception>
		/// <exception cref="InvalidCastException">Thrown when the model does not make a sub area of the type.</exception>
		public T GetSubAreaFromModel<T>(SubAreaBaseModel subAreaModel) where T : SubAreaBase;
	}
}
