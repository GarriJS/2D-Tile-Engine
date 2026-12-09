using System.Text.Json.Serialization;

namespace Common.UserInterface.Enums
{
	/// <summary>
	/// Where children sit across the stacking axis.
	/// </summary>
	[JsonConverter(typeof(JsonStringEnumConverter<UiAlign>))]
	public enum UiAlign
	{
		Start = 0,
		Center = 1,
		End = 2,
		Stretch = 3
	}
}
