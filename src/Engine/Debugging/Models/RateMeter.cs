using System;
using System.Diagnostics;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Represents a meter of how often something happens per second of real time, averaged over about a second.
	/// </summary>
	/// <remarks>
	/// It reads a real clock rather than the game time, because with a fixed time step the game time moves by exactly one
	/// step per update however slowly the game really runs.
	/// </remarks>
	internal sealed class RateMeter
	{
		/// <summary>
		/// The real time each average covers, in milliseconds.
		/// </summary>
		private const double WindowMilliseconds = 1000;

		/// <summary>
		/// The real time the current window started at, in milliseconds, or null before the first tick.
		/// </summary>
		private double? _windowStart;

		/// <summary>
		/// The ticks counted in the current window.
		/// </summary>
		private int _tickCount;

		/// <summary>
		/// Gets the function that reads the real time, in milliseconds.
		/// </summary>
		public required Func<double> GetMilliseconds { get; init; }

		/// <summary>
		/// Gets the rate per second over the last full window, or null until a window has passed.
		/// </summary>
		public double? Rate { get; private set; }

		/// <summary>
		/// Counts one tick, and works out the rate when a window has passed.
		/// </summary>
		/// <returns>A value indicating whether the rate was worked out again.</returns>
		public bool Tick()
		{
			var now = this.GetMilliseconds();

			if (this._windowStart is not double windowStart)
			{
				this._windowStart = now;

				return false;
			}

			this._tickCount++;
			var elapsed = now - windowStart;

			if (WindowMilliseconds > elapsed)
				return false;

			this.Rate = this._tickCount * 1000 / elapsed;
			this._windowStart = now;
			this._tickCount = 0;

			return true;
		}

		/// <summary>
		/// Reads the real time from the high resolution timer.
		/// </summary>
		/// <returns>The real time, in milliseconds.</returns>
		public static double GetRealMilliseconds()
		{
			var timestamp = Stopwatch.GetTimestamp();
			var result = timestamp * 1000.0 / Stopwatch.Frequency;

			return result;
		}
	}
}
