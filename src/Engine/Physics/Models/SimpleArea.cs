using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Monogame;
using Engine.Physics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System.Linq;

namespace Engine.Physics.Models
{
	/// <summary>
	/// Represents a simple area.
	/// </summary>
	public class SimpleArea : IAmAArea, ICanBeSerialized<AreaModel>
	{
		/// <inheritdoc />
		public required float Width { get; set; }

		/// <inheritdoc />
		public required float Height { get; set; }

		/// <inheritdoc />
		public required Position Position { get; set; }

		/// <inheritdoc />
		public Vector2 ToVectorDimensions { get => new() { X = this.Width, Y = this.Height }; }

		/// <inheritdoc />
		public virtual Rectangle ToRectangle { get => new() { X = (int)this.Position.X, Y = (int)this.Position.Y, Width = (int)this.Width, Height = (int)this.Height }; }

		/// <inheritdoc />
		public SubArea ToSubArea { get => new() { Width = this.Width, Height = this.Height }; }

		/// <inheritdoc />
		public virtual bool Contains(Vector2 coordinate)
		{
			var result = this.Position.X <= coordinate.X &&
						 this.Position.X + this.Width >= coordinate.X &&
						 this.Position.Y <= coordinate.Y &&
						 this.Position.Y + this.Height >= coordinate.Y;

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
			var sideRectangles = thisRectangle.GetEdgeRectangles(1)
											  .ToArray();

			foreach (var sideRectangle in sideRectangles ?? [])
				drawContext.DrawingService.DrawRectangle(sideRectangle, color);
		}

		/// <inheritdoc />
		public virtual AreaModel ToModel()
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
