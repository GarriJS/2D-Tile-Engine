namespace Engine.Core.Types.Models
{
	/// <summary>
	/// Represents an identifier the project defines and the engine only compares, such as a collision type. Each kind derives
	/// its own sealed record, and projects declare the values they use as shared instances in a static holder class.
	/// </summary>
	/// <remarks>
	/// Equality is by value and includes the runtime type, so a value rebuilt from its saved name equals the shared instance,
	/// while two kinds that share a name never equal each other. Disk models save only the <see cref="Name"/>.
	/// </remarks>
	public abstract record NamedType
	{
		/// <summary>
		/// Gets the name, which identifies the value within its kind and is what gets saved.
		/// </summary>
		public required string Name { get; init; }
	}
}
