using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models.Abstract;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models
{
	/// <summary>
	/// Represents a simple area placed at an offset from its position, so it can share a position with other areas and still
	/// sit somewhere else.
	/// </summary>
	public sealed class OffsetArea : SimpleAreaBase, ICanBeSerialized<OffsetAreaModel>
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
