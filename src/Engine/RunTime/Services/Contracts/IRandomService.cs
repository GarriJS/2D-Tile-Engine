namespace Engine.RunTime.Services.Contracts
{
	/// <summary>
	/// Gives random numbers. Game code takes them from here rather than its own <see cref="System.Random"/>, so tests can
	/// replace it with fixed numbers.
	/// </summary>
	public interface IRandomService
	{
		/// <summary>
		/// Gets a random int between the bounds, both included. Works across the whole int range.
		/// </summary>
		/// <param name="lowerBound">The lower bound, which can be returned.</param>
		/// <param name="upperBound">The upper bound, which can be returned.</param>
		/// <returns>A random int.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when the lower bound is above the upper bound.</exception>
		public int GetRandomInt(int lowerBound, int upperBound);

		/// <summary>
		/// Gets a random starting state for something that keeps its own randomness as data, such as an animation or sound
		/// variants. Seeding every such state from here keeps all randomness starting in one place.
		/// </summary>
		/// <returns>A random state, which can be any value.</returns>
		public uint GetRandomState();
	}
}
