using Engine.Audio.Models;
using static EngineTests.Audio.AudioTestHelpers;

namespace EngineTests.Audio
{
	public sealed class SoundVariantsTests
	{
		private static SoundVariants CreateSoundVariants(uint randomState)
		{
			var result = new SoundVariants
			{
				Sounds = [CreateSimpleSound("step1"), CreateSimpleSound("step2"), CreateSimpleSound("step3")],
				RandomState = randomState,
			};

			return result;
		}

		private static List<string> GetPicks(SoundVariants soundVariants, int count)
		{
			var result = new List<string>();

			for (var index = 0; index < count; index++)
			{
				_ = soundVariants.TryGetSoundToPlay(out var sound);
				result.Add(sound!.SoundEffectName);
			}

			return result;
		}

		[Fact]
		public void TryGetSoundToPlay_GivesOneOfItsSounds()
		{
			var soundVariants = CreateSoundVariants(12345);

			var found = soundVariants.TryGetSoundToPlay(out var result);

			Assert.True(found);
			Assert.Contains(result, soundVariants.Sounds);
		}

		[Fact]
		public void TryGetSoundToPlay_GivesNone_WhenThereAreNoSounds()
		{
			var soundVariants = new SoundVariants { Sounds = [], RandomState = 1 };

			var found = soundVariants.TryGetSoundToPlay(out var result);

			Assert.False(found);
			Assert.Null(result);
		}

		[Fact]
		public void TryGetSoundToPlay_StepsTheRandomState()
		{
			var soundVariants = CreateSoundVariants(12345);

			_ = soundVariants.TryGetSoundToPlay(out _);

			Assert.NotEqual(12345u, soundVariants.RandomState);
		}

		[Fact]
		public void TryGetSoundToPlay_PicksTheSameSounds_ForTheSameRandomState()
		{
			var first = CreateSoundVariants(777);
			var second = CreateSoundVariants(777);

			var firstPicks = GetPicks(first, 20);
			var secondPicks = GetPicks(second, 20);

			Assert.Equal(firstPicks, secondPicks);
		}

		[Theory]
		[InlineData(0u)]
		[InlineData(1u)]
		[InlineData(uint.MaxValue)]
		public void TryGetSoundToPlay_PicksEverySound_OverManyPlays(uint randomState)
		{
			var soundVariants = CreateSoundVariants(randomState);

			var picks = GetPicks(soundVariants, 100);

			Assert.Equal(["step1", "step2", "step3"], picks.Distinct().Order());
		}

		[Fact]
		public void TryGetSoundToPlay_IgnoresTheCue()
		{
			var withCue = CreateSoundVariants(99);
			var withoutCue = CreateSoundVariants(99);

			_ = withCue.TryGetSoundToPlay(JumpCue, out var resultWithCue);
			_ = withoutCue.TryGetSoundToPlay(out var resultWithoutCue);

			Assert.Equal(resultWithoutCue!.SoundEffectName, resultWithCue!.SoundEffectName);
		}
	}
}
