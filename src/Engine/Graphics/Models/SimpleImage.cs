using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents a simple image.
	/// </summary>
	public sealed class SimpleImage : IAmAImage
	{
		/// <summary>
		/// Gets or sets the texture name.
		/// </summary>
		public required string TextureName { get; set; }

		/// <summary>
		/// Gets the dimensions.
		/// </summary>
		public SubArea Dimensions { get => this.TextureRegion.DisplayArea; }

		/// <summary>
		/// Gets or sets the texture.
		/// </summary>
		public required Texture2D Texture { get; set; }

		/// <summary>
		/// Gets or sets the texture region.
		/// </summary>
		public required TextureRegion TextureRegion { get; set; }

		/// <summary>
		/// Sets the draw dimensions.
		/// </summary>
		/// <param name="dimensions">The dimensions.</param>
		public void SetDrawDimensions(SubArea dimensions)
		{
			this.TextureRegion.DisplayArea = dimensions;
		}

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var drawCoordinates = coordinates + offset;
			this.TextureRegion.Draw(drawContext.DrawingService, this.Texture, drawCoordinates);
		}

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
		public GraphicBaseModel ToModel()
		{
			var textureRegionModel = this.TextureRegion.ToModel();
			var result = new SimpleImageModel
			{
				TextureName = this.TextureName,
				TextureRegion = textureRegionModel
			};

			return result;
		}

		/// <summary>
		/// Disposes of the draw data texture.
		/// </summary>
		public void Dispose()
		{
			this.Texture?.Dispose();
		}
	}
}
