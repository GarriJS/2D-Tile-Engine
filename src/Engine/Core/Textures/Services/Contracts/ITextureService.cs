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
		/// <param name="texture">The texture, or null when none is registered under the name.</param>
		/// <returns>A value indicating whether a texture is registered under the name. Loading it is done here if needed.</returns>
		public bool TryCheckoutTexture(string textureName, object holder, [NotNullWhen(true)] out Texture2D? texture);

		/// <summary>
		/// Makes a name for the part of a spritesheet inside the box, unique to that spritesheet and box. It only builds the
		/// name; no texture is created or registered.
		/// </summary>
		/// <param name="spritesheet">The spritesheet's texture name.</param>
		/// <param name="spritesheetBox">The box in the spritesheet, in pixels.</param>
		/// <returns>The name, as <c>spritesheet_x_y_width_height</c>.</returns>
		public string GetTextureName(string spritesheet, Rectangle spritesheetBox);
	}
}
