using Engine.Core.Textures.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Builds images, checking out each one's texture with the image as the holder.
	/// </summary>
	/// <param name="textureService">The texture service.</param>
	/// <param name="graphicService">The graphic service.</param>
	/// <param name="loggingService">The logging service, which explains why a model could not be built.</param>
	public sealed class ImageService(ITextureService textureService, IGraphicService graphicService, ILoggingService loggingService) : IImageService
	{
		private readonly ITextureService _textureService = textureService;
		private readonly IGraphicService _graphicService = graphicService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <inheritdoc />
		public IAmAImage GetImageFromModel(ImageBaseModel model)
		{
			var result = this.GetImageFromModel<IAmAImage>(model);

			return result;
		}

		/// <inheritdoc />
		public T GetImageFromModel<T>(ImageBaseModel model) where T : IAmAImage
		{
			ArgumentNullException.ThrowIfNull(model);

			IAmAImage image = model switch
			{
				SimpleImageModel simpleImageModel => this.GetSimpleImageFromModel(simpleImageModel),
				CompositeImageModel compositeImageModel => this.GetCompositeImageFromModel(compositeImageModel),
				_ => throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException($"No image can be built from a {model.GetType().Name}.", nameof(model))),
			};

			if (image is not T result)
				throw this._loggingService.LogAsError(nameof(ImageService), new InvalidCastException($"A {model.GetType().Name} builds a {image.GetType().Name}, which is not the {typeof(T).Name} asked for."));

			return result;
		}

		/// <summary>
		/// Gets a simple image from the model, with its texture region, then checks its texture out.
		/// </summary>
		/// <param name="model">The simple image model.</param>
		/// <returns>The simple image.</returns>
		/// <exception cref="ArgumentException">Thrown when the model has no texture region.</exception>
		private SimpleImage GetSimpleImageFromModel(SimpleImageModel model)
		{
			if (model.TextureRegion is null)
				throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException("Simple image does not have a texture region.", nameof(model)));

			var textureRegion = this._graphicService.GetTextureRegionFromModel(model.TextureRegion);
			var image = new SimpleImage
			{
				TextureName = model.TextureName,
				Texture = null!,
				TextureRegion = textureRegion,
			};

			// The image is the holder that keeps its texture loaded, so the texture can only be checked out once it exists.
			image.Texture = this.GetTexture(model.TextureName, image);

			return image;
		}

		/// <summary>
		/// Gets a composite image from the model, with its texture regions, checks they line up, then checks its texture out.
		/// </summary>
		/// <param name="model">The composite image model.</param>
		/// <returns>The composite image.</returns>
		/// <exception cref="ArgumentException">Thrown when the texture regions are missing or do not line up.</exception>
		private CompositeImage GetCompositeImageFromModel(CompositeImageModel model)
		{
			this.ValidateCompositeImageModel(model);

			// The validation above guarantees the model has texture regions.
			var modelRegions = model.TextureRegions!;
			var textureRegions = new TextureRegion[modelRegions.Length][];

			for (var row = 0; row < modelRegions.Length; row++)
			{
				textureRegions[row] = new TextureRegion[modelRegions[row].Length];

				for (var column = 0; column < modelRegions[row].Length; column++)
					textureRegions[row][column] = this._graphicService.GetTextureRegionFromModel(modelRegions[row][column]);
			}

			this.ValidateCompositeImageLayout(textureRegions);

			var image = new CompositeImage
			{
				TextureName = model.TextureName,
				Texture = null!,
				TextureRegions = textureRegions,
			};

			// The image is the holder that keeps its texture loaded, so the texture can only be checked out once it exists.
			image.Texture = this.GetTexture(model.TextureName, image);

			return image;
		}

		/// <summary>
		/// Checks that the texture regions form a grid: every row has the same number of columns, every row is the same
		/// width, and every column is the same height. Also checks that no region in a middle row or column is simple, as
		/// those stretch when the image is resized and a simple region can't.
		/// </summary>
		/// <param name="textureRegions">The texture regions, by row and then column.</param>
		/// <exception cref="ArgumentException">Thrown when the texture regions do not form a grid, or a middle region is simple.</exception>
		private void ValidateCompositeImageLayout(TextureRegion[][] textureRegions)
		{
			var columnCount = textureRegions[0].Length;

			if (true == textureRegions.Any(e => e.Length != columnCount))
				throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException("Composite image does not have valid texture regions. Every row must have the same number of columns.", nameof(textureRegions)));

			for (var row = 0; row < textureRegions.Length; row++)
				for (var column = 0; column < columnCount; column++)
				{
					var isMiddle = ((0 < row) && (row < textureRegions.Length - 1)) ||
						((0 < column) && (column < columnCount - 1));

					if ((true == isMiddle) &&
						(TextureRegionMode.Simple == textureRegions[row][column].TextureRegionMode))
						throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException($"Composite image does not have valid texture regions. The region in row {row}, column {column} stretches when the image is resized, so it can't be simple.", nameof(textureRegions)));
				}

			var firstRowWidth = textureRegions[0].Sum(e => e.DisplayArea.Width);

			if (true == textureRegions.Any(e => firstRowWidth != e.Sum(r => r.DisplayArea.Width)))
				throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException("Composite image does not have valid texture regions. Row widths are not equal.", nameof(textureRegions)));

			var firstColumnHeight = textureRegions.Sum(e => e[0].DisplayArea.Height);

			for (var column = 1; column < columnCount; column++)
			{
				var columnHeight = textureRegions.Sum(e => e[column].DisplayArea.Height);

				if (firstColumnHeight != columnHeight)
					throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException("Composite image does not have valid texture regions. Column heights are not equal.", nameof(textureRegions)));
			}
		}

		/// <summary>
		/// Checks that the composite image model has at least one row, and that every row has at least one texture region and no
		/// missing ones.
		/// </summary>
		/// <param name="model">The composite image model.</param>
		/// <exception cref="ArgumentException">Thrown when the texture regions are missing or a row is empty.</exception>
		private void ValidateCompositeImageModel(CompositeImageModel model)
		{
			if ((model.TextureRegions is null) ||
				(0 == model.TextureRegions.Length))
				throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException("Composite image does not have valid texture regions. It needs at least one row.", nameof(model)));

			if (true == model.TextureRegions.Any(e => (e is null) || (0 == e.Length)))
				throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException("Composite image does not have valid texture regions. Every row needs at least one texture region.", nameof(model)));

			if (true == model.TextureRegions.Any(e => e.Any(r => r is null)))
				throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException("Composite image does not have valid texture regions. A texture region is missing.", nameof(model)));
		}

		/// <summary>
		/// Checks the texture out for the holder.
		/// </summary>
		/// <param name="textureName">The texture name.</param>
		/// <param name="holder">The image using the texture.</param>
		/// <returns>The texture.</returns>
		/// <exception cref="ArgumentException">Thrown when the texture name is blank or no texture by the name is registered.</exception>
		private Texture2D GetTexture(string textureName, object holder)
		{
			// A missing name would otherwise reach the asset lookup and fail there without saying which image it came from.
			if (true == string.IsNullOrWhiteSpace(textureName))
				throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException("Image does not have a texture name.", nameof(textureName)));

			if (false == this._textureService.TryCheckoutTexture(textureName, holder, out var texture))
				throw this._loggingService.LogAsError(nameof(ImageService), new ArgumentException($"No texture named '{textureName}' is registered.", nameof(textureName)));

			return texture;
		}
	}
}
