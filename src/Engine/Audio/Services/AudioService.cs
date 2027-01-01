using Engine.Audio.Models;
using Engine.Audio.Models.Contracts;
using Engine.Audio.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using System;
using System.Collections.Generic;

namespace Engine.Audio.Services
{
	/// <summary>
	/// Plays sounds as sound effect instances on the project's tracks. Each track keeps the playbacks it started, so its
	/// volume can be applied to them again and its voice limit counted. Finished playbacks are cleared out on every track
	/// whenever any sound plays, and on a track when its volume changes, so nothing needs to run each frame.
	/// </summary>
	/// <param name="loggingService">The logging service, which explains why a sound did not play.</param>
	public sealed class AudioService(ILoggingService loggingService) : IAudioService, IDisposable
	{
		private readonly ILoggingService _loggingService = loggingService;

		/// <summary>
		/// The tracks, by track type.
		/// </summary>
		private readonly Dictionary<AudioTrackType, AudioTrack> _tracks = [];

		/// <summary>
		/// The playbacks each track started that have not been cleared out yet, by track type.
		/// </summary>
		private readonly Dictionary<AudioTrackType, List<SoundPlayback>> _playbacks = [];

		/// <inheritdoc />
		public bool AddTrack(AudioTrack track)
		{
			ArgumentNullException.ThrowIfNull(track);

			if (true == this._tracks.ContainsKey(track.Type))
			{
				this._loggingService.Log(LogLevel.Warn, nameof(AudioService), $"The track '{track.Type.Name}' was already added, so it was skipped.");

				return false;
			}

			this._tracks.Add(track.Type, track);
			this._playbacks.Add(track.Type, []);

			return true;
		}

		/// <inheritdoc />
		public void SetTrackVolume(AudioTrackType trackType, float volume)
		{
			if (false == this.TryGetTrack(trackType, out var track))
				return;

			track.Volume = MathHelper.Clamp(volume, 0, 1);
			this.ApplyTrackVolume(track);
		}

		/// <inheritdoc />
		public void SetTrackMuted(AudioTrackType trackType, bool isMuted)
		{
			if (false == this.TryGetTrack(trackType, out var track))
				return;

			track.IsMuted = isMuted;
			this.ApplyTrackVolume(track);
		}

		/// <inheritdoc />
		public void SetMasterVolume(float volume)
		{
			SoundEffect.MasterVolume = MathHelper.Clamp(volume, 0, 1);
		}

		/// <inheritdoc />
		public SoundPlayback? Play(IAmASound sound, bool isLooped = false)
		{
			ArgumentNullException.ThrowIfNull(sound);

			var result = this.PlaySound(sound, null, isLooped);

			return result;
		}

		/// <inheritdoc />
		public SoundPlayback? Play(IAmASound sound, SoundCueType cue, bool isLooped = false)
		{
			ArgumentNullException.ThrowIfNull(sound);
			ArgumentNullException.ThrowIfNull(cue);

			var result = this.PlaySound(sound, cue, isLooped);

			return result;
		}

		/// <inheritdoc />
		public void Stop(SoundPlayback playback)
		{
			ArgumentNullException.ThrowIfNull(playback);

			if (true == this._playbacks.TryGetValue(playback.Sound.Track, out var playbacks))
				_ = playbacks.Remove(playback);

			StopAndDispose(playback);
		}

		/// <inheritdoc />
		/// <remarks>Stops and frees every playback, on every track.</remarks>
		public void Dispose()
		{
			foreach (var playbacks in this._playbacks.Values)
			{
				foreach (var playback in playbacks)
					StopAndDispose(playback);

				playbacks.Clear();
			}
		}

		/// <summary>
		/// Plays the simple sound the sound chooses for the cue, logging when it chooses none.
		/// </summary>
		/// <param name="sound">The sound.</param>
		/// <param name="cue">The cue, or null when none was given.</param>
		/// <param name="isLooped">A value indicating whether the sound loops until it is stopped.</param>
		/// <returns>The playback, or null when nothing played.</returns>
		private SoundPlayback? PlaySound(IAmASound sound, SoundCueType? cue, bool isLooped)
		{
			if (false == sound.TryGetSoundToPlay(cue, out var simpleSound))
			{
				var soundTypeName = sound.GetType().Name;
				var cueText = (cue is null) ? "without a cue" : $"for the cue '{cue.Name}'";
				this._loggingService.Log(LogLevel.Warn, nameof(AudioService), $"A {soundTypeName} had no sound to play {cueText}, so nothing played.");

				return null;
			}

			var result = this.PlaySimpleSound(simpleSound, isLooped);

			return result;
		}

