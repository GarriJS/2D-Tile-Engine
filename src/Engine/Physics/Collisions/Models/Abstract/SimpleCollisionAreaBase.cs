using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics.Abstract;
using Engine.Monogame;
using Engine.Physics.Areas;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Collisions.Models.Abstract
{
	/// <summary>
	/// Represents a collision area with one rectangle and one collision type. Testing and drawing follow
	/// <see cref="GetTopLeft"/>, so each kind only decides where it sits relative to the location it is placed at and how it is
	/// saved, like <see cref="Areas.Models.SubAreas.Abstract.SubAreaBase"/>.
	/// </summary>
	public abstract class SimpleCollisionAreaBase : IAmACollisionArea, ICanBeSerialized<SimpleCollisionAreaBaseModel>
	{
		/// <summary>
		/// Gets or sets the width.
		/// </summary>
		public required float Width { get; set; }

		/// <summary>
		/// Gets or sets the height.
		/// </summary>
		public required float Height { get; set; }

		/// <summary>
		/// Gets or sets the collision type.
		/// </summary>
		public required IAmACollisionType CollisionType { get; set; }

		/// <summary>
		/// Gets the width and height as a vector.
		/// </summary>
		public Vector2 Size
		{
			get => new()
			{
				X = this.Width,
				Y = this.Height,
			};
		}

		/// <summary>
		/// Gets the top left corner of the collision area when it is placed at the location.
		/// </summary>
		/// <param name="location">The location the collision area is placed at, usually its owner's position.</param>
		/// <returns>The top left corner.</returns>
		public abstract Vector2 GetTopLeft(Vector2 location);

		/// <inheritdoc />
		public bool Contains(Vector2 location, Vector2 coordinate)
		{
			var topLeft = this.GetTopLeft(location);
			var result = AreaGeometry.Contains(topLeft, this.Size, coordinate);

			return result;
		}

		/// <inheritdoc />
		/// <remarks>Draws a one pixel wide outline of the collision area, placed at the coordinates moved by the offset.</remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			this.DrawOutline(drawContext, coordinates + offset, color);
		}

		/// <inheritdoc />
		/// <remarks>Draws a one pixel wide outline of the collision area, placed at the coordinates moved by the offset.</remarks>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			this.DrawOutline(drawContext, coordinates + offset, color);
		}

		/// <summary>
		/// Draws a one pixel wide outline of the collision area, placed at the location.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="location">The location the collision area is placed at.</param>
		/// <param name="color">The color.</param>
		private void DrawOutline(DrawContext drawContext, Vector2 location, Color color)
		{
			var topLeft = this.GetTopLeft(location);
			var thisRectangle = new Rectangle
			{
				X = (int)topLeft.X,
				Y = (int)topLeft.Y,
				Width = (int)this.Width,
				Height = (int)this.Height
			};
			var sideRectangles = thisRectangle.GetEdgeRectangles(1);

			foreach (var sideRectangle in sideRectangles)
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <inheritdoc />
		public abstract SimpleCollisionAreaBaseModel ToModel();
	}
}
