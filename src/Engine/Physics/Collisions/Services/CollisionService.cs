using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Areas;
using Engine.Physics.Areas.Models.Abstract;
using Engine.Physics.Areas.Services.Contracts;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Collisions.Services.Contracts;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services.Contracts;
using System;
using System.Collections.Generic;

namespace Engine.Physics.Collisions.Services
{
	/// <summary>
	/// Represents a collision service.
	/// </summary>
	/// <param name="functionService">The function service.</param>
	/// <param name="positionService">The position service.</param>
	/// <param name="areaService">The area service.</param>
	/// <param name="modelProcessingService">The model processing service.</param>
	/// <param name="collisionRuleName">The name the project registered its collision rule under, or null for no rule.</param>
	public sealed class CollisionService(IFunctionService functionService, IPositionService positionService, IAreaService areaService, IModelProcessingService modelProcessingService, string? collisionRuleName) : ICollisionService
	{
		private readonly IFunctionService _functionService = functionService;
		private readonly IPositionService _positionService = positionService;
		private readonly IAreaService _areaService = areaService;
		private readonly IModelProcessingService _modelProcessingService = modelProcessingService;

		/// <summary>
		/// The name the project registered its collision rule under, or null for no rule.
		/// </summary>
		private readonly string? _collisionRuleName = collisionRuleName;

		/// <summary>
		/// The collision rule, or null when the project named none and every overlap is a collision.
		/// </summary>
		private Func<CollisionContext, bool>? _collisionRule;

		/// <inheritdoc />
		/// <remarks>
		/// Looks up the collision rule, which modules have registered by now. A rule that is named but missing, or registered
		/// with the wrong delegate type, throws, so the mistake shows at startup instead of every overlap quietly becoming a
		/// collision.
		/// </remarks>
		public void PostLoadInitialize()
		{
			if (this._collisionRuleName is null)
				return;

			this._collisionRule = this._functionService.GetFunction<Func<CollisionContext, bool>>(this._collisionRuleName);
		}

		/// <inheritdoc />
		public void GetCollisions(IAmACollisionArea subject, IReadOnlyList<IAmACollisionArea> others, List<CollisionContext> results)
		{
			ArgumentNullException.ThrowIfNull(subject);
			ArgumentNullException.ThrowIfNull(others);
			ArgumentNullException.ThrowIfNull(results);

			// Indexed rather than foreach, which would allocate an enumerator through the interface on every check.
			for (var i = 0; i < others.Count; i++)
				this.AddCollisions(subject, others[i], results);
		}

		/// <summary>
		/// Adds the collisions between each part of the subject and the other collision area.
		/// </summary>
		/// <param name="subject">The subject.</param>
		/// <param name="other">The other collision area.</param>
		/// <param name="results">The list the collisions are added to.</param>
		private void AddCollisions(IAmACollisionArea subject, IAmACollisionArea other, List<CollisionContext> results)
		{
			switch (subject)
			{
				case SimpleCollisionArea simpleSubject:

					this.AddCollisionsWithPart(simpleSubject, other, results);

					break;

				case CollisionAreaCollection subjectCollection:

					foreach (var subjectPart in subjectCollection.CollisionAreas)
						this.AddCollisionsWithPart(subjectPart, other, results);

					break;

				default:

					throw new NotSupportedException($"The collision area type {subject.GetType()} is not supported.");
			}
		}

		/// <summary>
		/// Adds the collisions between the part of the subject and each part of the other collision area.
		/// </summary>
		/// <param name="subjectArea">The part of the subject.</param>
		/// <param name="other">The other collision area.</param>
		/// <param name="results">The list the collisions are added to.</param>
		private void AddCollisionsWithPart(SimpleCollisionArea subjectArea, IAmACollisionArea other, List<CollisionContext> results)
		{
			switch (other)
			{
				case SimpleCollisionArea simpleOther:

					this.AddCollision(subjectArea, simpleOther, results);

					break;

				case CollisionAreaCollection otherCollection:

					foreach (var otherPart in otherCollection.CollisionAreas)
						this.AddCollision(subjectArea, otherPart, results);

					break;

				default:

					throw new NotSupportedException($"The collision area type {other.GetType()} is not supported.");
			}
		}

		/// <summary>
		/// Adds the collision between the two simple collision areas, if they overlap and the collision rule agrees.
		/// </summary>
		/// <param name="subjectArea">The part of the subject.</param>
		/// <param name="otherArea">The other simple collision area.</param>
		/// <param name="results">The list the collision is added to.</param>
		private void AddCollision(SimpleCollisionArea subjectArea, SimpleCollisionArea otherArea, List<CollisionContext> results)
		{
			if (true == ReferenceEquals(subjectArea, otherArea))
				return;

			var overlaps = AreaGeometry.Overlaps(subjectArea.Area.TopLeft, subjectArea.Area.Size, otherArea.Area.TopLeft, otherArea.Area.Size);

			if (false == overlaps)
				return;

			var context = new CollisionContext
			{
				SubjectArea = subjectArea,
				OtherArea = otherArea,
			};

			if ((this._collisionRule is not null) &&
				(false == this._collisionRule(context)))
				return;

			results.Add(context);
		}

		/// <inheritdoc />
		public IAmACollisionArea GetCollisionAreaFromModel(CollisionAreaBaseModel collisionAreaModel)
		{
			var result = this.GetCollisionAreaFromModel<IAmACollisionArea>(collisionAreaModel);

			return result;
		}

		/// <inheritdoc />
		public T GetCollisionAreaFromModel<T>(CollisionAreaBaseModel collisionAreaModel, Position? position = null) where T : IAmACollisionArea
		{
			switch (collisionAreaModel)
			{
				case SimpleCollisionAreaModel simpleCollisionAreaModel:

					var simpleCollisionArea = this.GetSimpleCollisionAreaFromModel(simpleCollisionAreaModel, position);

					if (simpleCollisionArea is T resultSimpleCollisionArea)
						return resultSimpleCollisionArea;

					break;

				case CollisionAreaCollectionModel collisionAreaCollectionModel:

					position ??= this._positionService.GetPositionFromModel(collisionAreaCollectionModel.Position);

					var partModels = collisionAreaCollectionModel.CollisionAreas ?? [];
					var parts = new SimpleCollisionArea[partModels.Length];

					for (var i = 0; i < parts.Length; i++)
						parts[i] = this.GetSimpleCollisionAreaFromModel(partModels[i], position);

					var collisionAreaCollection = new CollisionAreaCollection
					{
						Position = position,
						CollisionAreas = parts,
					};

					if (collisionAreaCollection is T resultCollisionAreaCollection)
						return resultCollisionAreaCollection;

					break;
			}

			throw new InvalidCastException($"Cannot cast the collision area model of type {collisionAreaModel.GetType()} to {typeof(T)}.");
		}

		/// <summary>
		/// Gets the simple collision area from the model.
		/// </summary>
		/// <param name="simpleCollisionAreaModel">The simple collision area model.</param>
		/// <param name="position">The position to use instead of the one in the model, if any.</param>
		/// <returns>The simple collision area.</returns>
		private SimpleCollisionArea GetSimpleCollisionAreaFromModel(SimpleCollisionAreaModel simpleCollisionAreaModel, Position? position)
		{
			var area = this._areaService.GetAreaFromModel<SimpleAreaBase>(simpleCollisionAreaModel.Area, position);
			var collisionType = this._modelProcessingService.InvokeModel<IAmACollisionType>(simpleCollisionAreaModel.CollisionType);
			var result = new SimpleCollisionArea
			{
				Area = area,
				CollisionType = collisionType,
			};

			return result;
		}
	}
}
