using Engine.RunTime.Services.Contracts;
using System;

namespace Engine.RunTime.Services
{
	/// <summary>
	/// Represents a random service.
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
	}
}
