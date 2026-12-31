using Engine.Core.Assets.Models.Contracts;
using Microsoft.Xna.Framework.Audio;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a loaded sound effect, as kept by the asset service. The type is registered, but no content provides sound
	/// effects yet, so assets of it can only be registered by hand.
	/// </summary>
	public sealed class SoundEffectAsset : IAmAAsset
	{
		/// <inheritdoc />
		public string Name { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets the sound effect.
		/// </summary>
		public required SoundEffect SoundEffect { get; set; }
	}
}
