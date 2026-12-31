using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Positions.Models;

namespace EngineTests.Physics.Collisions
{
	/// <summary>
	/// Represents something with a position and a collision area.
	/// </summary>
	public sealed class TestOwner : IHaveCollision
	{
		public required Position Position { get; init; }

		public required IAmACollisionArea CollisionArea { get; init; }
	}
}
