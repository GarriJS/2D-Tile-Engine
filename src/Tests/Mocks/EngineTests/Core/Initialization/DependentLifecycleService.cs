using Engine.Core.Contracts;

namespace EngineTests.Core.Initialization
{
	/// <summary>
	/// Represents a service that takes part in every start-up phase and depends on an engine layer service.
	/// </summary>
	public sealed class DependentLifecycleService(IEngineLayerService dependency) : IConfigure, ILoadContent, IPrepare
	{
		public IEngineLayerService Dependency { get; } = dependency;

		public void Configure() { }

		public void LoadContent() { }

		public void Prepare() { }
	}
}
