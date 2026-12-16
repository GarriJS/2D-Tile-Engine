using Engine.Controls.Models;
using System.Collections.Generic;

namespace Engine.Core.Modules.Models
{
	/// <summary>
	/// Represents what a module provides once content has loaded, to start the game.
	/// </summary>
	public sealed class ModuleStartup
	{
		/// <summary>
		/// Gets or sets the initial models, which are processed in order.
		/// </summary>
		public required IList<object> InitialModels { get; set; }

		/// <summary>
		/// Gets or sets the initial control context, or null when the module does not start one.
		/// </summary>
		public ControlContext? InitialControlContext { get; set; }
	}
}
