using BaseContent.BaseContentConstants.Controls;
using Engine.Controls.Models;

namespace Common.Controls.Constants
{
	/// <summary>
	/// Contains the shared instances of the actions in <c>base_controls.json</c>, for checking them in a control state.
	/// </summary>
	public static class BaseControlActions
	{
		/// <summary>
		/// Gets the action for clicking the left mouse button.
		/// </summary>
		public static ActionType LEFT_CLICK { get; } = new()
		{
			Name = BaseControlNames.LeftClick,
		};

		/// <summary>
		/// Gets the action for clicking the right mouse button.
		/// </summary>
		public static ActionType RIGHT_CLICK { get; } = new()
		{
			Name = BaseControlNames.RightClick,
		};

		/// <summary>
		/// Gets the action for clicking the middle mouse button.
		/// </summary>
		public static ActionType MIDDLE_CLICK { get; } = new()
		{
			Name = BaseControlNames.MiddleClick,
		};

		/// <summary>
		/// Gets the action for moving up.
		/// </summary>
		public static ActionType UP { get; } = new()
		{
			Name = BaseControlNames.Up,
		};

		/// <summary>
		/// Gets the action for moving down.
		/// </summary>
		public static ActionType DOWN { get; } = new()
		{
			Name = BaseControlNames.Down,
		};

		/// <summary>
		/// Gets the action for moving left.
		/// </summary>
		public static ActionType LEFT { get; } = new()
		{
			Name = BaseControlNames.Left,
		};

		/// <summary>
		/// Gets the action for moving right.
		/// </summary>
		public static ActionType RIGHT { get; } = new()
		{
			Name = BaseControlNames.Right,
		};

		/// <summary>
		/// Gets the action for moving the camera up.
		/// </summary>
		public static ActionType CAMERA_UP { get; } = new()
		{
			Name = BaseControlNames.CameraUp,
		};

		/// <summary>
		/// Gets the action for moving the camera down.
		/// </summary>
		public static ActionType CAMERA_DOWN { get; } = new()
		{
			Name = BaseControlNames.CameraDown,
		};

		/// <summary>
		/// Gets the action for moving the camera left.
		/// </summary>
		public static ActionType CAMERA_LEFT { get; } = new()
		{
			Name = BaseControlNames.CameraLeft,
		};

		/// <summary>
		/// Gets the action for moving the camera right.
		/// </summary>
		public static ActionType CAMERA_RIGHT { get; } = new()
		{
			Name = BaseControlNames.CameraRight,
		};
	}
}
