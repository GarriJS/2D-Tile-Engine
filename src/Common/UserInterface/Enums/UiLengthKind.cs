using System.Text.Json.Serialization;

namespace Common.UserInterface.Enums
{
	/// <summary>
	/// How a length is determined.
	/// </summary>
	[JsonConverter(typeof(JsonStringEnumConverter<UiLengthKind>))]
	public enum UiLengthKind
	{
		/// <summary>Just large enough for the content.</summary>
		Content = 0,

		/// <summary>A number of pixels.</summary>
		Pixels = 1,

		/// <summary>A fraction of the space the parent offers, where 1 is all of it.</summary>
		Percent = 2,

		/// <summary>A weighted share of the space left over in the parent.</summary>
		Fill = 3
	}
}
