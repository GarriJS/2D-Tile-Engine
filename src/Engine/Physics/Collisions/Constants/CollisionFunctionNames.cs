namespace Engine.Physics.Collisions.Constants
{
	/// <summary>
	/// Contains the names of the functions the collision service looks up.
	/// </summary>
	public static class CollisionFunctionNames
	{
		/// <summary>
		/// Gets the name of the collision rule, a <c>Func&lt;CollisionContext, bool&gt;</c> that a module may register to decide
		/// if two overlapping collision areas collide.
		/// </summary>
		public static string CollisionRule { get; } = "COLLISION_RULE";
	}
}
