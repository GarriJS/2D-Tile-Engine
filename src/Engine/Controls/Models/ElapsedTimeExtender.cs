namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents something that has been active for a time, such as a held key.
	/// </summary>
	/// <typeparam name="T">The type being extended with elapsed time.</typeparam>
	public readonly struct ElapsedTimeExtender<T>
	{
		/// <summary>
		/// Gets how long the subject has been active, in milliseconds.
		/// </summary>
		public readonly required double ElapsedTime { get; init; }

		/// <summary>
		/// Gets how long the subject had been active by the frame before, in milliseconds, or 0 when it became active this frame.
		/// </summary>
		/// <remarks>Comparing it with <see cref="ElapsedTime"/> tells what happened this frame, such as a key repeating.</remarks>
		public readonly required double PriorElapsedTime { get; init; }

		/// <summary>
		/// Gets the subject.
		/// </summary>
		public readonly required T Subject { get; init; }
	}
}
