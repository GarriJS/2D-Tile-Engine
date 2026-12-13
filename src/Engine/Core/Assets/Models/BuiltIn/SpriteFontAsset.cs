using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a sprite font asset.
	/// </summary>
	public sealed class SpriteFontAsset : AssetType
	{
		/// <summary>
		/// Gets or sets the sprite font.
		/// </summary>
		public required SpriteFont SpriteFont { get; set; }
	}
}
