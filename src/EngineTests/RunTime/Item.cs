namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents a named item whose key can change.
	/// </summary>
	public sealed class Item(string name, int key)
	{
		public string Name { get; } = name;

		public int Key { get; set; } = key;

		public override string ToString() => this.Name;
	}
}
