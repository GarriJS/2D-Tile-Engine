using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models.Abstract;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models
{
	/// <summary>
	/// Represents a rectangle whose top left corner is its position. Use <see cref="OffsetArea"/> when the rectangle should sit
	/// away from the position it shares with its owner.
	/// </summary>
	public sealed class SimpleArea : SimpleAreaBase, ICanBeSerialized<SimpleAreaModel>
	{
		/// <inheritdoc />
		public override Vector2 TopLeft { get => this.Position.Coordinates; }

		/// <inheritdoc />
		public override SimpleAreaModel ToModel()
		{
			var positionModel = this.Position.ToModel();
			var result = new SimpleAreaModel
			{
				Width = this.Width,
				Height = this.Height,
				Position = positionModel
			};

			return result;
		}
	}
}
