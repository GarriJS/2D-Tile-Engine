using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Monogame;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models
{
	/// <summary>
	/// Represents an area drawn and tested at an offset from its position.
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

		/// <inheritdoc />
		/// <remarks>The corner is moved by the offsets from the position.</remarks>
		public override Vector2 TopLeft { get => this.OffsetPosition; }

		/// <inheritdoc />
		public override Rectangle Bounds
		{
			get => new()
			{
				X = (int)(this.Position.X + this.HorizontalOffset),
				Y = (int)(this.Position.Y + this.VerticalOffset),
				Width = (int)this.Width,
				Height = (int)this.Height,
			};
		}

		/// <inheritdoc />
		/// <remarks>The area is moved by its offsets from its position.</remarks>
		public override bool Contains(Vector2 coordinate)
		{
			var result = SubArea.AreaContains(this.OffsetPosition, this.Size, coordinate);

			return result;
		}

		/// <inheritdoc />
		/// <remarks>The area is moved by its offsets from its position.</remarks>
		public override void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default)
		{
			var thisRectangle = new Rectangle
			{
				X = (int)(this.Position.X + this.HorizontalOffset + offset.X),
				Y = (int)(this.Position.Y + this.VerticalOffset + offset.Y),
				Width = (int)this.Width,
				Height = (int)this.Height
			};
			var sideRectangles = thisRectangle.GetEdgeRectangles(1);

			foreach (var sideRectangle in sideRectangles)
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <inheritdoc />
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
