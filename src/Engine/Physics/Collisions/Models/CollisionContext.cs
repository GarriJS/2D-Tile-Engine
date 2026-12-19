using Engine.Physics.Collisions.Models.Abstract;
using Engine.Physics.Collisions.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents two overlapping simple collision areas, given to the project's collision rule to decide if they collide, and
	/// returned for each collision so the project can react to it.
	/// </summary>
	/// <remarks>
	/// Each side gives the owner, the simple collision area that overlapped (its collision type and size), and where that area
	/// was in the world. Unlike other models it is a struct with init-only properties, because one is made for every
	/// overlapping pair.
	/// </remarks>
	public readonly struct CollisionContext
	{
		/// <summary>
		/// Gets the subject, the owner whose collision is checked.
		/// </summary>
		public required IHaveCollision Subject { get; init; }

		/// <summary>
		/// Gets the subject's simple collision area that overlapped, which gives its collision type and size.
		/// </summary>
		public required SimpleCollisionAreaBase SubjectArea { get; init; }

		/// <summary>
		/// Gets the top left corner of the subject's overlapping area, in the world.
		/// </summary>
		public required Vector2 SubjectCoordinate { get; init; }

		/// <summary>
		/// Gets the other owner.
		/// </summary>
		public required IHaveCollision Other { get; init; }

		/// <summary>
		/// Gets the other owner's simple collision area that overlapped, which gives its collision type and size.
		/// </summary>
		public required SimpleCollisionAreaBase OtherArea { get; init; }

		/// <summary>
		/// Gets the top left corner of the other owner's overlapping area, in the world.
		/// </summary>
		public required Vector2 OtherCoordinate { get; init; }
	}
}
