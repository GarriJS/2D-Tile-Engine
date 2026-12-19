using Engine.Core.Files.Models.Contract;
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

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			this.Graphic.Draw(gameTime, drawContext, this.Position.Coordinates, Color.White);
		}

		/// <inheritdoc />
		public IndependentGraphicModel ToModel()
		{
			var positionModel = this.Position.ToModel();
			var graphicModel = this.Graphic.ToModel();
			var result = new IndependentGraphicModel
			{
				DrawLayer = this.DrawLayer,
				Position = positionModel,
				Graphic = graphicModel
			};

			return result;
		}
	}
}
