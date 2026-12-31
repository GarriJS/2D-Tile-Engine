using Engine.Core.Assets.Models.Contracts;
using Microsoft.Xna.Framework.Audio;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a sound effect asset.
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
