using Engine.Core.Contracts;
using Engine.Debugging.Models;

namespace Engine.Debugging.Services.Contracts
{
	/// <summary>
	/// Represents a debug service.
	/// </summary>
	public interface IDebugService : IDoConfiguration, IPostLoadInitialize
	{
		/// <summary>
		/// Gets or sets the debug draw runtime.
		/// </summary>
		public DebugDrawRuntime DebugDrawRuntime { get; }

		/// <summary>
		/// Gets or sets the debug overlaid draw runtime.
		/// </summary>
		public DebugOverlaidDrawRuntime DebugOverlaidDrawRuntime { get; }

		/// <summary>
		/// Gets or sets the debug update runtime.
		/// </summary>
		public DebugUpdateRuntime DebugUpdateRuntime { get; }

		/// <summary>
		/// Sets the performance rate counter activity.
		/// </summary>
		/// <param name="enable">A value indicating whether to enable the performance counters.</param>
		public void SetPerformanceRateCounterEnabled(bool enable);

	}
}