		/// <summary>
		/// Plays a simple sound on its track, unless the track was never added or is full.
		/// </summary>
		/// <param name="simpleSound">The simple sound.</param>
		/// <param name="isLooped">A value indicating whether the sound loops until it is stopped.</param>
		/// <returns>The playback, or null when nothing played.</returns>
		private SoundPlayback? PlaySimpleSound(SimpleSound simpleSound, bool isLooped)
		{
			if (false == this._tracks.TryGetValue(simpleSound.Track, out var track))
			{
				this._loggingService.Log(LogLevel.Warn, nameof(AudioService), $"The sound '{simpleSound.SoundEffectName}' is on the track '{simpleSound.Track.Name}', which was never added, so nothing played.");

				return null;
			}

			// Every track, not just this one, so a track that played once and then went quiet does not hold its finished
			// instances until it next plays.
			this.ClearAllFinishedPlaybacks();

			var playbacks = this._playbacks[track.Type];

			// Full happens in normal play, such as picking up many coins at once, so it is only worth a debug message.
			if ((track.MaxVoices is not null) &&
				(playbacks.Count >= track.MaxVoices))
			{
				this._loggingService.Log(LogLevel.Debug, nameof(AudioService), $"The track '{track.Type.Name}' is full, so the sound '{simpleSound.SoundEffectName}' did not play.");

				return null;
			}

			var instance = simpleSound.SoundEffect.CreateInstance();
			instance.Volume = GetInstanceVolume(simpleSound, track);
			instance.Pitch = MathHelper.Clamp(simpleSound.Pitch, -1, 1);
			instance.IsLooped = isLooped;
			instance.Play();

			var playback = new SoundPlayback
			{
				Sound = simpleSound,
				Instance = instance,
			};
			playbacks.Add(playback);

			return playback;
		}

		/// <summary>
		/// Gets the track, logging when it was never added.
		/// </summary>
		/// <param name="trackType">The track type.</param>
		/// <param name="track">The track, or null when it was never added.</param>
		/// <returns>A value indicating whether the track was found.</returns>
		/// <exception cref="ArgumentNullException">Thrown when the track type is null.</exception>
		private bool TryGetTrack(AudioTrackType trackType, out AudioTrack track)
		{
			ArgumentNullException.ThrowIfNull(trackType);

			if (true == this._tracks.TryGetValue(trackType, out track!))
				return true;

			this._loggingService.Log(LogLevel.Warn, nameof(AudioService), $"The track '{trackType.Name}' was never added, so it was not changed.");

			return false;
		}

		/// <summary>
		/// Applies the track's volume again to the playbacks it started.
		/// </summary>
		/// <param name="track">The track.</param>
		private void ApplyTrackVolume(AudioTrack track)
		{
			var playbacks = this._playbacks[track.Type];
			this.ClearFinishedPlaybacks(playbacks);

			foreach (var playback in playbacks)
				playback.Instance.Volume = GetInstanceVolume(playback.Sound, track);
		}

		/// <summary>
		/// Stops and frees each playback that has finished, on every track.
		/// </summary>
		private void ClearAllFinishedPlaybacks()
		{
			foreach (var playbacks in this._playbacks.Values)
				this.ClearFinishedPlaybacks(playbacks);
		}

		/// <summary>
		/// Stops and frees each playback that has finished, and takes it off the list. Paused playbacks stay, as they still
		/// count against the track's voice limit.
		/// </summary>
		/// <param name="playbacks">The playbacks of one track.</param>
		private void ClearFinishedPlaybacks(List<SoundPlayback> playbacks)
		{
			for (var index = playbacks.Count - 1; index >= 0; index--)
			{
				var playback = playbacks[index];

				if ((false == playback.Instance.IsDisposed) &&
					(SoundState.Stopped != playback.Instance.State))
					continue;

				StopAndDispose(playback);
				playbacks.RemoveAt(index);
			}
		}

		/// <summary>
		/// Stops the playback's sound effect instance and frees it, unless it was already freed.
		/// </summary>
		/// <param name="playback">The playback.</param>
		private static void StopAndDispose(SoundPlayback playback)
		{
			if (true == playback.Instance.IsDisposed)
				return;

			playback.Instance.Stop();
			playback.Instance.Dispose();
		}

		/// <summary>
		/// Gets the volume a simple sound plays at on the track: its own volume times the track's, or silence when the track is
		/// muted, kept between 0 and 1.
		/// </summary>
		/// <param name="simpleSound">The simple sound.</param>
		/// <param name="track">The track.</param>
		/// <returns>The volume.</returns>
		private static float GetInstanceVolume(SimpleSound simpleSound, AudioTrack track)
		{
			if (true == track.IsMuted)
				return 0;

			var result = MathHelper.Clamp(simpleSound.Volume * track.Volume, 0, 1);

			return result;
		}
	}
}
