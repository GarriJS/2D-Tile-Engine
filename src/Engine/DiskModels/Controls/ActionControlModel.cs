using System.Text.Json.Serialization;

namespace Engine.DiskModels.Controls
{
	public sealed class ActionControlModel : BaseDiskModel
	{
		[JsonPropertyName("actionName")]
		public string ActionName { get; set; } = null!;

		[JsonPropertyName("controlKeys")]
		public int[] ControlKeys { get; set; } = null!;

		[JsonPropertyName("controlMouseButtons")]
		public int[] ControlMouseButtons { get; set; } = null!;
	}
}
