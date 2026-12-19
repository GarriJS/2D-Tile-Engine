using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics.Abstract;
using Engine.Monogame;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.Abstract
{
	/// <summary>
	/// Represents an area with one rectangle, placed by its top left corner. Measuring, testing and drawing all follow
	/// <see cref="TopLeft"/>, so each kind of simple area only decides where that corner is and how it is saved.
	/// </summary>
	public abstract class SimpleAreaBase : IAmAArea, ICanBeSerialized<SimpleAreaBaseModel>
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
		public abstract Vector2 TopLeft { get; }

		/// <inheritdoc />
		public Rectangle Bounds
		{
			get => new()
			{
				X = (int)this.TopLeft.X,
				Y = (int)this.TopLeft.Y,
				Width = (int)this.Width,
				Height = (int)this.Height,
			};
		}

		/// <inheritdoc />
		public bool Contains(Vector2 coordinate)
		{
			var result = SubArea.AreaContains(this.TopLeft, this.Size, coordinate);

			return result;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Color color, Vector2 offset = default)
		{
			var topLeft = this.TopLeft;
			var thisRectangle = new Rectangle
			{
				X = (int)(topLeft.X + offset.X),
				Y = (int)(topLeft.Y + offset.Y),
				Width = (int)this.Width,
				Height = (int)this.Height
			};
			var sideRectangles = thisRectangle.GetEdgeRectangles(1);

			foreach (var sideRectangle in sideRectangles)
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <inheritdoc />
		public abstract SimpleAreaBaseModel ToModel();
	}
}
