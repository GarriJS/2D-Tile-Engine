using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Textures.Services
{
	/// <summary>
	/// Represents a texture service.
	/// </summary>
	/// <param name="graphicsDeviceService">The graphics device service.</param>
	/// <param name="assetService">The asset service.</param>
	public sealed class TextureService(IGraphicsDeviceService graphicsDeviceService, IAssetService assetService) : ITextureService
	{
		private readonly IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;
		private readonly IAssetService _assetService = assetService;

		/// <summary>
		/// Gets the debug texture.
		/// </summary>
		public Texture2D DebugTexture { get; private set; }

		/// <summary>
		/// Creates the debug texture.
		/// </summary>
		public void LoadContent()
		{
			this.DebugTexture = this.GetDebugTexture();
		}

		/// <summary>
		/// Checks the texture out for the holder.
		/// </summary>
		/// <param name="textureName">The texture name.</param>
		/// <param name="holder">The object using the texture. The texture stays loaded while it is alive.</param>
		/// <param name="texture">The texture.</param>
		/// <returns>A value indicating whether the texture was found.</returns>
		public bool TryCheckoutTexture(string textureName, object holder, out Texture2D texture)
		{
			var found = this._assetService.TryCheckout<TextureAsset>(textureName, holder, out var image);
			texture = true == found ? image.Texture : null;

			return found;
		}

		/// <summary>
		/// Gets the texture name.
		/// </summary>
		/// <param name="spritesheet">The sprite sheet.</param>
		/// <param name="spritesheetBox">The spritesheet box.</param>
		/// <returns>The texture name.</returns>
		public string GetTextureName(string spritesheet, Rectangle spritesheetBox)
		{
			var result = $"{spritesheet}_{spritesheetBox.X}_{spritesheetBox.Y}_{spritesheetBox.Width}_{spritesheetBox.Height}";

			return result;
		}

		/// <summary>
		/// Extends the texture.
		/// </summary>
		/// <param name="textureData">The texture data.</param>
		/// <param name="sourceTextureWidth">The source texture width.</param>
		/// <param name="sourceTextureHeight">The source texture height.</param>
		/// <param name="extendAmount">The extend amount.</param>
		/// <returns>The extended texture.</returns>
		public Texture2D ExtendTexture(Color[] textureData, int sourceTextureWidth, int sourceTextureHeight, int extendAmount)
		{
			var extendedWidth = sourceTextureWidth + (extendAmount * 2);
			var extendedHeight = sourceTextureHeight + (extendAmount * 2);
			var extendedTextureData = new Color[extendedWidth * extendedHeight];

			for (int i = 0; i < textureData.Length; i++)
			{
				int originalX = i % sourceTextureWidth;
				int originalY = i / sourceTextureWidth;
				int x = originalX + extendAmount;
				int y = originalY + extendAmount;

				if (originalY == 0)
				{
					if (originalX == 0)
						// Extend top left corner
						for (int j = 0; j < extendAmount + 1; j++)
							for (int k = 0; k < extendAmount + 1; k++)
								extendedTextureData[(x - k) + ((y - j) * extendedWidth)] = textureData[i];
					else if (originalX == sourceTextureWidth - 1)
						// Extend top right corner
						for (int j = 0; j < extendAmount + 1; j++)
							for (int k = 0; k < extendAmount + 1; k++)
								extendedTextureData[(x + k) + ((y - j) * extendedWidth)] = textureData[i];
					else
						// Extend top edge
						for (int j = 0; j < extendAmount + 1; j++)
							extendedTextureData[x + ((y - j) * extendedWidth)] = textureData[i];
				}
				else if (originalY == sourceTextureHeight - 1)
				{
					if (originalX == 0)
						// Extend bottom left corner
						for (int j = 0; j < extendAmount + 1; j++)
							for (int k = 0; k < extendAmount + 1; k++)
								extendedTextureData[(x - k) + ((y + j) * extendedWidth)] = textureData[i];
					else if (originalX == sourceTextureWidth - 1)
						// Extend bottom right corner
						for (int j = 0; j < extendAmount + 1; j++)
							for (int k = 0; k < extendAmount + 1; k++)
								extendedTextureData[(x + k) + ((y + j) * extendedWidth)] = textureData[i];
					else
						// Extend bottom edge
						for (int j = 0; j < extendAmount + 1; j++)
							extendedTextureData[x + ((y + j) * extendedWidth)] = textureData[i];
				}
				else if (originalX == 0)
				{
					// Extend left edge
					for (int k = 0; k < extendAmount + 1; k++)
						extendedTextureData[(x - k) + (y * extendedWidth)] = textureData[i];
				}
				else if (originalX == sourceTextureWidth - 1)
				{
					// Extend right edge
					for (int k = 0; k < extendAmount + 1; k++)
						extendedTextureData[(x + k) + (y * extendedWidth)] = textureData[i];
				}
				else
				{
					// Fill the middle
					extendedTextureData[x + (y * extendedWidth)] = textureData[i];
				}
			}

			var extendedTexture = new Texture2D(this._graphicsDeviceService.GraphicsDevice, extendedWidth, extendedHeight);
			extendedTexture.SetData(extendedTextureData);

			return extendedTexture;
		}

		/// <summary>
		/// Gets the debug texture.
		/// </summary>
		/// <returns>The debug texture.</returns>
		private Texture2D GetDebugTexture()
		{
			var texture = new Texture2D(this._graphicsDeviceService.GraphicsDevice, 1, 1);
			Color[] colorData = [ Color.MonoGameOrange ];
			texture.SetData(colorData);

			return texture;
		}
	}
}
