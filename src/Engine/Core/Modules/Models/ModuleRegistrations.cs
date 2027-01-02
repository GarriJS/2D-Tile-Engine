using Engine.Core.Assets.Models;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.Contracts;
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
		/// Gets or sets the functions, in one <see cref="FunctionGroup{T}"/> for each delegate type, keyed by the name content
		/// refers to them by.
		/// </summary>
		public required IFunctionGroup[] Functions { get; set; }

		/// <summary>
		/// Gets or sets the content kinds the module reads, beyond the engine's own (controls, fonts, images and sound effects).
		/// A linkage in the loading instructions whose folder no registered kind reads is logged as a warning at start-up.
		/// </summary>
		public required ContentKindRegistration[] ContentKinds { get; set; }
	}
}
