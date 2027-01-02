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
	/// was in the world. The overlap itself is described too, with where it is and the shortest move out of it, so a project can
	/// resolve collisions its own way; the engine never moves anything. Unlike other models it is a struct with init-only
	/// properties, because one is made for every overlapping pair.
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

		/// <summary>
		/// Gets the top left corner of the box where the two areas overlap, in the world.
		/// </summary>
		public required Vector2 IntersectionCoordinate { get; init; }

		/// <summary>
		/// Gets the width of the box where the two areas overlap, which is how deep they overlap horizontally.
		/// </summary>
		public required float IntersectionWidth { get; init; }

		/// <summary>
		/// Gets the height of the box where the two areas overlap, which is how deep they overlap vertically.
		/// </summary>
		public required float IntersectionHeight { get; init; }

		/// <summary>
		/// Gets the shortest move that takes the subject's area out of the other's: along whichever axis they overlap less, away
		/// from the other area's center, such as (-6, 0) for a subject 6 pixels into a wall on its right. Overlaps equal on both
		/// axes move along the horizontal one. It is only a suggestion: the project decides whether and how to move anything.
		/// </summary>
		public required Vector2 Separation { get; init; }
	}
}
