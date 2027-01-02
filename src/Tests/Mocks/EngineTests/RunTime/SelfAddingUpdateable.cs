using Engine.RunTime.Managers;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Represents an updateable that adds another updateable to the manager each time it is updated.
	/// </summary>
	public sealed class SelfAddingUpdateable(RuntimeUpdateManager manager, IAmUpdateable toAdd) : IAmUpdateable
	{
		private RuntimeUpdateManager Manager { get; init; } = manager;

		private IAmUpdateable ToAdd { get; init; } = toAdd;

		public int UpdateOrder { get; set; } = 1;

		public void Update(GameTime gt)
		{
			this.Manager.AddUpdateable(this.ToAdd);
		}
	}
}
