namespace EngineIntegrationTests.Performance
{
	/// <summary>
	/// Represents the timings and allocations of a run of frames. Times vary with whatever else the machine is doing, so
	/// compare them only with runs on the same machine; the allocations repeat from run to run.
	/// </summary>
	public sealed class FrameMeasurement
	{
		/// <summary>
		/// Gets or sets what was measured.
		/// </summary>
		public required string Name { get; set; }

		/// <summary>
		/// Gets or sets how many frames were measured.
		/// </summary>
		public required int Frames { get; set; }

		/// <summary>
		/// Gets or sets the average time of a frame, in milliseconds.
		/// </summary>
		public required double AverageMilliseconds { get; set; }

		/// <summary>
		/// Gets or sets the median time of a frame, in milliseconds.
		/// </summary>
		public required double MedianMilliseconds { get; set; }

		/// <summary>
		/// Gets or sets the time of the slowest frame, in milliseconds.
		/// </summary>
		public required double SlowestMilliseconds { get; set; }

		/// <summary>
		/// Gets or sets the average managed memory allocated in a frame, in bytes. Memory the graphics driver allocates is not
		/// counted.
		/// </summary>
		public required long AverageAllocatedBytes { get; set; }

		/// <summary>
		/// Gets or sets how many times the garbage collector ran over the measured frames.
		/// </summary>
		public required int GarbageCollections { get; set; }
	}
}
