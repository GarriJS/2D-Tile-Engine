using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class IndependentGraphicModel : BaseDiskModel
	{
		[JsonPropertyName("drawLayer")]
		public int DrawLayer { get; set; }

		[JsonPropertyName("position")]
		public PositionModel Position { get; set; } = null!;

		[JsonPropertyName("graphic")]
		public GraphicBaseModel Graphic { get; set; } = null!;

		[JsonPropertyName("transform")]
		public DrawTransformModel? Transform { get; set; }
	}
}
