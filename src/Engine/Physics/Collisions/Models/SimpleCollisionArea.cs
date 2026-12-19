using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Physics.Collisions.Models.Abstract;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents a collision area placed exactly at the location it is given.
	/// </summary>
	public sealed class SimpleCollisionArea : SimpleCollisionAreaBase, ICanBeSerialized<SimpleCollisionAreaModel>
	{
		/// <inheritdoc />
		public override Vector2 GetTopLeft(Vector2 location)
		{
			return location;
		}

		/// <inheritdoc />
		public override SimpleCollisionAreaModel ToModel()
		{
			var collisionTypeModel = this.CollisionType.ToModel();
			var result = new SimpleCollisionAreaModel
			{
				Width = this.Width,
				Height = this.Height,
				CollisionType = collisionTypeModel,
			};

			return result;
		}
	}
}
