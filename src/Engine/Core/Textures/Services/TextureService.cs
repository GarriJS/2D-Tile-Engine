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
			var found = this._assetService.TryCheckout<TextureAsset>(textureName, holder, out var textureAsset);
			texture = true == found ? textureAsset.Texture : null;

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
