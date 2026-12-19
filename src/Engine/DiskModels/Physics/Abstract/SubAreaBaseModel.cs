using System.Text.Json.Serialization;

namespace Engine.DiskModels.Physics.Abstract
{
	public abstract class SubAreaBaseModel : BaseDiskModel
	{
		[JsonPropertyName("width")]
		public float Width { get; set; }

		[JsonPropertyName("height")]
		public float Height { get; set; }
	}
}
