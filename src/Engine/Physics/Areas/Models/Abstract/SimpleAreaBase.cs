using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Physics.Abstract;
using Engine.Monogame;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.Abstract
{
	/// <summary>
	/// Represents an area with one rectangle, placed by its top left corner. Measuring, testing and outlining all follow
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
		public Rectangle Bounds { get => this.TopLeft.ToPixelRectangle(this.Size); }

		/// <inheritdoc />
		public bool Contains(Vector2 coordinate)
		{
			var result = AreaGeometry.Contains(this.TopLeft, this.Size, coordinate);

			return result;
		}

		/// <inheritdoc />
		public void DrawOutline(GameTime gameTime, DrawContext drawContext, Color color)
		{
			AreaGeometry.DrawOutline(drawContext, this.TopLeft, this.Size, color);
		}

		/// <inheritdoc />
		public abstract SimpleAreaBaseModel ToModel();
	}
}
