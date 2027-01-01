using Engine.Core.Contracts;

namespace EngineTests.Core.Initialization
{
	/// <summary>
	/// Represents a service that takes part in every start-up phase, is disposed with the engine, and depends on nothing.
	/// </summary>
	public sealed class LifecycleService : IEngineLayerService, IModuleLayerService, IConfigure, ILoadContent, IPrepare, IDisposable
	{
		public void Configure() { }

		public void LoadContent() { }

		public void Prepare() { }

		public void Dispose() { }
	}
}
