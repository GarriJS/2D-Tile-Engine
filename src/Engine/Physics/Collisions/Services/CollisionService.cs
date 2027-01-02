using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Services.Contracts;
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
	/// Finds overlapping collision areas and passes each overlap through the project's collision rule, looked up by name at
	/// start-up.
	/// </summary>
	/// <param name="functionService">The function service.</param>
	/// <param name="loggingService">The logging service, which explains why a model could not be built.</param>
	/// <param name="collisionRuleName">The name the project registered its collision rule under, or null for no rule.</param>
	public sealed class CollisionService(IFunctionService functionService, ILoggingService loggingService, string? collisionRuleName) : ICollisionService
	{
		private readonly IFunctionService _functionService = functionService;
		private readonly ILoggingService _loggingService = loggingService;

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
		public void Prepare()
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
		/// Adds the collisions between each simple collision area of the subject and each simple collision area of the other
		/// owner.
		/// </summary>
		/// <param name="subject">The subject.</param>
		/// <param name="other">The other owner.</param>
		/// <param name="results">The list the collisions are added to.</param>
		private void AddCollisions(IHaveCollision subject, IHaveCollision other, List<CollisionContext> results)
		{
			var subjectAreas = subject.CollisionArea.SimpleCollisionAreas;
			var otherAreas = other.CollisionArea.SimpleCollisionAreas;

			// Indexed for the same reason as in GetCollisions.
			for (var i = 0; i < subjectAreas.Count; i++)
				for (var j = 0; j < otherAreas.Count; j++)
					this.AddCollision(subject, subjectAreas[i], other, otherAreas[j], results);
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

			var (intersectionCoordinate, intersectionSize) = AreaGeometry.GetIntersection(subjectCoordinate, subjectArea.Size, otherCoordinate, otherArea.Size);
			var separation = AreaGeometry.GetSeparation(subjectCoordinate, subjectArea.Size, otherCoordinate, otherArea.Size, intersectionSize);
			var context = new CollisionContext
			{
				Subject = subject,
				SubjectArea = subjectArea,
				SubjectCoordinate = subjectCoordinate,
				Other = other,
				OtherArea = otherArea,
				OtherCoordinate = otherCoordinate,
				IntersectionCoordinate = intersectionCoordinate,
				IntersectionWidth = intersectionSize.X,
				IntersectionHeight = intersectionSize.Y,
				Separation = separation,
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
			ArgumentNullException.ThrowIfNull(collisionAreaModel);

			IAmACollisionArea collisionArea = collisionAreaModel switch
			{
				SimpleCollisionAreaBaseModel simpleCollisionAreaModel => this.GetSimpleCollisionAreaFromModel(simpleCollisionAreaModel),
				CollisionAreaCollectionModel collisionAreaCollectionModel => this.GetCollisionAreaCollectionFromModel(collisionAreaCollectionModel),
				_ => throw this._loggingService.LogAsError(nameof(CollisionService), new ArgumentException($"No collision area can be built from a {collisionAreaModel.GetType().Name}. The collision service builds collision areas from a {nameof(SimpleCollisionAreaBaseModel)} or a {nameof(CollisionAreaCollectionModel)}.", nameof(collisionAreaModel))),
			};

			if (collisionArea is not T result)
				throw this._loggingService.LogAsError(nameof(CollisionService), new InvalidCastException($"A {collisionAreaModel.GetType().Name} builds a {collisionArea.GetType().Name}, which is not the {typeof(T).Name} asked for."));

			return result;
		}

		/// <summary>
		/// Gets a collision area collection from its model.
		/// </summary>
		/// <param name="collisionAreaCollectionModel">The collision area collection model.</param>
		/// <returns>The collision area collection.</returns>
		private CollisionAreaCollection GetCollisionAreaCollectionFromModel(CollisionAreaCollectionModel collisionAreaCollectionModel)
		{
			var partModels = collisionAreaCollectionModel.CollisionAreas ?? [];
			var parts = new SimpleCollisionAreaBase[partModels.Length];

			for (var i = 0; i < parts.Length; i++)
			{
				var partModel = partModels[i];

				if (partModel is null)
					throw this._loggingService.LogAsError(nameof(CollisionService), new ArgumentException("Collision area collection has a missing collision area.", nameof(collisionAreaCollectionModel)));

				parts[i] = this.GetSimpleCollisionAreaFromModel(partModel);
			}

			var result = new CollisionAreaCollection
			{
				CollisionAreas = parts,
			};

			return result;
		}

		/// <summary>
		/// Gets the simple collision area from the model, whichever kind it is.
		/// </summary>
		/// <param name="simpleCollisionAreaModel">The simple collision area model.</param>
		/// <returns>The simple collision area.</returns>
		/// <exception cref="ArgumentException">Thrown when the model has no collision type name, or is neither simple nor offset.</exception>
		private SimpleCollisionAreaBase GetSimpleCollisionAreaFromModel(SimpleCollisionAreaBaseModel simpleCollisionAreaModel)
		{
			// A blank name would build a collision type that no project rule can match, so the area would quietly never count.
			if (true == string.IsNullOrWhiteSpace(simpleCollisionAreaModel.CollisionType))
				throw this._loggingService.LogAsError(nameof(CollisionService), new ArgumentException($"A {simpleCollisionAreaModel.GetType().Name} does not have a collision type.", nameof(simpleCollisionAreaModel)));

			var collisionType = new CollisionType
			{
				Name = simpleCollisionAreaModel.CollisionType,
			};
			SimpleCollisionAreaBase result = simpleCollisionAreaModel switch
			{
				OffsetCollisionAreaModel offsetCollisionAreaModel => new OffsetCollisionArea
				{
					Width = offsetCollisionAreaModel.Width,
					Height = offsetCollisionAreaModel.Height,
					HorizontalOffset = offsetCollisionAreaModel.HorizontalOffset,
					VerticalOffset = offsetCollisionAreaModel.VerticalOffset,
					CollisionType = collisionType,
				},
				SimpleCollisionAreaModel => new SimpleCollisionArea
				{
					Width = simpleCollisionAreaModel.Width,
					Height = simpleCollisionAreaModel.Height,
					CollisionType = collisionType,
				},
				_ => throw this._loggingService.LogAsError(nameof(CollisionService), new ArgumentException($"No simple collision area can be built from a {simpleCollisionAreaModel.GetType().Name}. The collision service builds simple collision areas from a {nameof(SimpleCollisionAreaModel)} or an {nameof(OffsetCollisionAreaModel)}.", nameof(simpleCollisionAreaModel))),
			};

			return result;
		}
	}
}
