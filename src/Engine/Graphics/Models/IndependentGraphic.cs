using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents a graphic with its own position, so it can be drawn on its own.
	/// </summary>
	public sealed class IndependentGraphic : IHaveAGraphic, IAmDrawable, ICanBeSerialized<IndependentGraphicModel>
	{
		/// <inheritdoc />
		public required int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the position.
		/// </summary>
		public required Position Position { get; set; }

		/// <inheritdoc />
		public required IAmAGraphic Graphic { get; set; }

		/// <summary>
		/// Gets or sets how the graphic is drawn: rotated, scaled and flipped around an origin that sits at the position, and
		/// tinted. <see cref="DrawTransform.IDENTITY"/> draws it as it is, with its top left at the position.
		/// </summary>
		public required DrawTransform Transform { get; set; }

		/// <inheritdoc />
		/// <remarks>Draws nothing when the transformed graphic's bounds are outside the draw context's visible area.</remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			var size = this.Graphic.Dimensions.Size;
			var bounds = this.Transform.GetBounds(this.Position.Coordinates, size);

			if (false == drawContext.IsVisible(bounds))
				return;

			this.Graphic.Draw(gameTime, drawContext, this.Position.Coordinates, this.Transform);
		}

		/// <inheritdoc />
		public IndependentGraphicModel ToModel()
		{
			var positionModel = this.Position.ToModel();
			var graphicModel = this.Graphic.ToModel();
			var transformModel = this.Transform.ToModel();
			var result = new IndependentGraphicModel
			{
				DrawLayer = this.DrawLayer,
				Position = positionModel,
				Graphic = graphicModel,
				Transform = transformModel,
			};

			return result;
		}
	}
}
