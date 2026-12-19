using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Areas;
using Engine.Physics.Areas.Models.Abstract;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Models.SubAreas.Abstract;
using Engine.Physics.Areas.Services.Contracts;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Collisions.Services.Contracts;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services.Contracts;
using Microsoft.Xna.Framework;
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
			{
				var other = others[i];

				// A collision area never collides with itself; the parts of one collection cannot move apart anyway.
				if (true == ReferenceEquals(subject, other))
					continue;

				this.AddCollisions(subject, other, results);
			}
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

					var simpleSubjectPart = GetPart(simpleSubject);
					this.AddCollisionsWithPart(subject, simpleSubjectPart, other, results);

					break;

				case CollisionAreaCollection subjectCollection:

					foreach (var subCollisionArea in subjectCollection.CollisionAreas)
					{
						var subjectPart = GetPart(subjectCollection, subCollisionArea);
						this.AddCollisionsWithPart(subject, subjectPart, other, results);
					}

					break;

				default:

					throw new NotSupportedException($"The collision area type {subject.GetType()} is not supported.");
			}
		}

		/// <summary>
		/// Adds the collisions between the part of the subject and each part of the other collision area.
		/// </summary>
		/// <param name="subject">The subject.</param>
		/// <param name="subjectPart">The part of the subject.</param>
		/// <param name="other">The other collision area.</param>
		/// <param name="results">The list the collisions are added to.</param>
		private void AddCollisionsWithPart(IAmACollisionArea subject, PlacedPart subjectPart, IAmACollisionArea other, List<CollisionContext> results)
		{
			switch (other)
			{
				case SimpleCollisionArea simpleOther:

					var simpleOtherPart = GetPart(simpleOther);
					this.AddCollision(subject, subjectPart, other, simpleOtherPart, results);

					break;

				case CollisionAreaCollection otherCollection:

					foreach (var subCollisionArea in otherCollection.CollisionAreas)
					{
						var otherPart = GetPart(otherCollection, subCollisionArea);
						this.AddCollision(subject, subjectPart, other, otherPart, results);
					}

					break;

				default:

					throw new NotSupportedException($"The collision area type {other.GetType()} is not supported.");
			}
		}

		/// <summary>
		/// Adds the collision between the two parts, if they overlap and the collision rule agrees.
		/// </summary>
		/// <param name="subject">The subject.</param>
		/// <param name="subjectPart">The part of the subject.</param>
		/// <param name="other">The other collision area.</param>
		/// <param name="otherPart">The part of the other collision area.</param>
		/// <param name="results">The list the collision is added to.</param>
		private void AddCollision(IAmACollisionArea subject, PlacedPart subjectPart, IAmACollisionArea other, PlacedPart otherPart, List<CollisionContext> results)
		{
			var overlaps = AreaGeometry.Overlaps(subjectPart.Coordinate, subjectPart.Size, otherPart.Coordinate, otherPart.Size);

			if (false == overlaps)
				return;

			// The sizes are only made once the parts are known to overlap, which few pairs do.
			var subjectSize = new SubArea
			{
				Width = subjectPart.Size.X,
				Height = subjectPart.Size.Y,
			};
			var otherSize = new SubArea
			{
				Width = otherPart.Size.X,
				Height = otherPart.Size.Y,
			};
			var context = new CollisionContext
			{
				Subject = subject,
				SubjectType = subjectPart.CollisionType,
				SubjectCoordinate = subjectPart.Coordinate,
				SubjectSize = subjectSize,
				Other = other,
				OtherType = otherPart.CollisionType,
				OtherCoordinate = otherPart.Coordinate,
				OtherSize = otherSize,
			};

			if ((this._collisionRule is not null) &&
				(false == this._collisionRule(context)))
				return;

			results.Add(context);
		}

		/// <summary>
		/// Gets the simple collision area as a part placed in the world.
		/// </summary>
		/// <param name="simpleCollisionArea">The simple collision area.</param>
		/// <returns>The placed part.</returns>
		private static PlacedPart GetPart(SimpleCollisionArea simpleCollisionArea)
		{
			var result = new PlacedPart
			{
				CollisionType = simpleCollisionArea.CollisionType,
				Coordinate = simpleCollisionArea.Area.TopLeft,
				Size = simpleCollisionArea.Area.Size,
			};

			return result;
		}

		/// <summary>
		/// Gets the part of the collection as a part placed in the world, at the collection's position.
		/// </summary>
		/// <param name="collisionAreaCollection">The collection.</param>
		/// <param name="subCollisionArea">The part.</param>
		/// <returns>The placed part.</returns>
		private static PlacedPart GetPart(CollisionAreaCollection collisionAreaCollection, SubCollisionArea subCollisionArea)
		{
			var coordinate = subCollisionArea.SubArea.GetTopLeft(collisionAreaCollection.Position.Coordinates);
			var result = new PlacedPart
			{
				CollisionType = subCollisionArea.CollisionType,
				Coordinate = coordinate,
				Size = subCollisionArea.SubArea.Size,
			};

			return result;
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
					var parts = new SubCollisionArea[partModels.Length];

					for (var i = 0; i < parts.Length; i++)
						parts[i] = this.GetSubCollisionAreaFromModel(partModels[i]);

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

		/// <inheritdoc />
		public SubCollisionArea GetSubCollisionAreaFromModel(SubCollisionAreaModel subCollisionAreaModel)
		{
			var subArea = this._areaService.GetSubAreaFromModel<SubAreaBase>(subCollisionAreaModel.SubArea);
			var collisionType = this._modelProcessingService.InvokeModel<IAmACollisionType>(subCollisionAreaModel.CollisionType);
			var result = new SubCollisionArea
			{
				SubArea = subArea,
				CollisionType = collisionType,
			};

			return result;
		}

		/// <summary>
		/// Represents one part of a collision area placed in the world: a whole simple collision area, or one part of a collection
		/// at the collection's position.
		/// </summary>
		private readonly struct PlacedPart
		{
			/// <summary>
			/// Gets the collision type.
			/// </summary>
			public required IAmACollisionType CollisionType { get; init; }

			/// <summary>
			/// Gets the top left corner, in the world.
			/// </summary>
			public required Vector2 Coordinate { get; init; }

			/// <summary>
			/// Gets the width and height.
			/// </summary>
			public required Vector2 Size { get; init; }
		}
	}
}
