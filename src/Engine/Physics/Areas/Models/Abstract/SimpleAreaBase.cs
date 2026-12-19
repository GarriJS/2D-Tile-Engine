using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics.Abstract;
using Engine.Monogame;
using Engine.Physics.Areas.Models.Contracts;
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
		/// <remarks>
		/// It can only be given when the area is built, so an area sharing its owner's position stays tied to it. Move the area by
		/// changing the position's coordinates.
		/// </remarks>
		public required Position Position { get; init; }

		/// <inheritdoc />
		public int DrawLayer { get; set; }

		/// <inheritdoc />
		public Color OutlineColor { get; set; } = Color.White;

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
			var result = AreaGeometry.Contains(this.TopLeft, this.Size, coordinate);

			return result;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			this.DrawOutline(drawContext);
		}

		/// <inheritdoc />
		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			this.DrawOutline(drawContext);
		}

		/// <summary>
		/// Draws a one pixel wide outline of the area in the outline color.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		private void DrawOutline(DrawContext drawContext)
		{
			var thisRectangle = this.Bounds;
			var sideRectangles = thisRectangle.GetEdgeRectangles(1);

			foreach (var sideRectangle in sideRectangles)
				drawContext.DrawingService.DrawRectangle(sideRectangle, this.OutlineColor);
		}

		/// <inheritdoc />
		public abstract SimpleAreaBaseModel ToModel();
	}
}
