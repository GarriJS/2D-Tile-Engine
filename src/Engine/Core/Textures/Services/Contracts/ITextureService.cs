using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Textures.Services.Contracts
{
	/// <summary>
	/// Checks textures out of the asset service by name, and names the textures cut from a box of a spritesheet.
	/// </summary>
	public interface ITextureService
	{
		/// <summary>
		/// Checks the texture out for the holder.
		/// </summary>
		/// <param name="textureName">The texture name.</param>
		/// <param name="holder">The object using the texture. The texture stays loaded while it is alive.</param>
		/// <param name="texture">The texture.</param>
		/// <returns>A value indicating whether the texture was found.</returns>
		public bool TryCheckoutTexture(string textureName, object holder, [NotNullWhen(true)] out Texture2D? texture);

		/// <summary>
		/// Gets the texture name.
		/// </summary>
		/// <param name="spritesheet">The sprite sheet.</param>
		/// <param name="spritesheetBox">The spritesheet box.</param>
		/// <returns>The texture name.</returns>
		public string GetTextureName(string spritesheet, Rectangle spritesheetBox);
	}
}
