using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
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
		/// It reaches from <see cref="TopLeft"/> to the furthest right edge of the sub areas, so it covers sub areas left of the
		/// position too, and follows them as they change.
		/// </remarks>
		public float Width { get => this.GetFurthestRightEdge() - this.GetFurthestLeftEdge(); }

		/// <inheritdoc />
		/// <remarks>
		/// It reaches from <see cref="TopLeft"/> to the furthest bottom edge of the sub areas, so it covers sub areas above the
		/// position too, and follows them as they change.
		/// </remarks>
		public float Height { get => this.GetFurthestBottomEdge() - this.GetFurthestTopEdge(); }

		/// <summary>
		/// Gets the top left corner of the box around the position and every sub area. It is the position unless a sub area has
		/// a negative offset, without cutting it to whole pixels like <see cref="Bounds"/>.
		/// </summary>
		public Vector2 TopLeft
		{
			get => new()
			{
				X = this.Position.X + this.GetFurthestLeftEdge(),
				Y = this.Position.Y + this.GetFurthestTopEdge(),
			};
		}

		/// <inheritdoc />
		/// <remarks>It starts at <see cref="TopLeft"/>, so it covers sub areas left of or above the position.</remarks>
		public Rectangle Bounds
		{
			get
			{
				var size = new Vector2
				{
					X = this.Width,
					Y = this.Height,
				};
				var result = AreaGeometry.ToRectangle(this.TopLeft, size);

				return result;
			}
		}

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
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			foreach (var subArea in this.SubAreas)
				subArea.Draw(gameTime, drawContext, this.Position.Coordinates, this.OutlineColor);
		}

		/// <inheritdoc />
		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			foreach (var subArea in this.SubAreas)
				subArea.DrawDebug(gameTime, drawContext, this.Position.Coordinates, this.OutlineColor);
		}

		/// <summary>
		/// Gets the furthest left edge of the sub areas, measured from the position.
		/// </summary>
		/// <returns>The edge, or 0 when no sub area reaches left of the position.</returns>
		private float GetFurthestLeftEdge()
		{
			var result = 0f;

			foreach (var subArea in this.SubAreas)
				result = Math.Min(result, subArea.HorizontalOffset);

			return result;
		}

		/// <summary>
		/// Gets the furthest top edge of the sub areas, measured from the position.
		/// </summary>
		/// <returns>The edge, or 0 when no sub area reaches above the position.</returns>
		private float GetFurthestTopEdge()
		{
			var result = 0f;

			foreach (var subArea in this.SubAreas)
				result = Math.Min(result, subArea.VerticalOffset);

			return result;
		}

		/// <summary>
		/// Gets the furthest right edge of the sub areas, measured from the position.
		/// </summary>
		/// <returns>The edge, or 0 when no sub area reaches right of the position.</returns>
		private float GetFurthestRightEdge()
		{
			var result = 0f;

			foreach (var subArea in this.SubAreas)
				result = Math.Max(result, subArea.HorizontalOffset + subArea.Width);

			return result;
		}

		/// <summary>
		/// Gets the furthest bottom edge of the sub areas, measured from the position.
		/// </summary>
		/// <returns>The edge, or 0 when no sub area reaches below the position.</returns>
		private float GetFurthestBottomEdge()
		{
			var result = 0f;

			foreach (var subArea in this.SubAreas)
				result = Math.Max(result, subArea.VerticalOffset + subArea.Height);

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
