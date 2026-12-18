using Engine.Controls.Enums;
using Microsoft.Xna.Framework.Input;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents an action and the keys and mouse buttons that trigger it.
	/// </summary>
	public sealed class ActionControlConfiguration
	{
		public required string ActionName { get; set; }

		public required Keys[]? ControlKeys { get; set; }

		public required MouseButtonTypes[]? ControlMouseButtons { get; set; }
	}
}
