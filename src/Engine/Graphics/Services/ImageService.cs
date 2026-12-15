using Engine.Core.Textures.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Represents a image service.
	/// </summary>
	/// <param name="textureService">The texture service.</param>
	/// <param name="graphicService">The graphic service.</param>
	public sealed class ImageService(ITextureService textureService, IGraphicService graphicService) : IImageService
	{
		private readonly ITextureService _textureService = textureService;
		private readonly IGraphicService _graphicService = graphicService;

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
		/// <exception cref="ArgumentException">Thrown when a composite image model does not have valid texture regions.</exception>
		public T GetImageFromModel<T>(ImageBaseModel model) where T : IAmAImage
		{
			ArgumentNullException.ThrowIfNull(model);

			// Checked before anything is built, so an invalid model never checks out its texture.
			if (model is CompositeImageModel compositeModel)
				ValidateCompositeImageModel(compositeModel);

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

				for (var i = 0; i < compositeImageModel.TextureRegions.Length; i++)
				{
					compositeImage.TextureRegions[i] = new TextureRegion[compositeImageModel.TextureRegions[i].Length];

					for (var j = 0; j < compositeImageModel.TextureRegions[i].Length; j++)
						compositeImage.TextureRegions[i][j] = this._graphicService.GetTextureRegionFromModel(compositeImageModel.TextureRegions[i][j]);
				}

				if (true == compositeImage.TextureRegions.Any(e => e.Length != compositeImage.TextureRegions[0].Length))
					throw new ArgumentException("Composite image does not have valid texture regions. Every row must have the same number of columns.");

				var firstRowTotalWidth = compositeImage.TextureRegions[0].Sum(e => e.DisplayArea.Width);

				foreach (var textureRegionRow in compositeImage.TextureRegions)
				{
					var rowWidth = textureRegionRow.Sum(e => e.DisplayArea.Width);

					if (firstRowTotalWidth != rowWidth)
						throw new ArgumentException("Composite image does not have valid texture regions. Row widths are not equal.");
				}

				var firstColumnTotalHeight = compositeImage.TextureRegions.Sum(e => e[0].DisplayArea.Height);

				for (var col = 0; col < compositeImage.TextureRegions[0].Length; col++)
				{
					var columnHeight = compositeImage.TextureRegions.Sum(row => row[col].DisplayArea.Height);

					if (firstColumnTotalHeight != columnHeight)
						throw new ArgumentException("Composite image does not have valid texture regions. Column heights are not equal.");
				}
			}

			return (T)image;
		}

		/// <summary>
		/// Checks that the composite image model has at least one row, and that every row has at least one texture region and no
		/// missing ones.
		/// </summary>
		/// <param name="model">The composite image model.</param>
		/// <exception cref="ArgumentException">Thrown when the texture regions are missing or a row is empty.</exception>
		private static void ValidateCompositeImageModel(CompositeImageModel model)
		{
			if ((model.TextureRegions is null) ||
				(0 == model.TextureRegions.Length))
				throw new ArgumentException("Composite image does not have valid texture regions. It needs at least one row.", nameof(model));

			if (true == model.TextureRegions.Any(e => (e is null) || (0 == e.Length)))
				throw new ArgumentException("Composite image does not have valid texture regions. Every row needs at least one texture region.", nameof(model));

			if (true == model.TextureRegions.Any(e => e.Any(r => r is null)))
				throw new ArgumentException("Composite image does not have valid texture regions. A texture region is missing.", nameof(model));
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
