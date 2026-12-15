using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Monogame;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System.Linq;

namespace Engine.Physics.Models.SubAreas
{
	/// <summary>
	/// Represents a sub area.
	/// </summary>
	public class SubArea : ICanBeSerialized<SubAreaModel>
	{
		/// <summary>
		/// Gets or sets the width.
		/// </summary>
		public float Width;

		/// <summary>
		/// Gets or set the height.
		/// </summary>
		public float Height;

		/// <summary>
		/// Gets the sub area as a vector.
		/// </summary>
		public Vector2 ToVector => new() { X = this.Width, Y = this.Height };

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		public virtual void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var thisRectangle = new Rectangle
			{
				X = (int)(coordinates.X + offset.X),
				Y = (int)(coordinates.Y + offset.Y),
				Width = (int)this.Width,
				Height = (int)this.Height
			};
			var sideRectangles = thisRectangle.GetEdgeRectangles(1)
											  .ToArray();

			foreach (var sideRectangle in sideRectangles ?? [])
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <summary>
		/// Converts the sub area to a rectangle.
		/// </summary>
		/// <param name="location">The location of the rectangle.</param>
		/// <returns>The rectangle.</returns>
		public virtual Rectangle ToRectangle(Vector2? location)
		{
			location ??= default;
			var result = new Rectangle
			{
				X = (int)location.Value.X,
				Y = (int)location.Value.Y,
				Width = (int)this.Width,
				Height = (int)this.Height
			};

			return result;
		}

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
		public virtual SubAreaModel ToModel()
		{
			var result = new SubAreaModel
			{
				Width = this.Width,
				Height = this.Height
			};

			return result;
		}

		/// <summary>
		/// The offset sub area as a string.
		/// </summary>
		/// <returns>The offset sub area as a string.</returns>
		public override string ToString()
		{
			var result = "{Width:" + this.Width + " Height:" + this.Height + "}";

			return result;
		}
	}
}
