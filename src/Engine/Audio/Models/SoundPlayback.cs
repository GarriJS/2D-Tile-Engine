using Microsoft.Xna.Framework.Audio;

namespace Engine.Audio.Models
{
	/// <summary>
	/// Represents one play of a simple sound, given back by the audio service so the sound can be stopped. A one-shot sound
	/// can ignore it; a looped sound needs it, as only stopping ends a loop.
	/// </summary>
	/// <remarks>
	/// Only the engine creates playbacks and sets their members, as the audio service owns the instance: replacing it would
	/// leave the old one playing and never freed.
	/// </remarks>
	public sealed class SoundPlayback
	{
		/// <summary>
		/// Creates a playback. Only the audio service creates them.
		/// </summary>
		internal SoundPlayback()
		{
		}

		/// <summary>
		/// Gets the simple sound being played, whose volume the audio service applies again when its track changes.
		/// </summary>
		public SimpleSound Sound { get; internal init; } = null!;

		/// <summary>
		/// Gets the sound effect instance playing it. The audio service owns it and disposes it once it stops. Its volume is
		/// set by the audio service from the sound and the track, so a volume set on it directly is overwritten when the track
		/// changes.
		/// </summary>
		public SoundEffectInstance Instance { get; internal init; } = null!;

		/// <summary>
		/// Gets a value indicating whether the sound is still playing.
		/// </summary>
		public bool IsPlaying { get => (false == this.Instance.IsDisposed) && (SoundState.Playing == this.Instance.State); }
	}
}
