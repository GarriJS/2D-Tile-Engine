using Engine.Core.Contracts;
using Engine.Debugging.Models;

namespace Engine.Debugging.Services.Contracts
{
	/// <summary>
	/// Represents a debug service, which holds the runtimes that debug drawables and updateables are added to, and the FPS
	/// and TPS counters.
	/// </summary>
	/// <remarks>
	/// The runtimes draw and update only while debug mode is on, so anything added to them shows only in debug mode
	/// without checking the flag itself. Things can be added or removed at any time; they stay in the runtimes while debug
	/// mode is off.
	/// </remarks>
	public interface IDebugService : IConfigure, IPrepare
	{
		/// <summary>
		/// Gets a value indicating whether debug mode is on. It is off until the service is configured, which sets the starting
		/// value from the engine settings.
		/// </summary>
		public bool IsDebugMode { get; }

		/// <summary>
		/// Gets the debug draw runtime, which draws in the world through the camera.
		/// </summary>
		public DebugDrawRuntime DebugDrawRuntime { get; }

		/// <summary>
		/// Gets the debug overlaid draw runtime, which draws on the screen above the world.
		/// </summary>
		public DebugDrawRuntime DebugOverlaidDrawRuntime { get; }

		/// <summary>
		/// Gets the debug update runtime, which updates its updateables each frame while debug mode is on.
		/// </summary>
		public DebugUpdateRuntime DebugUpdateRuntime { get; }

		/// <summary>
		/// Turns debug mode on or off, which starts or stops the debug runtimes drawing and updating. Setting the value it
		/// already has does nothing. Call it only after the service is configured, as the runtimes are created then.
		/// </summary>
		/// <param name="isDebugMode">A value indicating whether debug mode is on.</param>
		public void SetDebugMode(bool isDebugMode);

		/// <summary>
		/// Shows or hides the FPS and TPS counters in debug mode. They are shown by default. Does nothing when there is no debug
		/// font, as there are no counters to show.
		/// </summary>
		/// <param name="enable">A value indicating whether to enable the performance counters.</param>
		public void SetPerformanceRateCounterEnabled(bool enable);
	}
}
