using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Textures.Services
{
	/// <summary>
	/// Checks textures out through the asset service, so a texture stays loaded while its holder is alive.
	/// </summary>
	/// <param name="assetService">The asset service.</param>
	public sealed class TextureService(IAssetService assetService) : ITextureService
	{
		private readonly IAssetService _assetService = assetService;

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
	}
}
