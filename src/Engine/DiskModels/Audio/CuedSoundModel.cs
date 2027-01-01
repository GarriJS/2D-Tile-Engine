using Engine.DiskModels.Audio.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Audio
{
	public sealed class CuedSoundModel : SoundBaseModel
	{
		[JsonPropertyName("entries")]
		public CuedSoundEntryModel[]? Entries { get; set; }
	}
}
