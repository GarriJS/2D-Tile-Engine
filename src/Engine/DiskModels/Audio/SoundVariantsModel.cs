using Engine.DiskModels.Audio.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Audio
{
	public sealed class SoundVariantsModel : SoundBaseModel
	{
		[JsonPropertyName("sounds")]
		public SimpleSoundModel[]? Sounds { get; set; }
	}
}
