using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Collisions.Models.Contracts;

namespace EngineTests.Physics.Collisions
{
	/// <summary>
	/// Represents a collision type known only by its name.
	/// </summary>
	public sealed class TestCollisionType : IAmACollisionType
	{
		public required string Name { get; set; }

		public CollisionTypeBaseModel ToModel()
		{
			var result = new TestCollisionTypeModel { Name = this.Name };

			return result;
		}
	}
}
