using System.Text.Json.Serialization;

namespace Common.Ui.Enums
{
	/// <summary>
	/// The axis along which a panel stacks its children.
	/// </summary>
	[JsonConverter(typeof(JsonStringEnumConverter<UiDirection>))]
	public enum UiDirection
	{
		Column = 0,
		Row = 1
	}
}
