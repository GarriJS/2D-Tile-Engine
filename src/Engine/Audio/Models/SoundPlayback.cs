using Microsoft.Xna.Framework.Audio;

namespace Engine.Audio.Models
{
	/// <summary>
	/// Represents one play of a simple sound, given back by the audio service so the sound can be stopped. A one-shot sound
	/// can ignore it; a looped sound needs it, as only stopping ends a loop.
	/// </summary>
	public sealed class SoundPlayback
	{
		/// <summary>
		/// Gets or sets the simple sound being played, whose volume the audio service applies again when its track changes.
		/// </summary>
		public required SimpleSound Sound { get; set; }

		/// <summary>
		/// Gets or sets the sound effect instance playing it. The audio service owns it and disposes it once it stops.
		/// </summary>
		public required SoundEffectInstance Instance { get; set; }

		/// <summary>
		/// Gets a value indicating whether the sound is still playing.
		/// </summary>
		public bool IsPlaying { get => (false == this.Instance.IsDisposed) && (SoundState.Playing == this.Instance.State); }
	}
}
