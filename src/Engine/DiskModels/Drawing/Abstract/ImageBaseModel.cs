using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing.Abstract
{
	public abstract class ImageBaseModel : GraphicBaseModel
	{
		[JsonPropertyName("textureName")]
		public string TextureName { get; set; } = null!;
	}
}
