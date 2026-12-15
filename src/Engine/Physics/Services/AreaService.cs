using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Contracts;
using Engine.Physics.Models;
using Engine.Physics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.Physics.Services.Contracts;
using System;

namespace Engine.Physics.Services
{
	/// <summary>
	/// Represents a area service.
	/// </summary>
	/// <param name="positionService">The position service.</param>
	public sealed class AreaService(IPositionService positionService) : IAreaService
	{
		private readonly IPositionService _positionService = positionService;

		/// <summary>
		/// Gets the area from the model.
		/// </summary>
		/// <param name="areaModel">The area model.</param>
		/// <returns>The area.</returns>
		public IAmAArea GetAreaFromModel(IAmAAreaModel areaModel)
		{
			var result = this.GetAreaFromModel<IAmAArea>(areaModel);

			return result;
		}

		/// <summary>
		/// Gets the area from the model.
		/// </summary>
		/// <param name="areaModel">The area model.</param>
		/// <param name="position">The position</param>
		/// <returns>The area.</returns>
		public T GetAreaFromModel<T>(IAmAAreaModel areaModel, Position position = null) where T : IAmAArea
		{
			position ??= this._positionService.GetPositionFromModel(areaModel.Position);

			switch (areaModel)
			{
				case AreaCollectionModel areaCollectionModel:

					var width = 0f;
					var height = 0f;
					var areas = new OffsetSubArea[areaCollectionModel.SubAreas?.Length ?? 0];

					// The collection reaches from its position to the furthest right and bottom edges of its sub areas.
					for (var i = 0; i < areas.Length; i++)
					{
						var area = this.GetOffsetSubAreaFromModel(areaCollectionModel.SubAreas[i]);
						width = Math.Max(width, area.HorizontalOffset + area.Width);
						height = Math.Max(height, area.VerticalOffset + area.Height);
						areas[i] = area;
					}

					var areaCollection = new AreaCollection
					{
						Width = width,
						Height = height,
						Position = position,
						SubAreas = areas
					};

					if (areaCollection is T resultCollection)
						return resultCollection;

					break;

				case OffsetAreaModel offsetAreaModel:

					var offsetArea = new OffsetArea
					{
						Width = offsetAreaModel.Width,
						Height = offsetAreaModel.Height,
						Position = position,
						VerticalOffset = offsetAreaModel.VerticalOffset,
						HorizontalOffset = offsetAreaModel.HorizontalOffset
					};

					if (offsetArea is T resultOffsetArea)
						return resultOffsetArea;

					break;

				case AreaModel simpleAreaModel:

					var simpleArea = new SimpleArea
					{
						Width = simpleAreaModel.Width,
						Height = simpleAreaModel.Height,
						Position = position,
					};

					if (simpleArea is T resultSimpleArea)
						return resultSimpleArea;

					break;
			}

			throw new InvalidCastException($"Cannot cast the area model of type {areaModel.GetType()} to {typeof(T)}.");
		}

		/// <summary>
		/// Gets the sub area from the model.
		/// </summary>
		/// <param name="subAreaModel">The sub area model.</param>
		/// <returns>The sub area.</returns>
		public SubArea GetSubAreaFromModel(SubAreaModel subAreaModel)
		{
			var result = new SubArea
			{
				Width = subAreaModel.Width,
				Height = subAreaModel.Height
			};

			return result;
		}

		/// <summary>
		/// Gets the offset sub area from the model.
		/// </summary>
		/// <param name="offsetSubAreaModel">The off set sub area model.</param>
		/// <returns>The offset sub area.</returns>
		public OffsetSubArea GetOffsetSubAreaFromModel(OffsetSubAreaModel offsetSubAreaModel)
		{
			var result = new OffsetSubArea
			{
				Width = offsetSubAreaModel.Width,
				Height = offsetSubAreaModel.Height,
				HorizontalOffset = offsetSubAreaModel.HorizontalOffset,
				VerticalOffset = offsetSubAreaModel.VerticalOffset
			};

			return result;
		}
	}
}
