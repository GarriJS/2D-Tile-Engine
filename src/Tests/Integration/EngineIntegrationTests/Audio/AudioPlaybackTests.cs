using Engine.Audio.Models;
using Engine.Audio.Services.Contracts;
using Engine.Monogame;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework.Audio;

namespace EngineIntegrationTests.Audio
{
	// Each test uses its own track, as the tests share one engine and its audio service.
	[Collection(EngineCollection.Name)]
	public sealed class AudioPlaybackTests(EngineHost engineHost)
	{
		private const int SampleRate = 22050;

		/// <summary>
		/// Creates a second of silence, or null when the machine has no audio device.
		/// </summary>
		/// <returns>The sound effect, or null.</returns>
		private static SoundEffect? TryCreateSoundEffect()
		{
			try
			{
				// Two bytes a sample, as the buffer is 16-bit mono.
				var buffer = new byte[SampleRate * 2];
				var result = new SoundEffect(buffer, SampleRate, AudioChannels.Mono);

				return result;
			}
			catch (NoAudioHardwareException)
			{
				return null;
			}
		}

		/// <summary>
		/// Runs the work on the engine thread with a sound on a new track, skipping the test when there is no audio device.
		/// </summary>
		/// <param name="trackName">The name of the track, unique to the test.</param>
		/// <param name="maxVoices">How many sounds the track can play at once, or null for no limit.</param>
		/// <param name="work">The work, given the audio service, the track and the sound.</param>
		private void RunWithSound(string trackName, int? maxVoices, Action<IAudioService, AudioTrack, SimpleSound> work)
		{
			engineHost.SkipIfUnavailable();

			var soundEffect = engineHost.Invoke(e => TryCreateSoundEffect());

			Skip.If(soundEffect is null, "The machine has no audio device.");

			engineHost.Invoke(e =>
			{
				var audioService = e.Services.GetRequiredService<IAudioService>();
				var trackType = new AudioTrackType { Name = trackName };
				var track = new AudioTrack
				{
					Type = trackType,
					Volume = 1,
					IsMuted = false,
					MaxVoices = maxVoices,
				};
				var sound = new SimpleSound
				{
					SoundEffectName = "integration_silence",
					SoundEffect = soundEffect!,
					Track = trackType,
					Volume = 1,
					Pitch = 0,
				};
				_ = audioService.AddTrack(track);

				try
				{
					work(audioService, track, sound);
				}
				finally
				{
					soundEffect!.Dispose();
				}
			});
		}

		[SkippableFact]
		public void Play_KeepsTheOlderSoundPlaying_WhenTheTrackIsFull()
		{
			this.RunWithSound("FullTrack", 1, (audioService, track, sound) =>
			{
				var first = audioService.Play(sound, isLooped: true);

				var second = audioService.Play(sound);

				Assert.NotNull(first);
				Assert.Null(second);
				Assert.True(first.IsPlaying);
				audioService.Stop(first);
			});
		}

		[SkippableFact]
		public void Play_PlaysAgain_OnceTheSoundOnAFullTrackIsStopped()
		{
			this.RunWithSound("FreedTrack", 1, (audioService, track, sound) =>
			{
				var first = audioService.Play(sound, isLooped: true)!;
				audioService.Stop(first);

				var second = audioService.Play(sound, isLooped: true);

				Assert.False(first.IsPlaying);
				Assert.NotNull(second);
				audioService.Stop(second);
			});
		}

		[SkippableFact]
		public void Play_MultipliesTheSoundVolume_ByTheTrackVolume()
		{
			this.RunWithSound("HalfTrack", null, (audioService, track, sound) =>
			{
				audioService.SetTrackVolume(track.Type, 0.5f);
				sound.Volume = 0.5f;

				var playback = audioService.Play(sound, isLooped: true)!;

				Assert.Equal(0.25f, playback.Instance.Volume, 3);
				audioService.Stop(playback);
			});
		}

		[SkippableFact]
		public void SetTrackVolume_ChangesTheVolume_OfSoundsAlreadyPlaying()
		{
			this.RunWithSound("ChangingTrack", null, (audioService, track, sound) =>
			{
				var playback = audioService.Play(sound, isLooped: true)!;

				audioService.SetTrackVolume(track.Type, 0.3f);

				Assert.Equal(0.3f, playback.Instance.Volume, 3);
				audioService.Stop(playback);
			});
		}

		[SkippableFact]
		public void SetTrackMuted_SilencesSoundsAlreadyPlaying_AndRestoresThemWhenUnmuted()
		{
			this.RunWithSound("MutedTrack", null, (audioService, track, sound) =>
			{
				var playback = audioService.Play(sound, isLooped: true)!;

				audioService.SetTrackMuted(track.Type, true);
				var mutedVolume = playback.Instance.Volume;
				audioService.SetTrackMuted(track.Type, false);

				Assert.Equal(0f, mutedVolume);
				Assert.Equal(1f, playback.Instance.Volume, 3);
				Assert.True(playback.IsPlaying);
				audioService.Stop(playback);
			});
		}

		[SkippableFact]
		public void Stop_StopsAndFreesThePlayback()
		{
			this.RunWithSound("StoppedTrack", null, (audioService, track, sound) =>
			{
				var playback = audioService.Play(sound, isLooped: true)!;

				audioService.Stop(playback);

				Assert.False(playback.IsPlaying);
				Assert.True(playback.Instance.IsDisposed);
			});
		}
	}
}
