using Engine.DiskModels.Converters;
using System.Text.Json.Serialization;

namespace Engine.Controls.Enums
{
	/// <summary>
	/// Represents a mouse button an action control can be bound to. MonoGame has no mouse button enum, so controls files name
	/// buttons by these values.
	/// </summary>
	[JsonConverter(typeof(NamedEnumJsonConverter<MouseButton>))]
	public enum MouseButton
	{
		/// <summary>
		/// The left button.
		/// </summary>
		LeftButton = 0,

		/// <summary>
		/// The right button.
		/// </summary>
		RightButton = 1,

		/// <summary>
		/// The middle button.
		/// </summary>
		MiddleButton = 2,

		/// <summary>
		/// The first extra button.
		/// </summary>
		XButton1 = 3,

		/// <summary>
		/// The second extra button.
		/// </summary>
		XButton2 = 4,
	}
}
