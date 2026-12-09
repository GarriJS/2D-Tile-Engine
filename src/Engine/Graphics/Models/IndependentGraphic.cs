using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents a independent graphic.
	/// </summary>
	sealed public class IndependentGraphic : IHaveAGraphic, IAmDrawable, ICanBeSerialized<IndependentGraphicModel>
	{
		/// <summary>
		/// Gets or sets the draw layer.
		/// </summary>
		required public int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the position.
		/// </summary>
		required public Position Position { get; set; }

		/// <summary>
		/// Gets the graphic.
		/// </summary>
		required public IAmAGraphic Graphic { get; set; }

		/// <summary>
		/// Draws the drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			this.Graphic.Draw(gameTime, drawContext, this.Position.Coordinates, Color.White);
		}

		/// <summary>
		/// Disposes of the draw data texture.
		/// </summary>
		public void Dispose()
		{
			this.Graphic?.Dispose();
		}

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
		public IndependentGraphicModel ToModel()
		{ 
			var positionModel = this.Position.ToModel();
			var graphicModel = this.Graphic.ToModel();
			var result = new IndependentGraphicModel
			{
				Position = positionModel,
				Graphic = graphicModel
			};

			return result;
		}
	}
}
