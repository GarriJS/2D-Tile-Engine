namespace EngineTests.Core.Assets
{
	/// <summary>
	/// Represents a count of how many times an asset was loaded and unloaded.
	/// </summary>
	public sealed class Counter
	{
		public int Loads { get; set; }

		public int Unloads { get; set; }
	}
}
