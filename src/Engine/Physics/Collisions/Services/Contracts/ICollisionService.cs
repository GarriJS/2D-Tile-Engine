using Engine.Core.Contracts;
using Engine.Core.Settings.Models;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Contracts;
using System;
using System.Collections.Generic;

namespace Engine.Physics.Collisions.Services.Contracts
{
	/// <summary>
	/// Represents a collision service, which finds the collisions between things that have collision.
	/// </summary>
	/// <remarks>
	/// A collision is found in two passes. The engine first checks whether two simple collision areas, each placed at its
	/// owner's position, overlap. It then asks the collision rule, the <see cref="Func{CollisionContext, Boolean}"/> a module
	/// registers under the name given in <see cref="EngineSettings.CollisionRuleName"/>, whether that overlap is a collision.
	/// Without a rule, every overlap is. The engine only reports collisions; what happens because of one is up to the project.
	/// </remarks>
	public interface ICollisionService : IPrepare
	{
		/// <summary>
		/// Gets the collisions between the subject and the other owners, and adds them to the results. Each of the
		/// <see cref="IAmACollisionArea.SimpleCollisionAreas"/> of a collision area is checked on its own. An owner is never
		/// checked against itself, so the subject may be among the others, and the parts of one owner's collision are never
		/// checked against each other.
		/// </summary>
		/// <remarks>
		/// The engine does no searching of its own: every other owner is checked, so callers pass only the ones near the
		/// subject. The results are not cleared, so collisions from several calls can be gathered in one list.
		/// </remarks>
		/// <param name="subject">The subject.</param>
		/// <param name="others">The other owners.</param>
		/// <param name="results">The list the collisions are added to.</param>
		public void GetCollisions(IHaveCollision subject, IReadOnlyList<IHaveCollision> others, List<CollisionContext> results);

		/// <summary>
		/// Gets the collision area from the model.
		/// </summary>
		/// <param name="collisionAreaModel">The collision area model.</param>
		/// <returns>The collision area.</returns>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of collision area model the service builds, a simple collision area in it has no
		/// collision type name, or a collection has a missing collision area.
		/// </exception>
		public IAmACollisionArea GetCollisionAreaFromModel(CollisionAreaBaseModel collisionAreaModel);

		/// <summary>
		/// Gets the collision area from the model.
		/// </summary>
		/// <typeparam name="T">The type of collision area.</typeparam>
		/// <param name="collisionAreaModel">The collision area model.</param>
		/// <returns>The collision area.</returns>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of collision area model the service builds, a simple collision area in it has no
		/// collision type name, or a collection has a missing collision area.
		/// </exception>
		/// <exception cref="InvalidCastException">Thrown when the model does not make a collision area of the type.</exception>
		public T GetCollisionAreaFromModel<T>(CollisionAreaBaseModel collisionAreaModel) where T : IAmACollisionArea;
	}
}
