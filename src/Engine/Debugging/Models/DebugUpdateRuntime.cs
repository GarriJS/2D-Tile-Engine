using Engine.Debugging.Models.Contracts;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Represents a debug update runtime: an updateable that updates its debug updateables by update order, lowest first.
	/// </summary>
	public sealed class DebugUpdateRuntime : IAmUpdateable
	{
		/// <summary>
		/// The updateables, by update order.
		/// </summary>
		private readonly RunTimeCollection<IAmDebugUpdateable> _runTimeCollection = new()
		{
			KeyFunction = updateable => updateable.UpdateOrder
		};

		/// <inheritdoc />
		public required int UpdateOrder { get; set; }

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

		/// <inheritdoc />
		/// <remarks>Updates only the active updateables.</remarks>
		public void Update(GameTime gameTime)
		{
			this._runTimeCollection.ForEachActive(static (updateable, state) => updateable.UpdateDebug(state), gameTime);
		}
	}
}
