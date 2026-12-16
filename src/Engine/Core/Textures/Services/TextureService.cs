using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics.CodeAnalysis;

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

		/// <inheritdoc />
		public Texture2D DebugTexture { get; private set; } = null!;

		/// <inheritdoc />
		/// <remarks>Creates the debug texture.</remarks>
		public void LoadContent()
		{
			this.DebugTexture = this.GetDebugTexture();
		}

		/// <inheritdoc />
		public bool TryCheckoutTexture(string textureName, object holder, [NotNullWhen(true)] out Texture2D? texture)
		{

			if (false == this._assetService.TryCheckout<TextureAsset>(textureName, holder, out var textureAsset))
			{
				texture = null;

				return false;
			}

			texture = textureAsset.Texture;

			return true;
		}

		/// <inheritdoc />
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
