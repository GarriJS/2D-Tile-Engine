using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Physics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System.Linq;

namespace Engine.Physics.Models
{
	/// <summary>
	/// Represents a area collection
	/// </summary>
	public sealed class AreaCollection : IAmAArea, ICanBeSerialized<AreaCollectionModel>
	{
		/// <inheritdoc />
		public required float Width { get; set; }

		/// <inheritdoc />
		public required float Height { get; set; }

		/// <inheritdoc />
		public required Position Position { get; set; }

		/// <summary>
		/// Gets or sets the sub areas.
		/// </summary>
		public required OffsetSubArea[] SubAreas { get; set; }

		/// <inheritdoc />
		public bool Contains(Vector2 coordinate)
		{
			foreach (var area in this.SubAreas)
			{
				var truePosition = this.Position.Coordinates + new Vector2
				{
					X = area.HorizontalOffset,
					Y = area.VerticalOffset
				};

				if (truePosition.X <= coordinate.X &&
					truePosition.X + area.Width >= coordinate.X &&
					truePosition.Y <= coordinate.Y &&
					truePosition.Y + area.Height >= coordinate.Y)
					return true;
			}

			return false;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default)
		{
			foreach (var subArea in this.SubAreas)
				subArea.Draw(gameTime, drawContext, this.Position.Coordinates, color, offset);
		}

		/// <inheritdoc />
		public AreaCollectionModel ToModel()
		{
			var positionModel = this.Position.ToModel();
			var offsetSubAreaModels = this.SubAreas.Select(e => e.ToModel())
												   .ToArray();
			var result = new AreaCollectionModel
			{
				Width = this.Width,
				Height = this.Height,
				Position = positionModel,
				SubAreas = offsetSubAreaModels
			};

			return result;
		}
	}
}
