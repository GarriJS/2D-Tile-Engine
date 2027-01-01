using Engine.DiskModels.Audio.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Audio
{
	public sealed class SimpleSoundModel : SoundBaseModel
	{
		[JsonPropertyName("soundEffectName")]
		public string SoundEffectName { get; set; } = null!;

		[JsonPropertyName("track")]
		public string Track { get; set; } = null!;

		[JsonPropertyName("volume")]
		public float Volume { get; set; } = 1;

		[JsonPropertyName("pitch")]
		public float Pitch { get; set; }
	}
}
