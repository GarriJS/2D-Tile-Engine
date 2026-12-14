using Engine.Core.Constants;
using Engine.Core.Textures.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Enum;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Models.SubAreas;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Represents a image service.
	/// </summary>
	/// <remarks>
	/// Initializes the image service.
	/// </remarks>
	/// <param name="textureService">The texture service.</param>
	/// <param name="graphicService">The graphic service.</param>
	/// <param name="graphicsDeviceService">The graphics device service.</param>
	public sealed class ImageService(ITextureService textureService, IGraphicService graphicService, IGraphicsDeviceService graphicsDeviceService) : IImageService
	{
		private readonly ITextureService _textureService = textureService;
		private readonly IGraphicService _graphicService = graphicService;
		private readonly IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;

		/// <summary>
		/// Gets the image from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The image.</returns>
		public IAmAImage GetImageFromModel(ImageBaseModel model)
		{
			var result = this.GetImageFromModel<IAmAImage>(model);

			return result;
		}

		/// <summary>
		/// Gets the image from the model.
		/// </summary>
		/// <typeparam name="T">The type of image.</typeparam>
		/// <param name="model">The model.</param>
		/// <returns>The image.</returns>
		public T GetImageFromModel<T>(ImageBaseModel model) where T : IAmAImage
		{
			//TODO switch around so we can set the actual texture region value here
			IAmAImage image = model switch
			{
				CompositeImageModel => new CompositeImage
				{
					TextureName = model.TextureName,
					Texture = null,
					TextureRegions = []
				},
				_ => new SimpleImage
				{
					TextureName = model.TextureName,
					Texture = null,
					TextureRegion = null
				}
			};

			// The image is what uses the texture, so it is the holder that keeps the texture loaded.
			var texture = this.GetTexture(model.TextureName, image);

			if (image is SimpleImage simpleImage)
			{
				simpleImage.Texture = texture;
				var simpleImageModel = model as SimpleImageModel;
				simpleImage.TextureRegion = this._graphicService.GetTextureRegionFromModel(simpleImageModel.TextureRegion);
			}

			if (image is CompositeImage compositeImage)
			{
				compositeImage.Texture = texture;
				var compositeImageModel = model as CompositeImageModel;
				compositeImage.TextureRegions = new TextureRegion[compositeImageModel.TextureRegions.Length][];

				for (int i = 0; i < compositeImageModel.TextureRegions.Length; i++)
				{
					compositeImage.TextureRegions[i] = new TextureRegion[compositeImageModel.TextureRegions[i].Length];

					for (int j = 0; j < compositeImageModel.TextureRegions[i].Length; j++)
						compositeImage.TextureRegions[i][j] = this._graphicService.GetTextureRegionFromModel(compositeImageModel.TextureRegions[i][j]);
				}

				if ((compositeImage.TextureRegions is null) ||
					(true == compositeImage.TextureRegions.Any(e => e is null || e.Length != compositeImage.TextureRegions[0].Length)))
					throw new ArgumentException("Composite image does not have valid texture regions. Every row must have the same number of columns.");

				var firstRowTotalWidth = compositeImage.TextureRegions[0].Sum(e => e.DisplayArea.Width);

				foreach (var textureRegionRow in compositeImage.TextureRegions)
				{
					var rowWidth = textureRegionRow.Sum(e => e.DisplayArea.Width);

					if (firstRowTotalWidth != rowWidth)
						throw new ArgumentException("Composite image does not have valid texture regions. Row widths are not equal.");
				}

				var firstColumnTotalHeight = compositeImage.TextureRegions.Sum(e => e[0].DisplayArea.Height);

				for (int col = 0; col < compositeImage.TextureRegions[0].Length; col++)
				{
					var columnHeight = compositeImage.TextureRegions.Sum(row => row[col].DisplayArea.Height);

					if (firstColumnTotalHeight != columnHeight)
						throw new ArgumentException("Composite image does not have valid texture regions. Column heights are not equal.");
				}
			}

			return (T)image;
		}

		/// <summary>
		/// Gets the image.
		/// </summary>
		/// <param name="textureName">The texture name.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <returns>The image.</returns>
		public SimpleImage GetImage(string textureName, int width, int height)
		{
			if (true == string.IsNullOrEmpty(textureName))
				return null;

			var result = new SimpleImage
			{
				TextureName = textureName,
				TextureRegion = new TextureRegion
				{ 
					TextureRegionType = TextureRegionType.Simple,
					TextureBox = new Rectangle
					{
						X = TextureConstants.TEXTURE_EXTENSION_AMOUNT,
						Y = TextureConstants.TEXTURE_EXTENSION_AMOUNT,
						Width = width,
						Height = height
					},
					DisplayArea = new SubArea
					{
						Width = TextureConstants.TEXTURE_EXTENSION_AMOUNT,
						Height = TextureConstants.TEXTURE_EXTENSION_AMOUNT
					}
				},
				Texture = null
			};

			// The image is what uses the texture, so it is the holder that keeps the texture loaded.
			result.Texture = this.GetTexture(textureName, result);

			return result;
		}

		/// <summary>
		/// Combines the image textures into one texture.
		/// </summary>
		/// <param name="images">The image.</param>
		/// <returns>The combined texture.</returns>
		public Texture2D CombineImageTextures(SimpleImage[][] images)
		{
			if ((images is null) ||
				(0 == images.Length) ||
				(true == images.Any(e => e is null || 0 == e.Length)) ||
				(false == images.All(e => e.Length == images[0].Length)))
				return null;

			var graphicsDevice = this._graphicsDeviceService.GraphicsDevice;
			var totalWidth = 0;
			var totalHeight = 0;

			for (int c = 0; c < images[0].Length; c++)
				totalWidth += images[0][c].TextureRegion.TextureBox.Width;

			for (int r = 0; r < images.Length; r++)
				totalHeight += images[r][0].TextureRegion.TextureBox.Height;

			var renderTarget = new RenderTarget2D(graphicsDevice, totalWidth, totalHeight);
			var spriteBatch = new SpriteBatch(graphicsDevice);
			graphicsDevice.SetRenderTarget(renderTarget);
			graphicsDevice.Clear(Color.Transparent);
			spriteBatch.Begin(samplerState: SamplerState.PointClamp);
			var verticalOffset = 0;

			for (int r = 0; r < images.Length; r++)
			{
				int horizontalOffset = 0;

				for (int c = 0; c < images[0].Length; c++)
				{
					var img = images[r][c];

					if (img?.Texture == null)
					{
						horizontalOffset += img?.TextureRegion.TextureBox.Width ?? 0;

						continue;
					}

					var destinationRectangle = new Rectangle
					{
						X = horizontalOffset,
						Y = verticalOffset,
						Width = img.TextureRegion.TextureBox.Width,
						Height = img.TextureRegion.TextureBox.Height
					};
					spriteBatch.Draw(
						img.Texture,
						destinationRectangle,
						img.TextureRegion.TextureBox,
						Color.White
					);
					horizontalOffset += img.TextureRegion.TextureBox.Width;
				}

				verticalOffset += images[r][0].TextureRegion.TextureBox.Height;
			}

			spriteBatch.End();
			graphicsDevice.SetRenderTarget(null);
			var data = new Color[renderTarget.Width * renderTarget.Height];
			renderTarget.GetData(data);
			renderTarget.Dispose();
			var finalTexture = this._textureService.ExtendTexture(data, totalWidth, totalHeight, TextureConstants.TEXTURE_EXTENSION_AMOUNT);

			return finalTexture;
		}

		/// <summary>
		/// Gets the texture for the holder, which is the debug texture when the texture does not exist.
		/// </summary>
		/// <param name="textureName">The texture name.</param>
		/// <param name="holder">The image using the texture.</param>
		/// <returns>The texture.</returns>
		private Texture2D GetTexture(string textureName, object holder)
		{
			if (false == this._textureService.TryCheckoutTexture(textureName, holder, out var texture))
				texture = this._textureService.DebugTexture;

			return texture;
		}
	}
}
