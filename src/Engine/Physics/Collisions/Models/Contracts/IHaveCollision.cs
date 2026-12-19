using Engine.Physics.Positions.Models.Contracts;

namespace Engine.Physics.Collisions.Models.Contracts
{
	/// <summary>
	/// Represents something that has a collision area.
	/// </summary>
	public interface IHaveCollision : IHavePosition
	{
		/// <summary>
		/// Gets the collision area.
		/// </summary>
		public IAmACollisionArea CollisionArea { get; }
	}
}
