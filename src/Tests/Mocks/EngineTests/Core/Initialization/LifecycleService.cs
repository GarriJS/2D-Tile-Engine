using Engine.Core.Contracts;

namespace EngineTests.Core.Initialization
{
	/// <summary>
	/// Represents a service that takes part in every start-up phase and depends on nothing.
	/// </summary>
	public sealed class LifecycleService : IEngineLayerService, IModuleLayerService, IDoConfiguration, ILoadContent, IPostLoadInitialize
	{
		public void ConfigureService() { }

		public void LoadContent() { }

		public void PostLoadInitialize() { }
	}
}
