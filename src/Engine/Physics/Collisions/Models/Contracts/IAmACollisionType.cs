using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics.Abstract;

namespace Engine.Physics.Collisions.Models.Contracts
{
	/// <summary>
	/// Represents what kind of thing a collision area is. Projects implement it with whatever their collision rule needs, such
	/// as flags, and the engine hands it to that rule without looking inside it.
	/// </summary>
	/// <remarks>
	/// To be saved and loaded, an implementation needs a disk model derived from <see cref="CollisionTypeBaseModel"/> and a
	/// model processor that turns that model back into the collision type.
	/// </remarks>
	public interface IAmACollisionType : ICanBeSerialized<CollisionTypeBaseModel>
	{
	}
}
