using Engine.Audio.Models;
using Engine.Audio.Services;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Moq;
using static EngineTests.Audio.AudioTestHelpers;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Audio
{
	// These tests stop before a sound effect instance is made, as that needs the audio system. Playing, the voice limit and
	// the track volume on playing sounds are covered by the integration tests.
	public sealed class AudioServiceTests
	{
		private static AudioService CreateService(Mock<ILoggingService> loggingService)
		{
			var result = new AudioService(loggingService.Object);

			return result;
		}

		private static void VerifyLogged(Mock<ILoggingService> loggingService, LogLevel level, string text)
		{
			loggingService.Verify(e => e.Log(level, nameof(AudioService), It.Is<string>(m => m.Contains(text))), Times.Once);
		}

		[Fact]
		public void Play_LogsAndPlaysNothing_WhenACuedSoundIsPlayedWithoutACue()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = CreateSimpleSound("jump") } };

			var result = service.Play(cuedSound);

			Assert.Null(result);
			VerifyLogged(loggingService, LogLevel.Warn, "A CuedSound had no sound to play without a cue");
		}

		[Fact]
		public void Play_LogsAndPlaysNothing_WhenACuedSoundHasNoSoundForTheCue()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = CreateSimpleSound("jump") } };

			var result = service.Play(cuedSound, HurtCue);

			Assert.Null(result);
			VerifyLogged(loggingService, LogLevel.Warn, "A CuedSound had no sound to play for the cue 'Hurt'");
		}

		[Fact]
		public void Play_GoesOnToTheSoundForTheCue_WithARebuiltCue()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = CreateSimpleSound("jump"), [HurtCue] = CreateSimpleSound("hurt") } };

			// No track was added, so the message about the missing track names the sound the cue picked.
			var result = service.Play(cuedSound, new SoundCueType { Name = "Jump" });

			Assert.Null(result);
			VerifyLogged(loggingService, LogLevel.Warn, "'jump'");
			loggingService.Verify(e => e.Log(It.IsAny<LogLevel>(), It.IsAny<string>(), It.Is<string>(m => m.Contains("'hurt'"))), Times.Never);
		}

		[Fact]
		public void Play_IgnoresTheCue_ForASoundClip()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);

			var result = service.Play(CreateSimpleSound("jump"), HurtCue);

			Assert.Null(result);
			VerifyLogged(loggingService, LogLevel.Warn, "'jump'");
		}

		[Fact]
		public void Play_LogsAndPlaysNothing_ForSoundVariantsWithNoSounds()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);

			var result = service.Play(new SoundVariants { Sounds = [], RandomState = 1 });

			Assert.Null(result);
			VerifyLogged(loggingService, LogLevel.Warn, "A SoundVariants had no sound to play without a cue");
		}

		[Fact]
		public void Play_LogsAndPlaysNothing_WhenTheTrackWasNeverAdded()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);

			var result = service.Play(CreateSimpleSound("jump"));

			Assert.Null(result);
			VerifyLogged(loggingService, LogLevel.Warn, "'World', which was never added");
		}

		[Fact]
		public void Play_LogsAtDebugAndPlaysNothing_WhenTheTrackIsFull()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);
			_ = service.AddTrack(CreateTrack(maxVoices: 0));

			var result = service.Play(CreateSimpleSound("jump"));

			Assert.Null(result);
			VerifyLogged(loggingService, LogLevel.Debug, "'World' is full");
		}

		[Fact]
		public void Play_FindsTheTrack_ByARebuiltTrackType()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);
			_ = service.AddTrack(CreateTrack(maxVoices: 0));

			// A full track shows the track was found, as a missing one would be logged as never added.
			_ = service.Play(CreateSimpleSound("jump", new AudioTrackType { Name = "World" }));

			VerifyLogged(loggingService, LogLevel.Debug, "is full");
		}

		[Fact]
		public void Play_LogsAndPlaysNothing_ForAProjectsClipThatChoosesNothing()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);

			var withoutCue = service.Play(new EmptySoundClip());
			var withCue = service.Play(new EmptySoundClip(), JumpCue);

			Assert.Null(withoutCue);
			Assert.Null(withCue);
			VerifyLogged(loggingService, LogLevel.Warn, "EmptySoundClip had no sound to play without a cue");
			VerifyLogged(loggingService, LogLevel.Warn, "EmptySoundClip had no sound to play for the cue 'Jump'");
		}

		[Fact]
		public void AddTrack_ReturnsFalseAndLogs_ForATrackTypeAlreadyAdded()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);

			var first = service.AddTrack(CreateTrack());
			var second = service.AddTrack(CreateTrack());

			Assert.True(first);
			Assert.False(second);
			VerifyLogged(loggingService, LogLevel.Warn, "already added");
		}

		[Theory]
		[InlineData(0.5f, 0.5f)]
		[InlineData(2f, 1f)]
		[InlineData(-1f, 0f)]
		public void SetTrackVolume_SetsTheVolume_KeptBetweenZeroAndOne(float volume, float expected)
		{
			var service = CreateService(CreateLoggingService());
			var track = CreateTrack();
			_ = service.AddTrack(track);

			service.SetTrackVolume(WorldTrack, volume);

			Assert.Equal(expected, track.Volume);
		}

		[Fact]
		public void SetTrackMuted_MutesTheTrack()
		{
			var service = CreateService(CreateLoggingService());
			var track = CreateTrack();
			_ = service.AddTrack(track);

			service.SetTrackMuted(WorldTrack, true);

			Assert.True(track.IsMuted);
		}

		[Fact]
		public void SetTrackVolume_LogsAndChangesNothing_ForATrackNeverAdded()
		{
			var loggingService = CreateLoggingService();
			var service = CreateService(loggingService);

			service.SetTrackVolume(WorldTrack, 0.5f);
			service.SetTrackMuted(WorldTrack, true);

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(AudioService), It.Is<string>(m => m.Contains("never added"))), Times.Exactly(2));
		}
	}
}
