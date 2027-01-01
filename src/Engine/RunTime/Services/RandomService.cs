using Engine.RunTime.Services.Contracts;
using System;

namespace Engine.RunTime.Services
{
	/// <summary>
	/// Gives random numbers from one unseeded <see cref="Random"/>, so they differ between runs.
	/// </summary>
	public sealed class RandomService : IRandomService
	{
		/// <summary>
		/// The random generator.
		/// </summary>
		private readonly Random _random = new();

		/// <inheritdoc />
		public int GetRandomInt(int lowerBound, int upperBound)
		{
			ArgumentOutOfRangeException.ThrowIfGreaterThan(lowerBound, upperBound);

			var randomValue = (int)this._random.NextInt64(lowerBound, (long)upperBound + 1);

			return randomValue;
		}

		/// <inheritdoc />
		public uint GetRandomState()
		{
			var result = (uint)this._random.NextInt64(0, (long)uint.MaxValue + 1);

			return result;
		}
	}
}
