using System.Diagnostics.CodeAnalysis;

namespace Engine.Audio.Models.Contracts
{
	/// <summary>
	/// Represents a sound that plays without a cue: a simple sound, or sound variants that pick one simple sound each time.
	/// Only clips can be the sounds of a cued sound, so cued sounds never nest.
	/// </summary>
	public interface IAmASoundClip : IAmASound
	{
		/// <summary>
		/// Gets the simple sound to play. Choosing can change the sound, such as sound variants stepping their random state.
		/// </summary>
		/// <param name="sound">The simple sound to play, or null when there is none.</param>
		/// <returns>A value indicating whether there is a simple sound to play.</returns>
		public bool TryGetSoundToPlay([NotNullWhen(true)] out SimpleSound? sound);
	}
}
