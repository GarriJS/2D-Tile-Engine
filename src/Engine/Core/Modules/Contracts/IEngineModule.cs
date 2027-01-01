using Engine.Core.Modules.Models;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Core.Modules.Contracts
{
	/// <summary>
	/// Represents everything a project adds to the engine. Modules are added in layer order, so a module may use
	/// whatever the modules before it added.
	/// </summary>
	public interface IEngineModule
	{
		/// <summary>
		/// Gets the services of the module. They configure and load content after the services of earlier layers, but their
		/// order within the module is not part of the contract (see IConfigure).
		/// </summary>
		/// <param name="gameServices">The game services, holding everything earlier layers registered.</param>
		/// <returns>The service contract pairs.</returns>
		public (Type type, object provider)[] GetServices(GameServiceContainer gameServices);

		/// <summary>
		/// Gets the registrations of the module, after every service of every module exists and is configured.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The registrations.</returns>
		public ModuleRegistrations GetRegistrations(GameServiceContainer gameServices);

		/// <summary>
		/// Gets the startup of the module, after every service has loaded its content and prepared. This is the last phase.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The startup.</returns>
		public ModuleStartup GetStartup(GameServiceContainer gameServices);
	}
}
