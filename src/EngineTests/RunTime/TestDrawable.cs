using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents a drawable that records its name when drawn, then runs an optional action.
	/// </summary>
	/// <param name="name">The name recorded when drawn.</param>
	/// <param name="drawLayer">The draw layer.</param>
	/// <param name="drawn">The list the name is recorded in.</param>
	/// <param name="onDraw">The action to run after recording, if any.</param>
	public sealed class TestDrawable(string name, int drawLayer, List<string> drawn, Action? onDraw = null) : IAmDrawable
	{
		/// <inheritdoc />
		public int DrawLayer { get; set; } = drawLayer;

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			drawn.Add(name);
			onDraw?.Invoke();
		}
	}
}
