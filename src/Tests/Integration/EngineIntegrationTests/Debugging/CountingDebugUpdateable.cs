using Engine.Debugging.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineIntegrationTests.Debugging
{
	/// <summary>
	/// Represents a debug updateable that counts how many frames it was updated in.
	/// </summary>
	public sealed class CountingDebugUpdateable : IAmDebugUpdateable
	{
		/// <inheritdoc />
		public int UpdateOrder { get; set; }

		/// <summary>
		/// Gets how many frames it was updated in.
		/// </summary>
		public int Updates { get; private set; }

		/// <inheritdoc />
		public void UpdateDebug(GameTime gameTime)
		{
			this.Updates++;
		}
	}
}
