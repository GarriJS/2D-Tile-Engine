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
		/// Gets the debug draw runtime, which draws in the world through the camera.
		/// </summary>
		public DebugDrawRuntime DebugDrawRuntime { get; }

		/// <summary>
		/// Gets the debug overlaid draw runtime, which draws on the screen above the world.
		/// </summary>
		public DebugDrawRuntime DebugOverlaidDrawRuntime { get; }

		/// <summary>
		/// Gets or sets the debug update runtime.
		/// </summary>
		public DebugUpdateRuntime DebugUpdateRuntime { get; }

		/// <summary>
		/// Shows or hides the FPS and TPS counters. Does nothing when there is no debug font, as there are no counters to show.
		/// </summary>
		/// <param name="enable">A value indicating whether to enable the performance counters.</param>
		public void SetPerformanceRateCounterEnabled(bool enable);

	}
}
