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
			ArgumentNullException.ThrowIfNull(areaModel);

			position ??= this._positionService.GetPositionFromModel(areaModel.Position);
			IAmAArea area = areaModel switch
			{
				AreaCollectionModel areaCollectionModel => this.GetAreaCollectionFromModel(areaCollectionModel, position),
				OffsetAreaModel offsetAreaModel => new OffsetArea
				{
					Width = offsetAreaModel.Width,
					Height = offsetAreaModel.Height,
					Position = position,
					VerticalOffset = offsetAreaModel.VerticalOffset,
					HorizontalOffset = offsetAreaModel.HorizontalOffset,
				},
				SimpleAreaModel simpleAreaModel => new SimpleArea
				{
					Width = simpleAreaModel.Width,
					Height = simpleAreaModel.Height,
					Position = position,
				},
				_ => throw this._loggingService.LogAsError(nameof(AreaService), new ArgumentException($"No area can be built from a {areaModel.GetType().Name}. The area service builds areas from a {nameof(AreaCollectionModel)}, an {nameof(OffsetAreaModel)} or a {nameof(SimpleAreaModel)}.", nameof(areaModel))),
			};

			if (area is not T result)
				throw this._loggingService.LogAsError(nameof(AreaService), new InvalidCastException($"A {areaModel.GetType().Name} builds a {area.GetType().Name}, which is not the {typeof(T).Name} asked for."));

			return result;
		}

		/// <inheritdoc />
		public SubArea GetSubAreaFromModel(SubAreaModel subAreaModel)
		{
			ArgumentNullException.ThrowIfNull(subAreaModel);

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
			ArgumentNullException.ThrowIfNull(offsetSubAreaModel);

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
			ArgumentNullException.ThrowIfNull(subAreaModel);

			SubAreaBase subArea = subAreaModel switch
			{
				OffsetSubAreaModel offsetSubAreaModel => this.GetOffsetSubAreaFromModel(offsetSubAreaModel),
				SubAreaModel plainSubAreaModel => this.GetSubAreaFromModel(plainSubAreaModel),
				_ => throw this._loggingService.LogAsError(nameof(AreaService), new ArgumentException($"No sub area can be built from a {subAreaModel.GetType().Name}. The area service builds sub areas from an {nameof(OffsetSubAreaModel)} or a {nameof(SubAreaModel)}.", nameof(subAreaModel))),
			};

			if (subArea is not T result)
				throw this._loggingService.LogAsError(nameof(AreaService), new InvalidCastException($"A {subAreaModel.GetType().Name} builds a {subArea.GetType().Name}, which is not the {typeof(T).Name} asked for."));

			return result;
		}

		/// <summary>
		/// Gets an area collection from its model.
		/// </summary>
		/// <param name="areaCollectionModel">The area collection model.</param>
		/// <param name="position">The position the area collection shares with its owner.</param>
		/// <returns>The area collection.</returns>
		private AreaCollection GetAreaCollectionFromModel(AreaCollectionModel areaCollectionModel, Position position)
		{
			var subAreaModels = areaCollectionModel.SubAreas ?? [];
			var subAreas = new OffsetSubArea[subAreaModels.Length];

			for (var i = 0; i < subAreas.Length; i++)
			{
				var subAreaModel = subAreaModels[i];

				if (subAreaModel is null)
					throw this._loggingService.LogAsError(nameof(AreaService), new ArgumentException("Area collection has a missing sub area.", nameof(areaCollectionModel)));

				subAreas[i] = this.GetOffsetSubAreaFromModel(subAreaModel);
			}

			var result = new AreaCollection
			{
				Position = position,
				SubAreas = subAreas,
			};

			return result;
		}
	}
}
