using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Engine.DiskModels.Physics.Contracts;
using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Models.SubAreas.Abstract;
using Engine.Physics.Areas.Services.Contracts;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services.Contracts;
using System;

namespace Engine.Physics.Areas.Services
{
	/// <summary>
	/// Represents an area service.
	/// </summary>
	/// <param name="positionService">The position service.</param>
	public sealed class AreaService(IPositionService positionService) : IAreaService
	{
		private readonly IPositionService _positionService = positionService;

		/// <inheritdoc />
		public IAmAArea GetAreaFromModel(IAmAAreaModel areaModel)
		{
			var result = this.GetAreaFromModel<IAmAArea>(areaModel);

			return result;
		}

		/// <inheritdoc />
		public T GetAreaFromModel<T>(IAmAAreaModel areaModel, Position? position = null) where T : IAmAArea
		{
			position ??= this._positionService.GetPositionFromModel(areaModel.Position);

			switch (areaModel)
			{
				case AreaCollectionModel areaCollectionModel:

					var subAreaModels = areaCollectionModel.SubAreas ?? [];
					var areas = new OffsetSubArea[subAreaModels.Length];

					for (var i = 0; i < areas.Length; i++)
						areas[i] = this.GetOffsetSubAreaFromModel(subAreaModels[i]);

					var areaCollection = new AreaCollection
					{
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

				case SimpleAreaModel simpleAreaModel:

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

		/// <inheritdoc />
		public SubArea GetSubAreaFromModel(SubAreaModel subAreaModel)
		{
			var result = new SubArea
			{
				Width = subAreaModel.Width,
				Height = subAreaModel.Height
			};

			return result;
		}

		/// <inheritdoc />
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

		/// <inheritdoc />
		public T GetSubAreaFromModel<T>(SubAreaBaseModel subAreaModel) where T : SubAreaBase
		{
			switch (subAreaModel)
			{
				case OffsetSubAreaModel offsetSubAreaModel:

					var offsetSubArea = this.GetOffsetSubAreaFromModel(offsetSubAreaModel);

					if (offsetSubArea is T resultOffsetSubArea)
						return resultOffsetSubArea;

					break;

				case SubAreaModel plainSubAreaModel:

					var subArea = this.GetSubAreaFromModel(plainSubAreaModel);

					if (subArea is T resultSubArea)
						return resultSubArea;

					break;
			}

			throw new InvalidCastException($"Cannot cast the sub area model of type {subAreaModel.GetType()} to {typeof(T)}.");
		}
	}
}
