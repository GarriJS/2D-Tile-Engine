using Engine.Controls.Models;
using Engine.Core.Modules.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using System.Collections.Generic;

namespace Engine.Core.Initialization
{
	/// <summary>
	/// Chooses the control context the engine starts in from the ones the modules give at start-up.
	/// </summary>
	internal static class StartupControlContextChooser
	{
		/// <summary>
		/// Chooses the start-up control context. The last module to give one wins, and each one it replaces is logged as a
		/// warning naming both modules and both contexts.
		/// </summary>
		/// <remarks>
		/// Only one control context can be in use, and a replaced one is easy to miss, as nothing else goes wrong.
		/// </remarks>
		/// <param name="offers">Each module and the control context it gives, or null for none, in layer order.</param>
		/// <param name="loggingService">The logging service.</param>
		/// <returns>The chosen control context, or null when no module gives one.</returns>
		internal static ControlContext? Choose(IReadOnlyList<(IEngineModule Module, ControlContext? ControlContext)> offers, ILoggingService loggingService)
		{
			ControlContext? result = null;
			IEngineModule? resultModule = null;

			foreach (var (module, controlContext) in offers)
			{
				if (controlContext is null)
					continue;

				if ((result is not null) &&
					(resultModule is not null))
					loggingService.Log(LogLevel.Warn, nameof(StartupControlContextChooser), $"The module {module.GetType().Name} replaces the start-up control context {result.GetType().Name} of the module {resultModule.GetType().Name} with {controlContext.GetType().Name}. Only the last module's start-up control context is used.");

				result = controlContext;
				resultModule = module;
			}

			return result;
		}
	}
}
