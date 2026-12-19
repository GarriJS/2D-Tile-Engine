using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Collisions.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents two overlapping parts of collision areas, given to the project's collision rule to decide if they collide,
	/// and returned for each collision so the project can react to it.
	/// </summary>
	/// <remarks>
	/// A part is a whole <see cref="SimpleCollisionArea"/> or one part of a <see cref="CollisionAreaCollection"/>. Each side
	/// gives the part's collision type and where it is in the world, so neither the rule nor the reaction needs to know which.
	/// Unlike other models it is a struct with init-only properties, because one is made for every overlapping pair.
	/// </remarks>
	public readonly struct CollisionContext
	{
		/// <summary>
		/// Gets the subject, the whole collision area the overlapping part belongs to.
		/// </summary>
		public required IAmACollisionArea Subject { get; init; }

		/// <summary>
		/// Gets the collision type of the subject's overlapping part.
		/// </summary>
		public required IAmACollisionType SubjectType { get; init; }

		/// <summary>
		/// Gets the top left corner of the subject's overlapping part, in the world.
		/// </summary>
		public required Vector2 SubjectCoordinate { get; init; }

		/// <summary>
		/// Gets the width and height of the subject's overlapping part. It is a copy, made for this context.
		/// </summary>
		public required SubArea SubjectSize { get; init; }

		/// <summary>
		/// Gets the other collision area the overlapping part belongs to.
		/// </summary>
		public required IAmACollisionArea Other { get; init; }

		/// <summary>
		/// Gets the collision type of the other overlapping part.
		/// </summary>
		public required IAmACollisionType OtherType { get; init; }

		/// <summary>
		/// Gets the top left corner of the other overlapping part, in the world.
		/// </summary>
		public required Vector2 OtherCoordinate { get; init; }

		/// <summary>
		/// Gets the width and height of the other overlapping part. It is a copy, made for this context.
		/// </summary>
		public required SubArea OtherSize { get; init; }
	}
}
