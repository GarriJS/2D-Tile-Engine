using Engine.RunTime.Models.Contracts;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents a drawable group whose drawables a test can change.
	/// </summary>
	/// <param name="drawables">The drawables.</param>
	public sealed class TestDrawableGroup(params IAmDrawable[] drawables) : IHaveDrawables
	{
		/// <summary>
		/// Gets the drawables, which can be changed.
		/// </summary>
		public List<IAmDrawable> DrawableList { get; } = [.. drawables];

		/// <inheritdoc />
		public IReadOnlyList<IAmDrawable> Drawables { get => this.DrawableList; }
	}
}
