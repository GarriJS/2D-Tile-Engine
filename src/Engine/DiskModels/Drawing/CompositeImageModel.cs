using Engine.DiskModels.Drawing.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class CompositeImageModel : ImageBaseModel
	{
		[JsonPropertyName("textureRegions")]
		public TextureRegionModel[][]? TextureRegions { get; set; }
	}
}
