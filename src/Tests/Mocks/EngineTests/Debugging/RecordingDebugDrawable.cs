using Engine.Debugging.Models.Contracts;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace EngineTests.Debugging
{
	/// <summary>
	/// A debug drawable and updateable that records each draw and update, by name.
	/// </summary>
	public sealed class RecordingDebugDrawable(string name, List<string> calls, int layer) : IAmDebugDrawable, IAmDebugUpdateable
	{
		public int DrawLayer { get; set; } = layer;

		public int UpdateOrder { get; set; } = layer;

		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			calls.Add($"{name} draw");
		}

		public void UpdateDebug(GameTime gameTime)
		{
			calls.Add($"{name} update");
		}
	}
}
