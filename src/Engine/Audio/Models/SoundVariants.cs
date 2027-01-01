using Engine.Audio.Models.Contracts;
using Engine.DiskModels.Audio;
using Engine.DiskModels.Audio.Abstract;
using Engine.RunTime;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Audio.Models
{
	/// <summary>
	/// Represents several versions of one sound, such as footsteps, so repeats don't sound the same. One is picked at random
	/// each time it plays.
	/// </summary>
	public sealed class SoundVariants : IAmASoundClip
	{
		/// <summary>
		/// Gets or sets the sounds to pick from.
		/// </summary>
		public required SimpleSound[] Sounds { get; set; }

		/// <summary>
		/// Gets or sets the state of the sound variants' own random numbers, which pick the sound each time they play.
		/// </summary>
		/// <remarks>
		/// The state is plain data, like an animation's, so the sound variants need no service, and playing one never changes
		/// another's picks. The same state always gives the same picks, and a state of zero works like any other.
		/// </remarks>
		public required uint RandomState { get; set; }

		/// <inheritdoc />
		/// <remarks>Picks one of the sounds at random, stepping the random state. Sound variants with no sounds give none.</remarks>
		public bool TryGetSoundToPlay([NotNullWhen(true)] out SimpleSound? sound)
		{
			if (0 == this.Sounds.Length)
			{
				sound = null;

				return false;
			}

			var randomState = this.RandomState;
			var index = XorShiftRandom.GetRandomInt(ref randomState, 0, this.Sounds.Length - 1);
			this.RandomState = randomState;
			sound = this.Sounds[index];

			return true;
		}

		/// <inheritdoc />
		/// <remarks>Ignores the cue and picks one of the sounds at random.</remarks>
		public bool TryGetSoundToPlay(SoundCueType? cue, [NotNullWhen(true)] out SimpleSound? sound)
		{
			var result = this.TryGetSoundToPlay(out sound);

			return result;
		}

		/// <inheritdoc />
		public SoundBaseModel ToModel()
		{
			var soundModels = new SimpleSoundModel[this.Sounds.Length];

			for (var index = 0; index < this.Sounds.Length; index++)
				soundModels[index] = (SimpleSoundModel)this.Sounds[index].ToModel();

			var result = new SoundVariantsModel
			{
				Sounds = soundModels,
			};

			return result;
		}
	}
}
