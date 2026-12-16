using Engine.Controls.Enums;
using Microsoft.Xna.Framework.Input;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents a action control configuration.
	/// </summary>
	public sealed class ActionControlConfiguration
	{
		/// <summary>
		/// Gets or sets the action name.
		/// </summary>
		public required string ActionName { get; set; }

		/// <summary>
		/// Gets or sets the control keys.
		/// </summary>
		public required Keys[]? ControlKeys { get; set; }

		/// <summary>
		/// Gets or sets the control mouse buttons.
		/// </summary>
		public required MouseButtonTypes[]? ControlMouseButtons { get; set; }
	}
}
