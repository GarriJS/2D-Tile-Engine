using Engine.Physics.Areas.Models.Contracts;

namespace Engine.Physics.Collisions.Models.Contracts
{
	/// <summary>
	/// Represents an area in the game world that takes part in collisions.
	/// </summary>
	/// <remarks>
	/// It is an area so it can be measured, tested and drawn like one, but it is kept apart from <see cref="IHaveArea"/>, the
	/// area that is drawn and pointed at with the cursor. The two often differ, such as a tall sprite that only collides at its
	/// base.
	/// </remarks>
	public interface IAmACollisionArea : IAmAArea
	{
	}
}
