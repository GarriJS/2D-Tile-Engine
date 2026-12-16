using Engine.Core.Initialization;

namespace EngineTests.Core.Initialization
{
	public class ServiceLifecycleOrderTests
	{
		[Fact]
		public void GetDependentsFirst_PutsAServiceBeforeItsDependency()
		{
			var baseService = new BaseService();
			var middleService = new MiddleService(baseService);

			var result = ServiceLifecycleOrder.GetDependentsFirst([(typeof(IBaseService), baseService), (typeof(IMiddleService), middleService)]);

			Assert.Equal([middleService, baseService], result);
		}

		[Fact]
		public void GetDependentsFirst_PutsEveryDependentBeforeItsDependencies_AlongAChain()
		{
			var baseService = new BaseService();
			var middleService = new MiddleService(baseService);
			var topService = new TopService(middleService, baseService);

			var result = ServiceLifecycleOrder.GetDependentsFirst(
			[
				(typeof(IBaseService), baseService),
				(typeof(IMiddleService), middleService),
				(typeof(TopService), topService),
			]);

			Assert.Equal([topService, middleService, baseService], result);
		}

		[Fact]
		public void GetDependentsFirst_KeepsTheListedOrder_ForServicesWithNoDependencyBetweenThem()
		{
			var first = new BaseService();
			var second = new OtherService();

			var result = ServiceLifecycleOrder.GetDependentsFirst([(typeof(IBaseService), first), (typeof(OtherService), second)]);

			Assert.Equal([first, second], result);
		}

		[Fact]
		public void GetDependentsFirst_IgnoresDependenciesFromOtherLayers()
		{
			var earlierLayerService = new BaseService();
			var middleService = new MiddleService(earlierLayerService);
			var otherService = new OtherService();

			var result = ServiceLifecycleOrder.GetDependentsFirst([(typeof(OtherService), otherService), (typeof(IMiddleService), middleService)]);

			Assert.Equal([otherService, middleService], result);
		}

		[Fact]
		public void GetDependentsFirst_ListsAServiceOnce_WhenItIsRegisteredUnderTwoTypes()
		{
			var baseService = new BaseService();

			var result = ServiceLifecycleOrder.GetDependentsFirst([(typeof(IBaseService), baseService), (typeof(BaseService), baseService)]);

			Assert.Equal([baseService], result);
		}

		[Fact]
		public void GetDependentsFirst_ReturnsNothing_ForNoServices()
		{
			var result = ServiceLifecycleOrder.GetDependentsFirst(null!);

			Assert.Empty(result);
		}

		private interface IBaseService;

		private interface IMiddleService;

		private sealed class BaseService : IBaseService;

		private sealed class OtherService;

		private sealed class MiddleService(IBaseService baseService) : IMiddleService
		{
			public IBaseService BaseService { get; } = baseService;
		}

		private sealed class TopService(IMiddleService middleService, IBaseService baseService)
		{
			public IMiddleService MiddleService { get; } = middleService;

			public IBaseService BaseService { get; } = baseService;
		}
	}
}
