using Engine.Audio.Models;
using Engine.Audio.Models.Contracts;
using Engine.DiskModels.Audio.Abstract;
using System.Diagnostics.CodeAnalysis;

namespace EngineTests.Audio
{
	/// <summary>
	/// Represents a project's own sound clip that never has a sound to play.
	/// </summary>
	public sealed class EmptySoundClip : IAmASoundClip
	{
		public bool TryGetSoundToPlay([NotNullWhen(true)] out SimpleSound? sound)
		{
			sound = null;

			return false;
		}

		public bool TryGetSoundToPlay(SoundCueType? cue, [NotNullWhen(true)] out SimpleSound? sound)
		{
			sound = null;

			return false;
		}

		public SoundBaseModel ToModel()
		{
			var result = new UnknownSoundModel();

			return result;
		}
	}
}
