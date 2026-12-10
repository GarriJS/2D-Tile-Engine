using Engine.Debugging.Models.Contracts;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Represents a debug draw runtime.
	/// </summary>
	public sealed class DebugUpdateRuntime : IAmUpdateable
	{
		/// <summary>
		/// Gets or sets the update order.
		/// </summary>
		public required int UpdateOrder { get; set; }

		/// <summary>
		/// Gets the run time collection.
		/// </summary>
		private readonly RunTimeCollection<IAmDebugUpdateable> _runTimeCollection = new()
		{
			CurrentKey = null,
			KeyFunction = updateable => updateable.UpdateOrder
		};

		/// <summary>
		/// Adds the updateable.
		/// </summary>
		/// <param name="updateable">The updateable.</param>
		public void AddUpdateable(IAmDebugUpdateable updateable)
		{
			this._runTimeCollection.AddModel(updateable);
		}

		/// <summary>
		/// Removes the updateable.
		/// </summary>
		/// <param name="updateable">The updateable.</param>
		public void RemoveUpdateable(IAmDebugUpdateable updateable)
		{
			this._runTimeCollection.RemoveModel(updateable);
		}

		/// <summary>
		/// Changes the updateable update order.
		/// </summary>
		/// <param name="newUpdateOrder">The new update order.</param>
		/// <param name="updateable">The updateable.</param>
		public void ChangeUpdateableOrder(int newUpdateOrder, IAmDebugUpdateable updateable)
		{
			this.RemoveUpdateable(updateable);
			updateable.UpdateOrder = newUpdateOrder;
			this.AddUpdateable(updateable);
		}

		/// <summary>
		/// Updates the active updateables.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void Update(GameTime gameTime)
		{
			this._runTimeCollection.ForEachActive(updateable => updateable.UpdateDebug(gameTime));

			this._runTimeCollection.ResolvePendingLists();
		}
	}
}
