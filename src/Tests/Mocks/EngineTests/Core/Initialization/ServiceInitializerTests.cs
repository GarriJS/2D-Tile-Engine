using Engine.Core.Initialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using static EngineTests.Core.Settings.EngineSettingsTestHelpers;

namespace EngineTests.Core.Initialization
{
	public sealed class ServiceInitializerTests
	{
		[Fact]
		public void EngineStartServices_ThrowsNamingSetLoadingInstructions_WhenTheyWereNeverSet()
		{
			using var engine = new Engine.Engine(CreateEngineSettings());

			var exception = Assert.Throws<InvalidOperationException>(engine.StartServices);

			Assert.Contains(nameof(Engine.Engine.SetLoadingInstructions), exception.Message);
		}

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
			Assert.Equal([engineLayerService, moduleLayerService], engine.Preparables);
		}

		[Fact]
		public void StartServices_QueuesEachLifecyclePhase_ForADependentBeforeItsDependency_WithinALayer()
		{
			using var engine = new Engine.Engine(CreateEngineSettings());
			var dependency = new LifecycleService();
			var dependent = new DependentLifecycleService(dependency);

			ServiceInitializer.StartServices(engine, [(typeof(IEngineLayerService), dependency), (typeof(DependentLifecycleService), dependent)]);

			Assert.Equal([dependent, dependency], engine.Configurables);
			Assert.Equal([dependent, dependency], engine.Loadables);
			Assert.Equal([dependent, dependency], engine.Preparables);
		}

		[Fact]
		public void StartServices_KeepsLayerOrder_WhenALaterLayerDependsOnAnEarlierOne()
		{
			using var engine = new Engine.Engine(CreateEngineSettings());
			var engineLayerService = new LifecycleService();
			var moduleLayerService = new DependentLifecycleService(engineLayerService);

			ServiceInitializer.StartServices(engine, [(typeof(IEngineLayerService), engineLayerService)]);
			ServiceInitializer.StartServices(engine, [(typeof(DependentLifecycleService), moduleLayerService)]);

			Assert.Equal([engineLayerService, moduleLayerService], engine.Loadables);
		}

		[Fact]
		public void StartServices_QueuesDisposables_LaterLayersFirst_AndDependentsFirstWithinALayer()
		{
			using var engine = new Engine.Engine(CreateEngineSettings());
			var engineLayerDependency = new LifecycleService();
			var engineLayerDependent = new DependentLifecycleService(engineLayerDependency);
			var moduleLayerService = new DependentLifecycleService(engineLayerDependency);

			ServiceInitializer.StartServices(engine, [(typeof(IEngineLayerService), engineLayerDependency), (typeof(DependentLifecycleService), engineLayerDependent)]);
			ServiceInitializer.StartServices(engine, [(typeof(IDisposable), moduleLayerService)]);

			Assert.Equal([moduleLayerService, engineLayerDependent, engineLayerDependency], engine.Disposables);
		}

		[Fact]
		public void StartServices_LeavesOutOfTheDisposables_TheGameComponentsAndTheContentManager()
		{
			using var engine = new Engine.Engine(CreateEngineSettings());
			var gameComponent = new GameComponent(engine);

			ServiceInitializer.StartServices(engine, [(typeof(GameComponent), gameComponent), (typeof(ContentManager), engine.Content)]);

			Assert.Empty(engine.Disposables);
		}
	}
}
