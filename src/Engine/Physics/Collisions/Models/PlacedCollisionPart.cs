using Engine.Physics.Collisions.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents one part of a collision area placed in the world while collisions are checked: a whole
	/// <see cref="SimpleCollisionArea"/>, or one <see cref="SubCollisionArea"/> at its collection's position.
	/// </summary>
	/// <remarks>
	/// Unlike other models it is a struct with init-only properties, because one is made for every part of every pair checked
	/// and a class would allocate each time. It only lives inside the collision service, so its size can be the
	/// <see cref="Vector2"/> the overlap test takes.
	/// </remarks>
	internal readonly struct PlacedCollisionPart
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
