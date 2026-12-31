using Engine.RunTime.Managers;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents a draw manager for testing the shared drawing code, which draws with a transform and visible area the test
	/// sets.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="drawContext">The draw context.</param>
	public sealed class TestRuntimeDrawManager(Game game, DrawContext drawContext) : RuntimeDrawManager(game, drawContext, 0)
	{
		/// <summary>
		/// Gets or sets the transform the drawables are drawn with.
		/// </summary>
		public Matrix? Transform { get; set; }

		/// <summary>
		/// Gets or sets the visible area the drawables are drawn with.
		/// </summary>
		public Rectangle? VisibleArea { get; set; }

		/// <inheritdoc />
		protected override Matrix? GetTransform()
		{
			var result = this.Transform;

			return result;
		}

		/// <inheritdoc />
		protected override Rectangle? GetVisibleArea()
		{
			var result = this.VisibleArea;

			return result;
		}
	}
}
