using Engine.Audio.Models.Contracts;
using Engine.DiskModels.Audio;
using Engine.DiskModels.Audio.Abstract;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Audio.Models
{
	/// <summary>
	/// Represents the sounds something makes for different things that happen, such as jumping or getting hurt, looked up by
	/// cue when it plays. It keeps no current cue, so sounds for several cues can play at once.
	/// </summary>
	public sealed class CuedSound : IAmASound
	{
		/// <summary>
		/// Gets or sets the sound for each cue.
		/// </summary>
		public required Dictionary<SoundCueType, IAmASoundClip> Sounds { get; set; }

		/// <inheritdoc />
		/// <remarks>Looks the cue up and lets its clip choose. Without a cue, or with a cue it has no sound for, it gives none.</remarks>
		public bool TryGetSoundToPlay(SoundCueType? cue, [NotNullWhen(true)] out SimpleSound? sound)
		{
			if ((cue is null) ||
				(false == this.Sounds.TryGetValue(cue, out var clip)))
			{
				sound = null;

				return false;
			}

			var result = clip.TryGetSoundToPlay(out sound);

			return result;
		}

		/// <inheritdoc />
		public SoundBaseModel ToModel()
		{
			var entryModels = new List<CuedSoundEntryModel>(this.Sounds.Count);

			foreach (var (cue, sound) in this.Sounds)
			{
				var soundModel = sound.ToModel();
				var entryModel = new CuedSoundEntryModel
				{
					Cue = cue.Name,
					Sound = soundModel,
				};

				entryModels.Add(entryModel);
			}

			var entries = entryModels.ToArray();
			var result = new CuedSoundModel
			{
				Entries = entries,
			};

			return result;
		}
	}
}
