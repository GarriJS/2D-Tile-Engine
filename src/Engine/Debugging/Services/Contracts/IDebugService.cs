using Engine.Core.Contracts;
using Engine.Debugging.Models;

namespace Engine.Debugging.Services.Contracts
{
	/// <summary>
	/// Represents a debug service, which holds the runtimes that debug drawables and updateables are added to, and the FPS
	/// and TPS counters.
	/// </summary>
	/// <remarks>
	/// The runtimes draw and update whether or not debug mode is on. The debug flag only shows and hides the counters, so
	/// anything added to a runtime has to check the flag itself if it should only show in debug mode.
	/// </remarks>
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
		/// Gets the debug update runtime.
		/// </summary>
		public DebugUpdateRuntime DebugUpdateRuntime { get; }

		/// <summary>
		/// Shows or hides the FPS and TPS counters. Does nothing when there is no debug font, as there are no counters to show.
		/// </summary>
		/// <param name="enable">A value indicating whether to enable the performance counters.</param>
		public void SetPerformanceRateCounterEnabled(bool enable);
	}
}
