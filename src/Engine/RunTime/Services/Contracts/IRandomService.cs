namespace Engine.RunTime.Services.Contracts
{
	/// <summary>
	/// Represents a random service.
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
	}
}
