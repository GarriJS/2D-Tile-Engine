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
		/// <summary>
		/// Gets the width.
		/// </summary>
		public required float Width { get; set; }

		/// <summary>
		/// Gets the height.
		/// </summary>
		public required float Height { get; set; }

		/// <summary>
		/// Gets or sets the position.
		/// </summary>
		public required Position Position { get; set; }

		/// <summary>
		/// Gets or sets the sub areas.
		/// </summary>
		public required OffsetSubArea[] SubAreas { get; set; }

		/// <summary>
		/// Determines if a the area contains the coordinate.
		/// </summary>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>A value indicating whether the area contains the coordinate.</returns>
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

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default)
		{
			foreach (var subArea in this.SubAreas)
				subArea.Draw(gameTime, drawContext, this.Position.Coordinates, color, offset);
		}

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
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
