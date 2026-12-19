namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents two overlapping simple collision areas, given to the project's collision rule to decide if they collide.
	/// </summary>
	/// <remarks>
	/// Unlike other models it is a struct with init-only properties, because one is made for every overlapping pair on every
	/// check and a class would allocate each time.
	/// </remarks>
	public readonly struct CollisionContext
	{
		/// <summary>
		/// Gets the part of the subject that overlaps.
		/// </summary>
		public required SimpleCollisionArea SubjectArea { get; init; }

		/// <summary>
		/// Gets the other collision area that overlaps the subject.
		/// </summary>
		public required SimpleCollisionArea OtherArea { get; init; }
	}
}
