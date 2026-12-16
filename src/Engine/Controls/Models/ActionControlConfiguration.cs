using Engine.Controls.Enums;
using Microsoft.Xna.Framework.Input;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents a action control configuration.
	/// </summary>
	public sealed class ActionControlConfiguration
	{
		public required string ActionName { get; set; }

		public required Keys[]? ControlKeys { get; set; }

		public required MouseButtonTypes[]? ControlMouseButtons { get; set; }
	}
}
