namespace Engine.Physics.Models
{
	/// <summary>
	/// Represents a elapsed time extender.
	/// </summary>
	/// <typeparam name="T">The type being extended with elapsed time.</typeparam>
	public readonly struct ElapsedTimeExtender<T>
	{
		/// <summary>
		/// Gets or sets the elapsed time.
		/// </summary>
		public readonly required double ElapsedTime { get; init; }

		/// <summary>
		/// Gets or sets the subject.
		/// </summary>
		public readonly required T Subject { get; init; }
	}
}
