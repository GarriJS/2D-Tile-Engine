using Engine.Core.Types.Models;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents an action the game defines, such as jumping or moving the camera. Controls files bind keys and mouse buttons
	/// to an action by its name, and game code asks the control state about it by comparing against its own shared instance.
	/// </summary>
	public sealed record ActionType : NamedType;
}
