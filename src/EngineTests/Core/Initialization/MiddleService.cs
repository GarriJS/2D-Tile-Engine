namespace EngineTests.Core.Initialization
{
	/// <summary>
	/// Represents a service that depends on the base service.
	/// </summary>
	public sealed class MiddleService(IBaseService baseService) : IMiddleService
	{
		public IBaseService BaseService { get; } = baseService;
	}
}
