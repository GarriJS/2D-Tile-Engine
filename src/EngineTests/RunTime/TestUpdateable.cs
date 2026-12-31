using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents an updateable that records its name when updated, then runs an optional action.
	/// </summary>
	public sealed class TestUpdateable(string name, int updateOrder, List<string> updated, Action? onUpdate = null) : IAmUpdateable
	{
		public int UpdateOrder { get; set; } = updateOrder;

		public void Update(GameTime gameTime)
		{
			updated.Add(name);
			onUpdate?.Invoke();
		}
	}
}
