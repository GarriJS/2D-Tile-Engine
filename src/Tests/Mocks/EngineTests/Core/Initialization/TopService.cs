namespace EngineTests.Core.Initialization
{
	/// <summary>
	/// Represents a service that depends on the middle and base services.
	/// </summary>
	public sealed class TopService(IMiddleService middleService, IBaseService baseService)
	{
		public IMiddleService MiddleService { get; } = middleService;

		public IBaseService BaseService { get; } = baseService;
	}
}
