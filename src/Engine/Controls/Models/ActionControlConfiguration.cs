using Engine.Controls.Enums;
using Microsoft.Xna.Framework.Input;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents an action and the keys and mouse buttons that trigger it.
	/// </summary>
	public sealed class ActionControlConfiguration
	{
		/// <summary>
		/// Gets or sets the action.
		/// </summary>
		public required ActionType ActionType { get; set; }

		/// <summary>
		/// Gets or sets the keys that trigger the action, or null for none.
		/// </summary>
		public required Keys[]? ControlKeys { get; set; }

		/// <summary>
		/// Gets or sets the mouse buttons that trigger the action, or null for none.
		/// </summary>
		public required MouseButton[]? ControlMouseButtons { get; set; }
	}
}
