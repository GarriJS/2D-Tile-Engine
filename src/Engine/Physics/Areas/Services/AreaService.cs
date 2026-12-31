using Engine.Debugging.Services.Contracts;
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
	/// Builds areas and sub areas, logging which model it was given when it can't build the area asked for.
	/// </summary>
	/// <param name="positionService">The position service.</param>
	/// <param name="loggingService">The logging service, which explains why a model could not be built.</param>
	public sealed class AreaService(IPositionService positionService, ILoggingService loggingService) : IAreaService
	{
		private readonly IPositionService _positionService = positionService;
		private readonly ILoggingService _loggingService = loggingService;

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
			IAmAArea? area = null;

			switch (areaModel)
			{
				case AreaCollectionModel areaCollectionModel:

					var subAreaModels = areaCollectionModel.SubAreas ?? [];
					var areas = new OffsetSubArea[subAreaModels.Length];

					for (var i = 0; i < areas.Length; i++)
						areas[i] = this.GetOffsetSubAreaFromModel(subAreaModels[i]);

					area = new AreaCollection
					{
						Position = position,
						SubAreas = areas
					};

					break;

				case OffsetAreaModel offsetAreaModel:

					area = new OffsetArea
					{
						Width = offsetAreaModel.Width,
						Height = offsetAreaModel.Height,
						Position = position,
						VerticalOffset = offsetAreaModel.VerticalOffset,
						HorizontalOffset = offsetAreaModel.HorizontalOffset
					};

					break;

				case SimpleAreaModel simpleAreaModel:

					area = new SimpleArea
					{
						Width = simpleAreaModel.Width,
						Height = simpleAreaModel.Height,
						Position = position,
					};

					break;
			}

			if (area is null)
				throw this._loggingService.LogAsError(nameof(AreaService), new InvalidCastException($"No area can be built from a {areaModel.GetType().Name}. The area service builds areas from a {nameof(AreaCollectionModel)}, an {nameof(OffsetAreaModel)} or a {nameof(SimpleAreaModel)}."));

			if (area is not T result)
				throw this._loggingService.LogAsError(nameof(AreaService), new InvalidCastException($"A {areaModel.GetType().Name} builds a {area.GetType().Name}, which is not the {typeof(T).Name} asked for."));

			return result;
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
			SubAreaBase? subArea = subAreaModel switch
			{
				OffsetSubAreaModel offsetSubAreaModel => this.GetOffsetSubAreaFromModel(offsetSubAreaModel),
				SubAreaModel plainSubAreaModel => this.GetSubAreaFromModel(plainSubAreaModel),
				_ => null
			};

			if (subArea is null)
				throw this._loggingService.LogAsError(nameof(AreaService), new InvalidCastException($"No sub area can be built from a {subAreaModel.GetType().Name}. The area service builds sub areas from an {nameof(OffsetSubAreaModel)} or a {nameof(SubAreaModel)}."));

			if (subArea is not T result)
				throw this._loggingService.LogAsError(nameof(AreaService), new InvalidCastException($"A {subAreaModel.GetType().Name} builds a {subArea.GetType().Name}, which is not the {typeof(T).Name} asked for."));

			return result;
		}
	}
}
