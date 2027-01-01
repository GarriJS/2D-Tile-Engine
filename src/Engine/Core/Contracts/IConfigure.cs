namespace Engine.Core.Contracts
{
	/// <summary>
	/// Represents a service that needs configuring before registrations and content load.
	/// </summary>
	/// <remarks>
	/// The engine starts in phases: every service is created, then configured, then module registrations load, then the game
	/// components initialize, then content loads, then every service prepares, and last each module starts. Each phase
	/// finishes for every service before the next begins, and within a phase the engine goes layer by layer, engine services first, then each module in the order
	/// it was added. A service may rely on earlier phases being finished for every service, and on earlier layers having
	/// finished this phase, but not on another service of its own layer having finished it. Order within a layer is not part
	/// of the contract, and the engine enforces this: within a layer, each phase runs a service before the services it is
	/// given in its constructor, so relying on one of them having finished the phase fails on the first run.
	/// </remarks>
	public interface IConfigure
	{
		/// <summary>
		/// Configures the service. Every service exists, but no registrations or content have loaded.
		/// </summary>
		public void Configure();
	}
}
