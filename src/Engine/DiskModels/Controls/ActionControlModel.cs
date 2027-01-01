using Engine.Controls.Enums;
using Engine.DiskModels.Monogame.Converters;
using Microsoft.Xna.Framework.Input;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Controls
{
	public sealed class ActionControlModel : BaseDiskModel
	{
		[JsonPropertyName("actionName")]
		public string ActionName { get; set; } = null!;

		[JsonPropertyName("controlKeys")]
		[JsonConverter(typeof(KeysArrayJsonConverter))]
		public Keys[]? ControlKeys { get; set; }

		[JsonPropertyName("controlMouseButtons")]
		public MouseButton[]? ControlMouseButtons { get; set; }
	}
}
