using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models.SubAreas.Abstract;
using Engine.Physics.Collisions.Models.Contracts;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents a part of a <see cref="CollisionAreaCollection"/>: a shape with no position of its own and a collision type.
	/// The collection places it at its position, so the part cannot drift from it.
	/// </summary>
	/// <remarks>
	/// Because it has no position, one part can be shared by many collections, such as every enemy of the same kind using the
	/// same feet box.
	/// </remarks>
	public sealed class SubCollisionArea : ICanBeSerialized<SubCollisionAreaModel>
	{
		/// <summary>
		/// Gets or sets the shape, placed relative to the position of the collection that holds the part.
		/// </summary>
		public required SubAreaBase SubArea { get; set; }

		/// <summary>
		/// Gets or sets the collision type.
		/// </summary>
		public required IAmACollisionType CollisionType { get; set; }

		/// <inheritdoc />
		public SubCollisionAreaModel ToModel()
		{
			var subAreaModel = this.SubArea.ToModel();
			var collisionTypeModel = this.CollisionType.ToModel();
			var result = new SubCollisionAreaModel
			{
				SubArea = subAreaModel,
				CollisionType = collisionTypeModel,
			};

			return result;
		}
	}
}
