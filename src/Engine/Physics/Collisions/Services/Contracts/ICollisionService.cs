using Engine.Core.Contracts;
using Engine.Core.Settings.Models;
using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Positions.Models;
using System;
using System.Collections.Generic;

namespace Engine.Physics.Collisions.Services.Contracts
{
	/// <summary>
	/// Represents a collision service, which finds the collisions between collision areas.
	/// </summary>
	/// <remarks>
	/// A collision is found in two passes. The engine first checks whether two simple collision areas overlap. It then asks
	/// the collision rule, the <see cref="Func{CollisionContext, Boolean}"/> a module registers under the name given in
	/// <see cref="EngineSettings.CollisionRuleName"/>, whether that overlap is a collision. Without a rule, every overlap is.
	/// The engine only reports collisions; what happens because of one is up to the project.
	/// </remarks>
	public interface ICollisionService : IPostLoadInitialize
	{
		/// <summary>
		/// Gets the collisions between the subject and the other collision areas, and adds them to the results. Each part of a
		/// collection is checked on its own. A collision area is never checked against itself, so the subject may be among the
		/// others, and the parts of one collection are never checked against each other.
		/// </summary>
		/// <remarks>
		/// The engine does no searching of its own: every other collision area is checked, so callers pass only the ones near
		/// the subject. The results are not cleared, so collisions from several calls can be gathered in one list.
		/// </remarks>
		/// <param name="subject">The subject.</param>
		/// <param name="others">The other collision areas.</param>
		/// <param name="results">The list the collisions are added to.</param>
		/// <exception cref="NotSupportedException">Thrown when a collision area is neither simple nor a collection.</exception>
		public void GetCollisions(IAmACollisionArea subject, IReadOnlyList<IAmACollisionArea> others, List<CollisionContext> results);

		/// <summary>
		/// Gets the collision area from the model.
		/// </summary>
		/// <param name="collisionAreaModel">The collision area model.</param>
		/// <returns>The collision area.</returns>
		public IAmACollisionArea GetCollisionAreaFromModel(CollisionAreaBaseModel collisionAreaModel);

		/// <summary>
		/// Gets the collision area from the model. The parts of a collection all share the collection's position.
		/// </summary>
		/// <typeparam name="T">The type of collision area.</typeparam>
		/// <param name="collisionAreaModel">The collision area model.</param>
		/// <param name="position">The position to use instead of the one in the model, if any.</param>
		/// <returns>The collision area.</returns>
		/// <exception cref="InvalidCastException">Thrown when the model does not make a collision area of the type.</exception>
		public T GetCollisionAreaFromModel<T>(CollisionAreaBaseModel collisionAreaModel, Position? position = null) where T : IAmACollisionArea;

		/// <summary>
		/// Gets the part of a collision area collection from the model.
		/// </summary>
		/// <param name="subCollisionAreaModel">The sub collision area model.</param>
		/// <returns>The sub collision area.</returns>
		public SubCollisionArea GetSubCollisionAreaFromModel(SubCollisionAreaModel subCollisionAreaModel);
	}
}
