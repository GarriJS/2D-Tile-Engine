using Engine.Debugging.Models.Contracts;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Collisions.Models.Contracts
{
	/// <summary>
	/// Represents a collision area: one or more shapes with collision types and no position of their own, placed at the
	/// position of the <see cref="IHaveCollision"/> that holds it, like a sub area is placed by its owner.
	/// </summary>
	/// <remarks>
	/// Because only the owner has a position, its collision always moves with it, and one collision area can be shared by many
	/// owners, such as every enemy of the same kind. Like a sub area, it is drawn as an outline placed at the coordinates it is
	/// given, every frame as a sub drawable or only in debug mode as a debug sub drawable.
	/// </remarks>
	public interface IAmACollisionArea : IAmSubDrawable, IAmDebugSubDrawable
	{
		/// <summary>
		/// Determines if the collision area, placed at the location, contains the coordinate. The left and top edges are inside
		/// and the right and bottom edges are not.
		/// </summary>
		/// <param name="location">The location the collision area is placed at, usually its owner's position.</param>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the collision area contains the coordinate.</returns>
		public bool Contains(Vector2 location, Vector2 coordinate);
	}
}
