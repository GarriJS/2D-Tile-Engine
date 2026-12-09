using System.Text.Json.Serialization;

namespace Common.UserInterface.Enums
{
	/// <summary>
	/// The screen edge or corner a top level node is attached to.
	/// </summary>
	[JsonConverter(typeof(JsonStringEnumConverter<UiAnchor>))]
	public enum UiAnchor
	{
		TopLeft = 0,
		Top = 1,
		TopRight = 2,
		Left = 3,
		Center = 4,
		Right = 5,
		BottomLeft = 6,
		Bottom = 7,
		BottomRight = 8
	}
}
