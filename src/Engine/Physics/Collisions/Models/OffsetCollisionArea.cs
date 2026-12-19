using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Physics.Collisions.Models.Abstract;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents a collision area placed at an offset from the location it is given, such as a feet box near the bottom of a
	/// sprite.
	/// </summary>
	public sealed class OffsetCollisionArea : SimpleCollisionAreaBase, ICanBeSerialized<OffsetCollisionAreaModel>
	{
		/// <summary>
		/// Gets or sets the horizontal offset.
		/// </summary>
		public required float HorizontalOffset { get; set; }

		/// <summary>
		/// Gets or sets the vertical offset.
		/// </summary>
		public required float VerticalOffset { get; set; }

		/// <inheritdoc />
		/// <remarks>The corner is moved by the offsets from the location.</remarks>
		public override Vector2 GetTopLeft(Vector2 location)
		{
			var result = new Vector2
			{
				X = location.X + this.HorizontalOffset,
				Y = location.Y + this.VerticalOffset,
			};

			return result;
		}

		/// <inheritdoc />
		public override OffsetCollisionAreaModel ToModel()
		{
			var collisionTypeModel = this.CollisionType.ToModel();
			var result = new OffsetCollisionAreaModel
			{
				Width = this.Width,
				Height = this.Height,
				HorizontalOffset = this.HorizontalOffset,
				VerticalOffset = this.VerticalOffset,
				CollisionType = collisionTypeModel,
			};

			return result;
		}
	}
}
