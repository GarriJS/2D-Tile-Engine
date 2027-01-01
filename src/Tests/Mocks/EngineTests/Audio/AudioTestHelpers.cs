using Engine.Audio.Models;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Microsoft.Xna.Framework.Audio;
using Moq;
using System.Runtime.CompilerServices;

namespace EngineTests.Audio
{
	internal static class AudioTestHelpers
	{
		internal static readonly AudioTrackType WorldTrack = new() { Name = "World" };

		internal static readonly SoundCueType JumpCue = new() { Name = "Jump" };

		internal static readonly SoundCueType HurtCue = new() { Name = "Hurt" };

		private delegate bool TryCheckoutCallback(string assetName, object holder, out SoundEffectAsset? asset);

		internal static SoundEffect CreateSoundEffect()
		{
			// A sound effect needs the audio system to be created, which these tests do not have, and they never play it.
			var result = (SoundEffect)RuntimeHelpers.GetUninitializedObject(typeof(SoundEffect));

			return result;
		}

		internal static SimpleSound CreateSimpleSound(string soundEffectName, AudioTrackType? track = null)
		{
			var result = new SimpleSound
			{
				SoundEffectName = soundEffectName,
				SoundEffect = CreateSoundEffect(),
				Track = track ?? WorldTrack,
				Volume = 1,
				Pitch = 0,
			};

			return result;
		}

		internal static AudioTrack CreateTrack(AudioTrackType? trackType = null, int? maxVoices = null)
		{
			var result = new AudioTrack
			{
				Type = trackType ?? WorldTrack,
				Volume = 1,
				IsMuted = false,
				MaxVoices = maxVoices,
			};

			return result;
		}

		internal static Mock<IAssetService> CreateAssetService(List<object> holders, params string[] soundEffectNames)
		{
			var soundEffect = CreateSoundEffect();
			var result = new Mock<IAssetService>();
			result.Setup(e => e.TryCheckout<SoundEffectAsset>(It.IsAny<string>(), It.IsAny<object>(), out It.Ref<SoundEffectAsset?>.IsAny))
				  .Returns(new TryCheckoutCallback((assetName, holder, out asset) =>
				  {
					  if (false == soundEffectNames.Contains(assetName))
					  {
						  asset = null;

						  return false;
					  }

					  holders.Add(holder);
					  asset = new SoundEffectAsset { SoundEffect = soundEffect };

					  return true;
				  }));

			return result;
		}
	}
}
