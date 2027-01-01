using Engine.Audio.Models;
using Engine.Audio.Models.Contracts;
using Engine.Audio.Services.Contracts;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Audio;
using Engine.DiskModels.Audio.Abstract;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework.Audio;
using System;
using System.Collections.Generic;

namespace Engine.Audio.Services
{
	/// <summary>
	/// Builds sounds, checking out each simple sound's sound effect with the simple sound as the holder.
	/// </summary>
	/// <param name="assetService">The asset service.</param>
	/// <param name="randomService">The random service, which seeds the random state of sound variants.</param>
	/// <param name="loggingService">The logging service, which explains why a model could not be built.</param>
	public sealed class SoundService(IAssetService assetService, IRandomService randomService, ILoggingService loggingService) : ISoundService
	{
		private readonly IAssetService _assetService = assetService;
		private readonly IRandomService _randomService = randomService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <inheritdoc />
		public IAmASound GetSoundFromModel(SoundBaseModel model)
		{
			var result = this.GetSoundFromModel<IAmASound>(model);

			return result;
		}

		/// <inheritdoc />
		public T GetSoundFromModel<T>(SoundBaseModel model) where T : IAmASound
		{
			ArgumentNullException.ThrowIfNull(model);

			IAmASound sound;

			if (model is SimpleSoundModel simpleSoundModel)
				sound = this.GetSimpleSoundFromModel(simpleSoundModel);
			else if (model is SoundVariantsModel soundVariantsModel)
				sound = this.GetSoundVariantsFromModel(soundVariantsModel);
			else if (model is CuedSoundModel cuedSoundModel)
				sound = this.GetCuedSoundFromModel(cuedSoundModel);
			else
			{
				var modelTypeName = model.GetType().Name;

				throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException($"No sound can be built from a {modelTypeName}.", nameof(model)));
			}

			if (sound is not T result)
				throw this._loggingService.LogAsError(nameof(SoundService), new InvalidCastException($"A {model.GetType().Name} builds a {sound.GetType().Name}, which is not the {typeof(T).Name} asked for."));

			return result;
		}

		/// <summary>
		/// Gets a simple sound from the model, on its track, then checks its sound effect out.
		/// </summary>
		/// <param name="model">The simple sound model.</param>
		/// <returns>The simple sound.</returns>
		/// <exception cref="ArgumentException">
		/// Thrown when the model has no sound effect name or track, or its sound effect is not registered.
		/// </exception>
		private SimpleSound GetSimpleSoundFromModel(SimpleSoundModel model)
		{
			if (true == string.IsNullOrWhiteSpace(model.SoundEffectName))
				throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException("Simple sound does not have a sound effect name.", nameof(model)));

			if (true == string.IsNullOrWhiteSpace(model.Track))
				throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException($"Simple sound '{model.SoundEffectName}' does not have a track.", nameof(model)));

			var track = new AudioTrackType
			{
				Name = model.Track,
			};
			var sound = new SimpleSound
			{
				SoundEffectName = model.SoundEffectName,
				SoundEffect = null!,
				Track = track,
				Volume = model.Volume,
				Pitch = model.Pitch,
			};

			// The sound is the holder that keeps its sound effect loaded, so the sound effect can only be checked out once it exists.
			sound.SoundEffect = this.GetSoundEffect(model.SoundEffectName, sound);

			return sound;
		}

		/// <summary>
		/// Gets sound variants from the model, with a random state seeded from the random service.
		/// </summary>
		/// <param name="model">The sound variants model.</param>
		/// <returns>The sound variants.</returns>
		/// <exception cref="ArgumentException">Thrown when the model has no sounds or a missing one, or a sound can't be built.</exception>
		private SoundVariants GetSoundVariantsFromModel(SoundVariantsModel model)
		{
			if ((model.Sounds is null) ||
				(0 == model.Sounds.Length))
				throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException("Sound variants need at least one sound.", nameof(model)));

			var sounds = new SimpleSound[model.Sounds.Length];

			for (var index = 0; index < model.Sounds.Length; index++)
			{
				var soundModel = model.Sounds[index];

				if (soundModel is null)
					throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException("Sound variants have a missing sound.", nameof(model)));

				sounds[index] = this.GetSimpleSoundFromModel(soundModel);
			}

			// Seeded once from the service, so all randomness starts there while the sound variants keep their own state as data.
			var randomState = unchecked((uint)this._randomService.GetRandomInt(int.MinValue, int.MaxValue));
			var result = new SoundVariants
			{
				Sounds = sounds,
				RandomState = randomState,
			};

			return result;
		}

		/// <summary>
		/// Gets a cued sound from the model, building each entry's sound as a sound clip.
		/// </summary>
		/// <param name="model">The cued sound model.</param>
		/// <returns>The cued sound.</returns>
		/// <exception cref="ArgumentException">
		/// Thrown when an entry is missing, has no cue or sound, or repeats a cue, or a sound can't be built.
		/// </exception>
		/// <exception cref="InvalidCastException">Thrown when an entry holds a cued sound.</exception>
		private CuedSound GetCuedSoundFromModel(CuedSoundModel model)
		{
			var sounds = new Dictionary<SoundCueType, IAmASoundClip>();

			foreach (var entryModel in model.Entries ?? [])
			{
				if (entryModel is null)
					throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException("Cued sound has a missing entry.", nameof(model)));

				if (true == string.IsNullOrWhiteSpace(entryModel.Cue))
					throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException("Cued sound has an entry without a cue.", nameof(model)));

				if (entryModel.Sound is null)
					throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException($"Cued sound entry '{entryModel.Cue}' does not have a sound.", nameof(model)));

				var cue = new SoundCueType
				{
					Name = entryModel.Cue,
				};

				if (true == sounds.ContainsKey(cue))
					throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException($"Cued sound has the cue '{entryModel.Cue}' more than once.", nameof(model)));

				var sound = this.GetSoundFromModel<IAmASoundClip>(entryModel.Sound);
				sounds.Add(cue, sound);
			}

			var result = new CuedSound
			{
				Sounds = sounds,
			};

			return result;
		}

		/// <summary>
		/// Checks the sound effect out for the holder.
		/// </summary>
		/// <param name="soundEffectName">The sound effect name.</param>
		/// <param name="holder">The simple sound using the sound effect.</param>
		/// <returns>The sound effect.</returns>
		/// <exception cref="ArgumentException">Thrown when no sound effect by the name is registered.</exception>
		private SoundEffect GetSoundEffect(string soundEffectName, object holder)
		{
			if (false == this._assetService.TryCheckout<SoundEffectAsset>(soundEffectName, holder, out var soundEffectAsset))
				throw this._loggingService.LogAsError(nameof(SoundService), new ArgumentException($"No sound effect named '{soundEffectName}' is registered.", nameof(soundEffectName)));

			var result = soundEffectAsset.SoundEffect;

			return result;
		}
	}
}
