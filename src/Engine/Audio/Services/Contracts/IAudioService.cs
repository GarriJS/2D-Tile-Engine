using Engine.Audio.Models;
using Engine.Audio.Models.Contracts;
using System;

namespace Engine.Audio.Services.Contracts
{
	/// <summary>
	/// Plays sounds on the tracks the project adds, and owns the sound effect instances playing them. Playing never throws for
	/// a sound that can't play: the reason is logged and nothing plays.
	/// </summary>
	public interface IAudioService
	{
		/// <summary>
		/// Adds a track, so sounds on its track type can play.
		/// </summary>
		/// <param name="track">The track.</param>
		/// <returns>A value indicating whether the track was added. A track type that was already added is logged and skipped.</returns>
		/// <exception cref="ArgumentNullException">Thrown when the track is null.</exception>
		public bool AddTrack(AudioTrack track);

		/// <summary>
		/// Sets the volume of a track, and of the sounds already playing on it. The volume is kept between 0 and 1.
		/// </summary>
		/// <param name="trackType">The track type.</param>
		/// <param name="volume">The volume.</param>
		/// <remarks>A track type that was never added is logged and nothing changes.</remarks>
		public void SetTrackVolume(AudioTrackType trackType, float volume);

		/// <summary>
		/// Mutes or unmutes a track, and the sounds already playing on it.
		/// </summary>
		/// <param name="trackType">The track type.</param>
		/// <param name="isMuted">A value indicating whether the track is muted.</param>
		/// <remarks>A track type that was never added is logged and nothing changes.</remarks>
		public void SetTrackMuted(AudioTrackType trackType, bool isMuted);

		/// <summary>
		/// Sets the volume every sound is multiplied by, on every track. The volume is kept between 0 and 1.
		/// </summary>
		/// <param name="volume">The volume.</param>
		public void SetMasterVolume(float volume);

		/// <summary>
		/// Plays the simple sound the sound chooses without a cue (see <see cref="IAmASound.TryGetSoundToPlay"/>).
		/// </summary>
		/// <param name="sound">The sound.</param>
		/// <param name="isLooped">A value indicating whether the sound loops until it is stopped.</param>
		/// <returns>The playback, or null when nothing played.</returns>
		/// <remarks>
		/// Nothing plays, and the reason is logged, when the sound chooses nothing (as a cued sound does without a cue), its
		/// track was never added, or its track is already playing as many sounds as it allows. The sounds already playing
		/// always carry on.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the sound is null.</exception>
		public SoundPlayback? Play(IAmASound sound, bool isLooped = false);

		/// <summary>
		/// Plays the simple sound the sound chooses for a cue (see <see cref="IAmASound.TryGetSoundToPlay"/>). A sound clip
		/// ignores the cue, so any sound can be played this way.
		/// </summary>
		/// <param name="sound">The sound.</param>
		/// <param name="cue">The cue.</param>
		/// <param name="isLooped">A value indicating whether the sound loops until it is stopped.</param>
		/// <returns>The playback, or null when nothing played.</returns>
		/// <remarks>
		/// Nothing plays, and the reason is logged, when the sound chooses nothing (as a cued sound does for a cue it has no
		/// sound for), its track was never added, or its track is already playing as many sounds as it allows. The sounds
		/// already playing always carry on.
		/// </remarks>
		/// <exception cref="ArgumentNullException">Thrown when the sound or cue is null.</exception>
		public SoundPlayback? Play(IAmASound sound, SoundCueType cue, bool isLooped = false);

		/// <summary>
		/// Stops a playback and frees its sound effect instance. A playback that already stopped is ignored.
		/// </summary>
		/// <param name="playback">The playback.</param>
		/// <exception cref="ArgumentNullException">Thrown when the playback is null.</exception>
		public void Stop(SoundPlayback playback);
	}
}
