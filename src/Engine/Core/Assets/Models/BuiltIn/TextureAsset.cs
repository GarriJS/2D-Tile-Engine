using Engine.Core.Assets.Models.Contracts;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a texture asset.
	/// </summary>
	public sealed class TextureAsset : IAmAAsset
	{
		/// <inheritdoc />
		public string Name { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets the texture.
		/// </summary>
		public required Texture2D Texture { get; set; }
	}
}
