using Engine.Core.Assets.Models.Contracts;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a loaded sprite font, as kept by the asset service. Fonts load these from the fonts content folder.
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
