namespace Engine.Audio.Models
{
	/// <summary>
	/// Represents the settings of one track, which every sound on it shares. Once the track is added to the audio service,
	/// change its volume and mute through the service, which also updates the sounds already playing on it.
	/// </summary>
	public sealed class AudioTrack
	{
		/// <summary>
		/// Gets or sets the track type, which identifies the track.
		/// </summary>
		public required AudioTrackType Type { get; set; }

		/// <summary>
		/// Gets or sets the volume, from 0 to 1, which each sound's own volume is multiplied by.
		/// </summary>
		public required float Volume { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the track is muted. Muted sounds still play, silently, so they are in step
		/// when the track is unmuted.
		/// </summary>
		public required bool IsMuted { get; set; }

		/// <summary>
		/// Gets or sets how many sounds can play on the track at once, or null for no limit. A sound played on a full track is
		/// skipped, and the sounds already playing carry on.
		/// </summary>
		public required int? MaxVoices { get; set; }
	}
}
