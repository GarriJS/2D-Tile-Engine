using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Monogame;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System.Linq;

namespace Engine.Physics.Models
{
	/// <summary>
	/// Represents a offset area.
	/// </summary>
	public sealed class OffsetArea : SimpleArea, ICanBeSerialized<OffsetAreaModel>
	{
		/// <summary>
		/// Gets the offset position.
		/// </summary>
		public Vector2 OffsetPosition
		{
			get => new()
			{
				X = this.Position.X + this.HorizontalOffset,
				Y = this.Position.Y + this.VerticalOffset
			};
		}

		/// <summary>
		/// Gets or sets the vertical offset.
		/// </summary>
		public required float VerticalOffset { get; set; }

		/// <summary>
		/// Gets or sets the horizontal offset.
		/// </summary>
		public required float HorizontalOffset { get; set; }

		/// <summary>
		/// The area to a rectangle.
		/// </summary>
		public override Rectangle ToRectangle { get => new() { X = (int)(this.Position.X + this.HorizontalOffset), Y = (int)(this.Position.Y + this.VerticalOffset), Width = (int)this.Width, Height = (int)this.Height }; }

		/// <summary>
		/// Determines if a the area contains the coordinate.
		/// </summary>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the area contains the coordinate.</returns>
		public override bool Contains(Vector2 coordinate)
		{
			var result = this.Position.X + this.HorizontalOffset <= coordinate.X &&
						 this.Position.X + this.HorizontalOffset + this.Width >= coordinate.X &&
						 this.Position.Y + this.VerticalOffset <= coordinate.Y &&
						 this.Position.Y + this.VerticalOffset + this.Height >= coordinate.Y;

			return result;
		}

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		public override void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default)
		{
			var thisRectangle = new Rectangle
			{
				X = (int)(this.Position.X + this.HorizontalOffset + offset.X),
				Y = (int)(this.Position.Y + this.VerticalOffset + offset.Y),
				Width = (int)this.Width,
				Height = (int)this.Height
			};
			var sideRectangles = thisRectangle.GetEdgeRectangles(1)
											  .ToArray();

			foreach (var sideRectangle in sideRectangles ?? [])
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
		public override OffsetAreaModel ToModel()
		{
			var positionModel = this.Position.ToModel();
			var result = new OffsetAreaModel
			{
				Width = this.Width,
				Height = this.Height,
				Position = positionModel,
				HorizontalOffset = this.HorizontalOffset,
				VerticalOffset = this.VerticalOffset
			};

			return result;
		}
	}
}
