using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Collisions.Models.Abstract;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Engine.Physics.Collisions.Models
{
	/// <summary>
	/// Represents a collision area made of several simple collision areas, each with its own shape and collision type, all
	/// placed at the same location.
	/// </summary>
	public sealed class CollisionAreaCollection : IAmACollisionArea, ICanBeSerialized<CollisionAreaCollectionModel>
	{
		/// <summary>
		/// Gets or sets the parts.
		/// </summary>
		public required SimpleCollisionAreaBase[] CollisionAreas { get; set; }

		/// <inheritdoc />
		/// <remarks>Holds the parts.</remarks>
		public IReadOnlyList<SimpleCollisionAreaBase> SimpleCollisionAreas { get => this.CollisionAreas; }

		/// <inheritdoc />
		public bool Contains(Vector2 location, Vector2 coordinate)
		{
			foreach (var collisionArea in this.CollisionAreas)
				if (true == collisionArea.Contains(location, coordinate))
					return true;

			return false;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			foreach (var collisionArea in this.CollisionAreas)
				collisionArea.Draw(gameTime, drawContext, coordinates, color, offset);
		}

		/// <inheritdoc />
		public void DrawDebug(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			foreach (var collisionArea in this.CollisionAreas)
				collisionArea.DrawDebug(gameTime, drawContext, coordinates, color, offset);
		}

		/// <inheritdoc />
		public CollisionAreaCollectionModel ToModel()
		{
			var collisionAreaModels = this.CollisionAreas.Select(e => e.ToModel())
														 .ToArray();
			var result = new CollisionAreaCollectionModel
			{
				CollisionAreas = collisionAreaModels,
			};

			return result;
		}
	}
}
