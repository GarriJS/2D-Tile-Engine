using Engine.Core.Contracts;

namespace EngineTests.Core.Initialization
{
	/// <summary>
	/// Represents a service that takes part in every start-up phase and depends on an engine layer service.
	/// </summary>
	public sealed class DependentLifecycleService(IEngineLayerService dependency) : IDoConfiguration, ILoadContent, IPostLoadInitialize
	{
		public IEngineLayerService Dependency { get; } = dependency;

		public void ConfigureService() { }

		public void LoadContent() { }

		public void PostLoadInitialize() { }
	}
}
