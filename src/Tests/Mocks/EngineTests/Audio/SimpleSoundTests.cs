using static EngineTests.Audio.AudioTestHelpers;

namespace EngineTests.Audio
{
	public sealed class SimpleSoundTests
	{
		[Fact]
		public void TryGetSoundToPlay_GivesItself()
		{
			var simpleSound = CreateSimpleSound("jump");

			var found = simpleSound.TryGetSoundToPlay(out var result);

			Assert.True(found);
			Assert.Same(simpleSound, result);
		}

		[Fact]
		public void TryGetSoundToPlay_IgnoresTheCue()
		{
			var simpleSound = CreateSimpleSound("jump");

			var withCue = simpleSound.TryGetSoundToPlay(JumpCue, out var resultWithCue);
			var withoutCue = simpleSound.TryGetSoundToPlay(null, out var resultWithoutCue);

			Assert.True(withCue);
			Assert.True(withoutCue);
			Assert.Same(simpleSound, resultWithCue);
			Assert.Same(simpleSound, resultWithoutCue);
		}
	}
}
