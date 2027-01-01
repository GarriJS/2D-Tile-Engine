using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Physics;
using Engine.Monogame;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System;
using System.Linq;

namespace Engine.Physics.Areas.Models
{
	/// <summary>
	/// Represents an area made of sub areas, each placed at its own offset from the collection's position.
	/// </summary>
	public sealed class AreaCollection : IAmAArea, ICanBeSerialized<AreaCollectionModel>
	{
		/// <inheritdoc />
		/// <remarks>
		/// It reaches from the furthest left edge of the sub areas to the furthest right edge, and follows them as they change. It
		/// is 0 when there are no sub areas.
		/// </remarks>
		public float Width
		{
			get
			{
				var edges = this.GetEdges();

				return edges.Right - edges.Left;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// It reaches from the furthest top edge of the sub areas to the furthest bottom edge, and follows them as they change. It
		/// is 0 when there are no sub areas.
		/// </remarks>
		public float Height
		{
			get
			{
				var edges = this.GetEdges();

				return edges.Bottom - edges.Top;
			}
		}

		/// <summary>
		/// Gets the top left corner of the box around the sub areas, without cutting it to whole pixels like <see cref="Bounds"/>.
		/// The position itself is only inside the box when a sub area covers it, and the corner is the position when there are
		/// no sub areas.
		/// </summary>
		public Vector2 TopLeft
		{
			get
			{
				var edges = this.GetEdges();
				var result = new Vector2
				{
					X = this.Position.X + edges.Left,
					Y = this.Position.Y + edges.Top,
				};

				return result;
			}
		}

		/// <inheritdoc />
		/// <remarks>It is the box around the sub areas, starting at <see cref="TopLeft"/>.</remarks>
		public Rectangle Bounds
		{
			get
			{
				var edges = this.GetEdges();
				var topLeft = new Vector2
				{
					X = this.Position.X + edges.Left,
					Y = this.Position.Y + edges.Top,
				};
				var size = new Vector2
				{
					X = edges.Right - edges.Left,
					Y = edges.Bottom - edges.Top,
				};
				var result = topLeft.ToPixelRectangle(size);

				return result;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// It can only be given when the area is built, so an area sharing its owner's position stays tied to it. Move the area by
		/// changing the position's coordinates.
		/// </remarks>
		public required Position Position { get; init; }

		/// <summary>
		/// Gets or sets the sub areas.
		/// </summary>
		public required OffsetSubArea[] SubAreas { get; set; }

		/// <inheritdoc />
		public bool Contains(Vector2 coordinate)
		{
			foreach (var area in this.SubAreas)
				if (true == area.Contains(this.Position.Coordinates, coordinate))
					return true;

			return false;
		}

		/// <inheritdoc />
		/// <remarks>Outlines each sub area on its own, not the box around them.</remarks>
		public void DrawOutline(GameTime gameTime, DrawContext drawContext, Color color)
		{
			foreach (var subArea in this.SubAreas)
				subArea.Draw(gameTime, drawContext, this.Position.Coordinates, color);
		}

		/// <summary>
		/// Gets the furthest edges of the sub areas in each direction, measured from the position.
		/// </summary>
		/// <returns>The edges, or all 0 when there are no sub areas.</returns>
		private (float Left, float Top, float Right, float Bottom) GetEdges()
		{
			var result = (Left: 0f, Top: 0f, Right: 0f, Bottom: 0f);

			if (0 == this.SubAreas.Length)
				return result;

			// Start from the first sub area, not 0, so the position only counts when a sub area covers it.
			var firstSubArea = this.SubAreas[0];
			result.Left = firstSubArea.HorizontalOffset;
			result.Top = firstSubArea.VerticalOffset;
			result.Right = firstSubArea.HorizontalOffset + firstSubArea.Width;
			result.Bottom = firstSubArea.VerticalOffset + firstSubArea.Height;

			foreach (var subArea in this.SubAreas)
			{
				result.Left = Math.Min(result.Left, subArea.HorizontalOffset);
				result.Top = Math.Min(result.Top, subArea.VerticalOffset);
				result.Right = Math.Max(result.Right, subArea.HorizontalOffset + subArea.Width);
				result.Bottom = Math.Max(result.Bottom, subArea.VerticalOffset + subArea.Height);
			}

			return result;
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
