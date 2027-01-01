using Engine.Core.Types.Models;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents what kind of thing a collision area is, such as "solid" or "water". The engine hands it to the project's
	/// collision rule without looking at it, and the rule compares it against the project's shared instances.
	/// </summary>
	public sealed record CollisionType : NamedType;
}
