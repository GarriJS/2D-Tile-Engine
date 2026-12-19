using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.SubAreas
{
	/// <summary>
	/// Represents a sub area placed at an offset from the location it is given.
	/// </summary>
	public sealed class OffsetSubArea : SubArea, ICanBeSerialized<OffsetSubAreaModel>
	{
		/// <summary>
		/// Gets or sets the horizontal offset.
		/// </summary>
		public float HorizontalOffset { get; set; }

		/// <summary>
		/// Gets or sets the vertical offset.
		/// </summary>
		public float VerticalOffset { get; set; }

		/// <summary>
		/// Draws the outline of the sub area, moved by its own offsets.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		public override void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var subAreaOffset = new Vector2
			{
				X = offset.X + this.HorizontalOffset,
				Y = offset.Y + this.VerticalOffset
			};
			base.Draw(gameTime, drawContext, coordinates, color, subAreaOffset);
		}

		/// <inheritdoc />
		/// <remarks>The sub area is moved by its own offsets from the location.</remarks>
		public override bool Contains(Vector2 location, Vector2 coordinate)
		{
			var topLeft = new Vector2
			{
				X = location.X + this.HorizontalOffset,
				Y = location.Y + this.VerticalOffset,
			};
			var result = AreaContains(topLeft, this.Size, coordinate);

			return result;
		}

		/// <summary>
		/// Converts the offset sub area to a rectangle.
		/// </summary>
		/// <param name="location">The location of the rectangle.</param>
		/// <returns>The rectangle.</returns>
		public override Rectangle ToRectangle(Vector2? location)
		{
			location ??= default;

			var result = new Rectangle
			{
				X = (int)(location.Value.X + this.HorizontalOffset),
				Y = (int)(location.Value.Y + this.VerticalOffset),
				Width = (int)this.Width,
				Height = (int)this.Height
			};

			return result;
		}

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
		public override OffsetSubAreaModel ToModel()
		{
			var result = new OffsetSubAreaModel
			{
				Width = this.Width,
				Height = this.Height,
				HorizontalOffset = this.HorizontalOffset,
				VerticalOffset = this.VerticalOffset
			};

			return result;
		}

		/// <summary>
		/// The offset sub area as a string.
		/// </summary>
		/// <returns>The offset sub area as a string.</returns>
		public override string ToString()
		{
			return "{Width:" + this.Width + " Height:" + this.Height + "HorizontalOffset:" + this.HorizontalOffset + "VerticalOffset:" + this.VerticalOffset + "}";
		}
	}
}
