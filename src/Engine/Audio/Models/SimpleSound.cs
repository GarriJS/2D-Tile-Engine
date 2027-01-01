using Engine.Audio.Models.Contracts;
using Engine.DiskModels.Audio;
using Engine.DiskModels.Audio.Abstract;
using Microsoft.Xna.Framework.Audio;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Audio.Models
{
	/// <summary>
	/// Represents one sound effect played on a track. It is the only kind of sound with a track, so a cued sound can hold
	/// sounds that play on different tracks.
	/// </summary>
	public sealed class SimpleSound : IAmASoundClip
	{
		/// <summary>
		/// Gets or sets the name the sound effect is registered under, which is what the sound saves.
		/// </summary>
		public required string SoundEffectName { get; set; }

		/// <summary>
		/// Gets or sets the sound effect, checked out with the sound as its holder, so it stays loaded while the sound is
		/// alive.
		/// </summary>
		public required SoundEffect SoundEffect { get; set; }

		/// <summary>
		/// Gets or sets the track the sound plays on.
		/// </summary>
		public required AudioTrackType Track { get; set; }

		/// <summary>
		/// Gets or sets the volume, from 0 to 1, before the track's volume is applied.
		/// </summary>
		public required float Volume { get; set; }

		/// <summary>
		/// Gets or sets the pitch, from -1 (an octave down) to 1 (an octave up), where 0 is unchanged.
		/// </summary>
		public required float Pitch { get; set; }

		/// <inheritdoc />
		/// <remarks>Always gives the simple sound itself.</remarks>
		public bool TryGetSoundToPlay([NotNullWhen(true)] out SimpleSound? sound)
		{
			sound = this;

			return true;
		}

		/// <inheritdoc />
		/// <remarks>Ignores the cue and gives the simple sound itself.</remarks>
		public bool TryGetSoundToPlay(SoundCueType? cue, [NotNullWhen(true)] out SimpleSound? sound)
		{
			var result = this.TryGetSoundToPlay(out sound);

			return result;
		}

		/// <inheritdoc />
		public SoundBaseModel ToModel()
		{
			var result = new SimpleSoundModel
			{
				SoundEffectName = this.SoundEffectName,
				Track = this.Track.Name,
				Volume = this.Volume,
				Pitch = this.Pitch,
			};

			return result;
		}
	}
}
