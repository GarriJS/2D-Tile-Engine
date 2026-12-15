using Engine.Core.Contracts;
using Engine.Core.Initialization;
using static EngineTests.Core.Settings.EngineSettingsTestHelpers;

namespace EngineTests.Core.Initialization
{
	public class ServiceInitializerTests
	{
		[Fact]
		public void StartServices_Throws_WhenAServiceTypeIsRegisteredTwice()
		{
			using var engine = new Engine.Engine(CreateEngineSettings());
			var provider = new object();
			ServiceInitializer.StartServices(engine, [(typeof(object), provider)]);

			var exception = Assert.Throws<InvalidOperationException>(() => ServiceInitializer.StartServices(engine, [(typeof(object), provider)]));

			Assert.Contains(typeof(object).ToString(), exception.Message);
			Assert.NotNull(exception.InnerException);
		}

		[Fact]
		public void StartServices_QueuesEachLifecyclePhase_InLayerOrder()
		{
			using var engine = new Engine.Engine(CreateEngineSettings());
			var engineLayerService = new LifecycleService();
			var moduleLayerService = new LifecycleService();

			ServiceInitializer.StartServices(engine, [(typeof(IEngineLayerService), engineLayerService)]);
			ServiceInitializer.StartServices(engine, [(typeof(IModuleLayerService), moduleLayerService)]);

			Assert.Equal([engineLayerService, moduleLayerService], engine.Configurables);
			Assert.Equal([engineLayerService, moduleLayerService], engine.Loadables);
			Assert.Equal([engineLayerService, moduleLayerService], engine.PostLoadInitializers);
		}

		private interface IEngineLayerService;

		private interface IModuleLayerService;

		private sealed class LifecycleService : IEngineLayerService, IModuleLayerService, IDoConfiguration, ILoadContent, IPostLoadInitialize
		{
			public void ConfigureService() { }

			public void LoadContent() { }

			public void PostLoadInitialize() { }
		}
	}
}
