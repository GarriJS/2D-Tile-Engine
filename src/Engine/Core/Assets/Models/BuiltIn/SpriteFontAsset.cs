using Engine.Core.Assets.Models.Contracts;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a sprite font asset.
	/// </summary>
	public sealed class SpriteFontAsset : IAmAAsset
	{
		/// <inheritdoc />
		public string Name { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets the sprite font.
		/// </summary>
		public required SpriteFont SpriteFont { get; set; }
	}
}
