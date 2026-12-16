using Engine.Core.Assets.Models;
using Engine.Core.Initialization.Models;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Engine.Core.Modules.Models
{
	/// <summary>
	/// Represents what a module registers with the engine once its services exist.
	/// </summary>
	public sealed class ModuleRegistrations
	{
		/// <summary>
		/// Gets or sets the assemblies whose disk models can be serialized.
		/// </summary>
		public required Assembly[] DiskModelAssemblies { get; set; }

		/// <summary>
		/// Gets or sets the model processors, one for each model type.
		/// </summary>
		public required ModelProcessor[] ModelProcessors { get; set; }

		/// <summary>
		/// Gets or sets the asset registrations.
		/// </summary>
		public required AssetRegistration[] AssetRegistrations { get; set; }

		/// <summary>
		/// Gets or sets the functions, keyed by the name content refers to them by.
		/// </summary>
		public required Dictionary<string, Delegate> Functions { get; set; }
	}
}
