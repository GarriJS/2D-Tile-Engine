using Engine.Audio.Models;
using static EngineTests.Audio.AudioTestHelpers;

namespace EngineTests.Audio
{
	public sealed class CuedSoundTests
	{
		[Fact]
		public void TryGetSoundToPlay_GivesTheSoundForTheCue()
		{
			var jump = CreateSimpleSound("jump");
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = jump, [HurtCue] = CreateSimpleSound("hurt") } };

			var found = cuedSound.TryGetSoundToPlay(JumpCue, out var result);

			Assert.True(found);
			Assert.Same(jump, result);
		}

		[Fact]
		public void TryGetSoundToPlay_FindsTheCue_WithARebuiltCue()
		{
			var jump = CreateSimpleSound("jump");
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = jump } };

			var found = cuedSound.TryGetSoundToPlay(new SoundCueType { Name = "Jump" }, out var result);

			Assert.True(found);
			Assert.Same(jump, result);
		}

		[Fact]
		public void TryGetSoundToPlay_LetsTheCuesClipChoose()
		{
			var step = CreateSimpleSound("step");
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = new SoundVariants { Sounds = [step], RandomState = 1 } } };

			var found = cuedSound.TryGetSoundToPlay(JumpCue, out var result);

			Assert.True(found);
			Assert.Same(step, result);
		}

		[Fact]
		public void TryGetSoundToPlay_GivesNone_WithoutACue()
		{
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = CreateSimpleSound("jump") } };

			var found = cuedSound.TryGetSoundToPlay(null, out var result);

			Assert.False(found);
			Assert.Null(result);
		}

		[Fact]
		public void TryGetSoundToPlay_GivesNone_ForACueItHasNoSoundFor()
		{
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = CreateSimpleSound("jump") } };

			var found = cuedSound.TryGetSoundToPlay(HurtCue, out var result);

			Assert.False(found);
			Assert.Null(result);
		}

		[Fact]
		public void TryGetSoundToPlay_GivesNone_WhenTheCuesClipHasNone()
		{
			var cuedSound = new CuedSound { Sounds = new() { [JumpCue] = new EmptySoundClip() } };

			var found = cuedSound.TryGetSoundToPlay(JumpCue, out var result);

			Assert.False(found);
			Assert.Null(result);
		}
	}
}
