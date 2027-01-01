using Engine.RunTime.Models.Contracts;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents an updateable group whose updateables a test can change.
	/// </summary>
	/// <param name="updateables">The updateables.</param>
	public sealed class TestUpdateableGroup(params IAmUpdateable[] updateables) : IHaveUpdateables
	{
		/// <summary>
		/// Gets the updateables, which can be changed.
		/// </summary>
		public List<IAmUpdateable> UpdateableList { get; } = [.. updateables];

		/// <inheritdoc />
		public IReadOnlyList<IAmUpdateable> Updateables { get => this.UpdateableList; }
	}
}
