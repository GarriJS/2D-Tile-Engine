using System.Text.Json.Serialization;

namespace Common.UserInterface.Enums
{
	/// <summary>
	/// Where children sit along the stacking axis.
	/// </summary>
	[JsonConverter(typeof(JsonStringEnumConverter<UiJustify>))]
	public enum UiJustify
	{
		Start = 0,
		Center = 1,
		End = 2,
		SpaceBetween = 3
	}
}
