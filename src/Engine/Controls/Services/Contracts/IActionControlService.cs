using Engine.Controls.Models;
using Engine.DiskModels.Controls;
using System;
using System.Collections.Generic;

namespace Engine.Controls.Services.Contracts
{
	/// <summary>
	/// Reads the action controls, the named actions and the keys and mouse buttons bound to them, from the controls files.
	/// </summary>
	public interface IActionControlService
	{
		/// <summary>
		/// Gets the action controls from the controls files of every content manager. Files that do not exist are skipped.
		/// </summary>
		/// <returns>The action controls.</returns>
		/// <exception cref="InvalidOperationException">
		/// Thrown when a controls file is not valid JSON, naming the file, or holds a number that is not a key or mouse button.
		/// </exception>
		public List<ActionControlConfiguration> GetActionControls();

		/// <summary>
		/// Gets the action control from the model.
		/// </summary>
		/// <param name="actionControlModel">The action control model.</param>
		/// <returns>The action control, with null lists where the model has no keys or mouse buttons.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the model holds a number that is not a key or mouse button.</exception>
		public ActionControlConfiguration GetActionControlFromModel(ActionControlModel actionControlModel);
	}
}
