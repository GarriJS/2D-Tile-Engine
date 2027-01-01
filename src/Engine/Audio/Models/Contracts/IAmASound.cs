using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Audio.Abstract;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Audio.Models.Contracts
{
	/// <summary>
	/// Represents a sound that can be played through the audio service: a sound clip, or a cued sound that picks a clip by
	/// cue. Each kind chooses the simple sound to play, and the audio service plays it.
	/// </summary>
	public interface IAmASound : ICanBeSerialized<SoundBaseModel>
	{
		/// <summary>
		/// Gets the simple sound to play for the cue. Sound clips ignore the cue. Choosing can change the sound, such as sound
		/// variants stepping their random state.
		/// </summary>
		/// <param name="cue">The cue, or null when none was given.</param>
		/// <param name="sound">The simple sound to play, or null when there is none.</param>
		/// <returns>A value indicating whether there is a simple sound to play.</returns>
		public bool TryGetSoundToPlay(SoundCueType? cue, [NotNullWhen(true)] out SimpleSound? sound);
	}
}
