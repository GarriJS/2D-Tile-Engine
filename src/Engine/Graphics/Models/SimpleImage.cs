using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Enums;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents an image drawn from one texture region.
	/// </summary>
	public sealed class SimpleImage : IAmAImage
	{
		/// <inheritdoc />
		public required string TextureName { get; set; }

		/// <inheritdoc />
		public SubArea Dimensions { get => this.TextureRegion.DisplayArea; }

		/// <inheritdoc />
		public required Texture2D Texture { get; set; }

		/// <summary>
		/// Gets or sets the texture region.
		/// </summary>
		public required TextureRegion TextureRegion { get; set; }

		/// <inheritdoc />
		/// <remarks>An image whose region is simple keeps its texture box size, as that is the size it draws at.</remarks>
		public void SetDrawDimensions(SubArea dimensions)
		{
			if (TextureRegionMode.Simple == this.TextureRegion.TextureRegionMode)
				return;

			// Copied, so a caller that reuses or changes its object, such as an animation passing one to every frame, does not resize the image.
			var displayArea = new SubArea
			{
				Width = dimensions.Width,
				Height = dimensions.Height,
			};
			this.TextureRegion.DisplayArea = displayArea;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var drawCoordinates = coordinates + offset;
			var transform = DrawTransform.IDENTITY with
			{
				Tint = color,
			};
			this.Draw(gameTime, drawContext, drawCoordinates, transform);
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, DrawTransform transform)
		{
			var size = this.Dimensions.Size;

			if (true == transform.IsMoveOnly)
			{
				var topLeft = transform.GetTopLeft(coordinates, size);
				this.TextureRegion.Draw(drawContext, this.Texture, topLeft, transform.Tint);

				return;
			}

			this.TextureRegion.Draw(drawContext, this.Texture, Vector2.Zero, size, coordinates, transform);
		}

		/// <inheritdoc />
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
	}
}
