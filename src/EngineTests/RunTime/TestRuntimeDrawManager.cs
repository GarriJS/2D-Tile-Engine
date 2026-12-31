using Engine.RunTime.Managers;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents a draw manager for testing the shared drawing code, which draws with a transform the test sets and keeps
	/// its pre-renders in a list the test can read.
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
		/// Gets the pre-renderable drawables added and not yet removed.
		/// </summary>
		public List<IAmPreRenderable> PreRenders { get; } = [];

		/// <inheritdoc />
		protected override Matrix? GetTransform()
		{
			var result = this.Transform;

			return result;
		}

		/// <inheritdoc />
		protected override void AddPrerender(IAmPreRenderable preRenderable)
		{
			this.PreRenders.Add(preRenderable);
		}

		/// <inheritdoc />
		protected override void RemovePrerender(IAmPreRenderable preRenderable)
		{
			_ = this.PreRenders.Remove(preRenderable);
		}
	}
}
