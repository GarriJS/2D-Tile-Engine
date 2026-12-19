using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System;
using System.Linq;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents a collision area made of simple collision areas, each with its own shape and collision type.
	/// </summary>
	/// <remarks>
	/// The parts are expected to share the collection's position and be placed with offsets from it, like the sub areas of an
	/// <see cref="Areas.Models.AreaCollection"/>, so moving the position moves them all. Collections loaded from a model are
	/// built that way.
	/// </remarks>
	public sealed class CollisionAreaCollection : IAmACollisionArea, ICanBeSerialized<CollisionAreaCollectionModel>
	{
		/// <inheritdoc />
		/// <remarks>It reaches from the position to the furthest right edge of the parts, so it follows them as they change.</remarks>
		public float Width { get => this.GetFurthestRightEdge(); }

		/// <inheritdoc />
		/// <remarks>It reaches from the position to the furthest bottom edge of the parts, so it follows them as they change.</remarks>
		public float Height { get => this.GetFurthestBottomEdge(); }

		/// <inheritdoc />
		/// <remarks>
		/// It can only be given when the area is built, so an area sharing its owner's position stays tied to it. Move the area by
		/// changing the position's coordinates.
		/// </remarks>
		public required Position Position { get; init; }

		/// <summary>
		/// Gets or sets the parts.
		/// </summary>
		public required SimpleCollisionArea[] CollisionAreas { get; set; }

		/// <inheritdoc />
		public bool Contains(Vector2 coordinate)
		{
			foreach (var collisionArea in this.CollisionAreas)
				if (true == collisionArea.Contains(coordinate))
					return true;

			return false;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default)
		{
			foreach (var collisionArea in this.CollisionAreas)
				collisionArea.Draw(gameTime, drawContext, color, offset);
		}

		/// <summary>
		/// Gets the furthest right edge of the parts, measured from the position.
		/// </summary>
		/// <returns>The edge, or 0 when there are no parts.</returns>
		private float GetFurthestRightEdge()
		{
			var result = 0f;

			foreach (var collisionArea in this.CollisionAreas)
				result = Math.Max(result, collisionArea.Area.TopLeft.X - this.Position.X + collisionArea.Width);

			return result;
		}

		/// <summary>
		/// Gets the furthest bottom edge of the parts, measured from the position.
		/// </summary>
		/// <returns>The edge, or 0 when there are no parts.</returns>
		private float GetFurthestBottomEdge()
		{
			var result = 0f;

			foreach (var collisionArea in this.CollisionAreas)
				result = Math.Max(result, collisionArea.Area.TopLeft.Y - this.Position.Y + collisionArea.Height);

			return result;
		}

		/// <inheritdoc />
		public CollisionAreaCollectionModel ToModel()
		{
			var positionModel = this.Position.ToModel();
			var collisionAreaModels = this.CollisionAreas.Select(e => e.ToModel())
														 .ToArray();
			var result = new CollisionAreaCollectionModel
			{
				Position = positionModel,
				CollisionAreas = collisionAreaModels,
			};

			return result;
		}
	}
}
