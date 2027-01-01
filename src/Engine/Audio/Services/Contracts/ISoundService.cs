using Engine.Audio.Models.Contracts;
using Engine.DiskModels.Audio.Abstract;
using System;

namespace Engine.Audio.Services.Contracts
{
	/// <summary>
	/// Builds simple sounds, sound variants and cued sounds from their models. Each simple sound checks out its own sound
	/// effect, so the sound effect stays loaded for as long as the sound is alive.
	/// </summary>
	public interface ISoundService
	{
		/// <summary>
		/// Gets the sound from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The sound.</returns>
		/// <remarks>Every failure but a null model is logged as an error before it is thrown.</remarks>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of sound the service can build, a simple sound has no sound effect name or
		/// track, no sound effect with a simple sound's name is registered, sound variants have no sounds or a missing one, or
		/// a cued sound has a missing entry, an entry without a cue or sound, or the same cue twice.
		/// </exception>
		/// <exception cref="InvalidCastException">Thrown when a cued sound's entry holds a cued sound.</exception>
		public IAmASound GetSoundFromModel(SoundBaseModel model);

		/// <summary>
		/// Gets the sound from the model.
		/// </summary>
		/// <typeparam name="T">The type of sound.</typeparam>
		/// <param name="model">The model.</param>
		/// <returns>The sound.</returns>
		/// <remarks>Every failure but a null model is logged as an error before it is thrown.</remarks>
		/// <exception cref="ArgumentNullException">Thrown when the model is null.</exception>
		/// <exception cref="ArgumentException">
		/// Thrown when the model is not a kind of sound the service can build, a simple sound has no sound effect name or
		/// track, no sound effect with a simple sound's name is registered, sound variants have no sounds or a missing one, or
		/// a cued sound has a missing entry, an entry without a cue or sound, or the same cue twice.
		/// </exception>
		/// <exception cref="InvalidCastException">
		/// Thrown when the model builds a sound that is not of the type, or a cued sound's entry holds a cued sound.
		/// </exception>
		public T GetSoundFromModel<T>(SoundBaseModel model) where T : IAmASound;
	}
}
