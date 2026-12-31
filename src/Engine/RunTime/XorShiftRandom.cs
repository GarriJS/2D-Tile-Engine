using System;

namespace Engine.RunTime
{
	/// <summary>
	/// Gives random numbers from a state the caller keeps, so something that needs randomness can hold it as plain data
	/// instead of holding a random number generator or a service.
	/// </summary>
	/// <remarks>
	/// It uses a 32-bit xorshift, which is fast and small but not of high quality: fine for game timings, not for anything that
	/// must be hard to predict. The same state always gives the same numbers.
	/// </remarks>
	internal static class XorShiftRandom
	{
		/// <summary>
		/// The state used in place of zero, which xorshift would turn into zero forever.
		/// </summary>
		private const uint ZeroStateReplacement = 0x9E3779B9;

		/// <summary>
		/// Gets a random number between the bounds, both included, and moves the state on.
		/// </summary>
		/// <param name="state">The state, which is moved on to the next state.</param>
		/// <param name="lowerBound">The lowest number that can be given.</param>
		/// <param name="upperBound">The highest number that can be given.</param>
		/// <returns>The random number.</returns>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when the lower bound is above the upper bound.</exception>
		internal static int GetRandomInt(ref uint state, int lowerBound, int upperBound)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(lowerBound, upperBound);

			if (0 == state)
				state = ZeroStateReplacement;

			state ^= state << 13;
			state ^= state >> 17;
			state ^= state << 5;

			var range = (ulong)((long)upperBound - lowerBound + 1);
			var offset = (long)(state % range);
			var result = (int)(lowerBound + offset);

			return result;
		}
	}
}
