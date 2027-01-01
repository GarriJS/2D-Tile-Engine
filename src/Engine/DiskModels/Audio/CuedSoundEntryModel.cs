using Engine.DiskModels.Audio.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Audio
{
	public sealed class CuedSoundEntryModel
	{
		[JsonPropertyName("cue")]
		public string Cue { get; set; } = null!;

		[JsonPropertyName("sound")]
		public SoundBaseModel Sound { get; set; } = null!;
	}
}
