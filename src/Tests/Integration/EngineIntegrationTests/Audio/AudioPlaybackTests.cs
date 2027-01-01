using Engine.Audio.Models;
using Engine.Audio.Services;
using Engine.Audio.Services.Contracts;
using Engine.Debugging.Services.Contracts;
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
		/// How long a sound that is meant to finish on its own plays for.
		/// </summary>
		private const int ShortSoundMilliseconds = 50;

		/// <summary>
		/// How long a test waits for a short sound to finish before it fails.
		/// </summary>
		private static readonly TimeSpan FinishTimeout = TimeSpan.FromSeconds(5);

		/// <summary>
		/// Creates silence, or null when the machine has no audio device.
		/// </summary>
		/// <param name="durationInMilliseconds">How long the silence lasts.</param>
		/// <returns>The sound effect, or null.</returns>
		private static SoundEffect? TryCreateSoundEffect(int durationInMilliseconds)
		{
			try
			{
				// Two bytes a sample, as the buffer is 16-bit mono.
				var sampleCount = SampleRate * durationInMilliseconds / 1000;
				var buffer = new byte[sampleCount * 2];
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
		/// <param name="durationInMilliseconds">How long the sound lasts.</param>
		private void RunWithSound(string trackName, int? maxVoices, Action<IAudioService, AudioTrack, SimpleSound> work, int durationInMilliseconds = 1000)
		{
			engineHost.SkipIfUnavailable();

			var soundEffect = engineHost.Invoke(e => TryCreateSoundEffect(durationInMilliseconds));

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

		[SkippableFact]
		public void SetMasterVolume_SetsTheMasterVolume_KeptBetweenZeroAndOne()
		{
			this.RunWithSound("MasterTrack", null, (audioService, track, sound) =>
			{
				var originalVolume = SoundEffect.MasterVolume;

				try
				{
					audioService.SetMasterVolume(0.4f);
					var setVolume = SoundEffect.MasterVolume;
					audioService.SetMasterVolume(2);
					var highVolume = SoundEffect.MasterVolume;
					audioService.SetMasterVolume(-1);
					var lowVolume = SoundEffect.MasterVolume;

					Assert.Equal(0.4f, setVolume, 3);
					Assert.Equal(1f, highVolume);
					Assert.Equal(0f, lowVolume);
				}
				finally
				{
					SoundEffect.MasterVolume = originalVolume;
				}
			});
		}

		[SkippableFact]
		public void Play_FreesASoundThatFinishedOnItsOwn_SoAFullTrackPlaysAgain()
		{
			this.RunWithSound("FinishedTrack", 1, (audioService, track, sound) =>
			{
				var first = audioService.Play(sound)!;
				var finished = SpinWait.SpinUntil(() => false == first.IsPlaying, FinishTimeout);

				var second = audioService.Play(sound, isLooped: true);

				Assert.True(finished);
				Assert.True(first.Instance.IsDisposed);
				Assert.NotNull(second);
				audioService.Stop(second);
			}, ShortSoundMilliseconds);
		}

		[SkippableFact]
		public void Play_FreesFinishedSounds_OnOtherTracks()
		{
			this.RunWithSound("QuietTrack", null, (audioService, track, sound) =>
			{
				var otherTrackType = new AudioTrackType { Name = "BusyTrack" };
				var otherTrack = new AudioTrack
				{
					Type = otherTrackType,
					Volume = 1,
					IsMuted = false,
					MaxVoices = null,
				};
				var otherSound = new SimpleSound
				{
					SoundEffectName = sound.SoundEffectName,
					SoundEffect = sound.SoundEffect,
					Track = otherTrackType,
					Volume = 1,
					Pitch = 0,
				};
				_ = audioService.AddTrack(otherTrack);
				var first = audioService.Play(sound)!;
				var finished = SpinWait.SpinUntil(() => false == first.IsPlaying, FinishTimeout);

				var second = audioService.Play(otherSound, isLooped: true)!;

				Assert.True(finished);
				Assert.True(first.Instance.IsDisposed);
				audioService.Stop(second);
			}, ShortSoundMilliseconds);
		}

		[SkippableFact]
		public void Dispose_StopsAndFreesEverySound_StillPlaying()
		{
			engineHost.SkipIfUnavailable();

			// Its own audio service, as disposing the engine's would break the tests that follow.
			var loggingService = engineHost.Invoke(e => e.Services.GetRequiredService<ILoggingService>());

			this.RunWithSound("DisposedTrack", null, (engineAudioService, track, sound) =>
			{
				var audioService = new AudioService(loggingService);
				_ = audioService.AddTrack(track);
				var first = audioService.Play(sound, isLooped: true)!;
				var second = audioService.Play(sound, isLooped: true)!;

				audioService.Dispose();

				Assert.False(first.IsPlaying);
				Assert.False(second.IsPlaying);
				Assert.True(first.Instance.IsDisposed);
				Assert.True(second.Instance.IsDisposed);
			});
		}
	}
}
