using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Models.Abstract;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents a collision area with one shape and one collision type.
	/// </summary>
	public sealed class SimpleCollisionArea : IAmACollisionArea, ICanBeSerialized<SimpleCollisionAreaModel>
	{
		/// <summary>
		/// Gets or sets the area that gives the collision area its shape and position. It is a <see cref="SimpleArea"/> or an
		/// <see cref="OffsetArea"/>, never an <see cref="AreaCollection"/>; a <see cref="CollisionAreaCollection"/> is used for
		/// several shapes, so each shape keeps its own collision type.
		/// </summary>
		public required SimpleAreaBase Area { get; set; }

		/// <summary>
		/// Gets or sets the collision type.
		/// </summary>
		public required IAmACollisionType CollisionType { get; set; }

		/// <inheritdoc />
		public float Width { get => this.Area.Width; }

		/// <inheritdoc />
		public float Height { get => this.Area.Height; }

		/// <inheritdoc />
		public Position Position { get => this.Area.Position; }

		/// <inheritdoc />
		public Rectangle Bounds { get => this.Area.Bounds; }

		/// <inheritdoc />
		public bool Contains(Vector2 coordinate)
		{
			var result = this.Area.Contains(coordinate);

			return result;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default)
		{
			this.Area.Draw(gameTime, drawContext, color, offset);
		}

		/// <inheritdoc />
		public SimpleCollisionAreaModel ToModel()
		{
			var areaModel = this.Area.ToModel();
			var collisionTypeModel = this.CollisionType.ToModel();
			var result = new SimpleCollisionAreaModel
			{
				Area = areaModel,
				CollisionType = collisionTypeModel,
			};

			return result;
		}
	}
}
