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
	/// Represents an area service.
	/// </summary>
	public interface IAreaService
	{
		/// <summary>
		/// Gets the area from the model.
		/// </summary>
		/// <param name="areaModel">The area model.</param>
		/// <returns>The area.</returns>
		public IAmAArea GetAreaFromModel(IAmAAreaModel areaModel);

		/// <summary>
		/// Gets the area from the model.
		/// </summary>
		/// <param name="areaModel">The area model.</param>
		/// <param name="position">The position</param>
		/// <returns>The area.</returns>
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
		/// <param name="offsetSubAreaModel">The off set sub area model.</param>
		/// <returns>The offset sub area.</returns>
		public OffsetSubArea GetOffsetSubAreaFromModel(OffsetSubAreaModel offsetSubAreaModel);

		/// <summary>
		/// Gets the sub area from the model, whichever kind of sub area model it is.
		/// </summary>
		/// <typeparam name="T">The type of sub area.</typeparam>
		/// <param name="subAreaModel">The sub area model.</param>
		/// <returns>The sub area.</returns>
		/// <exception cref="InvalidCastException">Thrown when the model does not make a sub area of the type.</exception>
		public T GetSubAreaFromModel<T>(SubAreaBaseModel subAreaModel) where T : SubAreaBase;
	}
}
