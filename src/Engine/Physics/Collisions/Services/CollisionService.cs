using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Areas;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Abstract;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Collisions.Services.Contracts;
using System;
using System.Collections.Generic;

namespace Engine.Physics.Collisions.Services
{
	/// <summary>
	/// Represents a collision service.
	/// </summary>
	/// <param name="functionService">The function service.</param>
	/// <param name="modelProcessingService">The model processing service.</param>
	/// <param name="collisionRuleName">The name the project registered its collision rule under, or null for no rule.</param>
	public sealed class CollisionService(IFunctionService functionService, IModelProcessingService modelProcessingService, string? collisionRuleName) : ICollisionService
	{
		private readonly IFunctionService _functionService = functionService;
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
		public void GetCollisions(IHaveCollision subject, IReadOnlyList<IHaveCollision> others, List<CollisionContext> results)
		{
			ArgumentNullException.ThrowIfNull(subject);
			ArgumentNullException.ThrowIfNull(others);
			ArgumentNullException.ThrowIfNull(results);

			// Indexed rather than foreach, which would allocate an enumerator through the interface on every check.
			for (var i = 0; i < others.Count; i++)
			{
				var other = others[i];

				// An owner never collides with itself; the parts of its collision cannot move apart anyway.
				if (true == ReferenceEquals(subject, other))
					continue;

				this.AddCollisions(subject, other, results);
			}
		}

		/// <summary>
		/// Adds the collisions between each simple collision area of the subject and the other owner.
		/// </summary>
		/// <param name="subject">The subject.</param>
		/// <param name="other">The other owner.</param>
		/// <param name="results">The list the collisions are added to.</param>
		private void AddCollisions(IHaveCollision subject, IHaveCollision other, List<CollisionContext> results)
		{
			switch (subject.CollisionArea)
			{
				case SimpleCollisionAreaBase subjectArea:

					this.AddCollisionsWithArea(subject, subjectArea, other, results);

					break;

				case CollisionAreaCollection subjectCollection:

					foreach (var subjectArea in subjectCollection.CollisionAreas)
						this.AddCollisionsWithArea(subject, subjectArea, other, results);

					break;

				default:

					throw new NotSupportedException($"The collision area type {subject.CollisionArea.GetType()} is not supported.");
			}
		}

		/// <summary>
		/// Adds the collisions between the subject's simple collision area and each simple collision area of the other owner.
		/// </summary>
		/// <param name="subject">The subject.</param>
		/// <param name="subjectArea">The subject's simple collision area.</param>
		/// <param name="other">The other owner.</param>
		/// <param name="results">The list the collisions are added to.</param>
		private void AddCollisionsWithArea(IHaveCollision subject, SimpleCollisionAreaBase subjectArea, IHaveCollision other, List<CollisionContext> results)
		{
			switch (other.CollisionArea)
			{
				case SimpleCollisionAreaBase otherArea:

					this.AddCollision(subject, subjectArea, other, otherArea, results);

					break;

				case CollisionAreaCollection otherCollection:

					foreach (var otherArea in otherCollection.CollisionAreas)
						this.AddCollision(subject, subjectArea, other, otherArea, results);

					break;

				default:

					throw new NotSupportedException($"The collision area type {other.CollisionArea.GetType()} is not supported.");
			}
		}

		/// <summary>
		/// Adds the collision between the two simple collision areas, each placed at its owner's position, if they overlap and
		/// the collision rule agrees.
		/// </summary>
		/// <param name="subject">The subject.</param>
		/// <param name="subjectArea">The subject's simple collision area.</param>
		/// <param name="other">The other owner.</param>
		/// <param name="otherArea">The other owner's simple collision area.</param>
		/// <param name="results">The list the collision is added to.</param>
		private void AddCollision(IHaveCollision subject, SimpleCollisionAreaBase subjectArea, IHaveCollision other, SimpleCollisionAreaBase otherArea, List<CollisionContext> results)
		{
			var subjectCoordinate = subjectArea.GetTopLeft(subject.Position.Coordinates);
			var otherCoordinate = otherArea.GetTopLeft(other.Position.Coordinates);
			var overlaps = AreaGeometry.Overlaps(subjectCoordinate, subjectArea.Size, otherCoordinate, otherArea.Size);

			if (false == overlaps)
				return;

			var context = new CollisionContext
			{
				Subject = subject,
				SubjectArea = subjectArea,
				SubjectCoordinate = subjectCoordinate,
				Other = other,
				OtherArea = otherArea,
				OtherCoordinate = otherCoordinate,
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
		public T GetCollisionAreaFromModel<T>(CollisionAreaBaseModel collisionAreaModel) where T : IAmACollisionArea
		{
			switch (collisionAreaModel)
			{
				case SimpleCollisionAreaBaseModel simpleCollisionAreaModel:

					var simpleCollisionArea = this.GetSimpleCollisionAreaFromModel(simpleCollisionAreaModel);

					if (simpleCollisionArea is T resultSimpleCollisionArea)
						return resultSimpleCollisionArea;

					break;

				case CollisionAreaCollectionModel collisionAreaCollectionModel:

					var partModels = collisionAreaCollectionModel.CollisionAreas ?? [];
					var parts = new SimpleCollisionAreaBase[partModels.Length];

					for (var i = 0; i < parts.Length; i++)
						parts[i] = this.GetSimpleCollisionAreaFromModel(partModels[i]);

					var collisionAreaCollection = new CollisionAreaCollection
					{
						CollisionAreas = parts,
					};

					if (collisionAreaCollection is T resultCollisionAreaCollection)
						return resultCollisionAreaCollection;

					break;
			}

			throw new InvalidCastException($"Cannot cast the collision area model of type {collisionAreaModel.GetType()} to {typeof(T)}.");
		}

		/// <summary>
		/// Gets the simple collision area from the model, whichever kind it is.
		/// </summary>
		/// <param name="simpleCollisionAreaModel">The simple collision area model.</param>
		/// <returns>The simple collision area.</returns>
		/// <exception cref="NotSupportedException">Thrown when the model is neither simple nor offset.</exception>
		private SimpleCollisionAreaBase GetSimpleCollisionAreaFromModel(SimpleCollisionAreaBaseModel simpleCollisionAreaModel)
		{
			var collisionType = this._modelProcessingService.InvokeModel<IAmACollisionType>(simpleCollisionAreaModel.CollisionType);

			switch (simpleCollisionAreaModel)
			{
				case OffsetCollisionAreaModel offsetCollisionAreaModel:

					var offsetCollisionArea = new OffsetCollisionArea
					{
						Width = offsetCollisionAreaModel.Width,
						Height = offsetCollisionAreaModel.Height,
						HorizontalOffset = offsetCollisionAreaModel.HorizontalOffset,
						VerticalOffset = offsetCollisionAreaModel.VerticalOffset,
						CollisionType = collisionType,
					};

					return offsetCollisionArea;

				case SimpleCollisionAreaModel:

					var simpleCollisionArea = new SimpleCollisionArea
					{
						Width = simpleCollisionAreaModel.Width,
						Height = simpleCollisionAreaModel.Height,
						CollisionType = collisionType,
					};

					return simpleCollisionArea;

				default:

					throw new NotSupportedException($"The simple collision area model type {simpleCollisionAreaModel.GetType()} is not supported.");
			}
		}
	}
}
