using Engine.Physics.Positions.Models.Contracts;

namespace Engine.Physics.Collisions.Models.Contracts
{
	/// <summary>
	/// Represents something that has collision. Its collision area has no position of its own and is placed at this position,
	/// so the position is the one source of truth for where the collision is.
	/// </summary>
	public interface IHaveCollision : IHavePosition
	{
		/// <summary>
		/// Gets the collision area.
		/// </summary>
		public IAmACollisionArea CollisionArea { get; }
	}
}
