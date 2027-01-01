using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models.SubAreas.Abstract;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.SubAreas
{
	/// <summary>
	/// Represents a sub area placed at an offset from the location it is given.
	/// </summary>
	public sealed class OffsetSubArea : SubAreaBase, ICanBeSerialized<OffsetSubAreaModel>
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
		/// Gets the width, height and offsets as text, for debugging.
		/// </summary>
		/// <returns>The offset sub area as text.</returns>
		public override string ToString()
		{
			var result = "{Width:" + this.Width + " Height:" + this.Height + " HorizontalOffset:" + this.HorizontalOffset + " VerticalOffset:" + this.VerticalOffset + "}";

			return result;
		}
	}
}
