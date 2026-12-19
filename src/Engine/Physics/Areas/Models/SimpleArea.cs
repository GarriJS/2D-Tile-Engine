using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Monogame;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models
{
	/// <summary>
	/// Represents a simple area.
	/// </summary>
	public class SimpleArea : IAmAArea, ICanBeSerialized<SimpleAreaBaseModel>
	{
		/// <inheritdoc />
		public required float Width { get; set; }

		/// <inheritdoc />
		public required float Height { get; set; }

		/// <inheritdoc />
		public required Position Position { get; set; }

		/// <inheritdoc />
		public Vector2 Size
		{
			get => new()
			{
				X = this.Width,
				Y = this.Height,
			};
		}

		/// <summary>
		/// Gets the top left corner, without cutting it to whole pixels like <see cref="Bounds"/>.
		/// </summary>
		public virtual Vector2 TopLeft { get => this.Position.Coordinates; }

		/// <inheritdoc />
		public virtual Rectangle Bounds
		{
			get => new()
			{
				X = (int)this.Position.X,
				Y = (int)this.Position.Y,
				Width = (int)this.Width,
				Height = (int)this.Height,
			};
		}

		/// <inheritdoc />
		public virtual bool Contains(Vector2 coordinate)
		{
			var result = SubArea.AreaContains(this.Position.Coordinates, this.Size, coordinate);

			return result;
		}

		/// <inheritdoc />
		public virtual void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default)
		{
			var thisRectangle = new Rectangle
			{
				X = (int)(this.Position.X + offset.X),
				Y = (int)(this.Position.Y + offset.Y),
				Width = (int)this.Width,
				Height = (int)this.Height
			};
			var sideRectangles = thisRectangle.GetEdgeRectangles(1);

			foreach (var sideRectangle in sideRectangles)
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <inheritdoc />
		public virtual SimpleAreaBaseModel ToModel()
		{
			var positionModel = this.Position.ToModel();
			var result = new AreaModel
			{
				Width = this.Width,
				Height = this.Height,
				Position = positionModel
			};

			return result;
		}
	}
}
