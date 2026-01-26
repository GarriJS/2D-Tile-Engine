using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a run time update manager.
	/// </summary>
	/// <remarks>
	/// Initializes a new instance of the run time update manager.
	/// </remarks>
	/// <param name="game">The game.</param>
	public class RuntimeUpdateManager(Game game) : GameComponent(game), IRuntimeUpdateService
	{
		/// <summary>
		/// Gets the run time collection.
		/// </summary>
		public RunTimeCollection<IAmUpdateable> RunTimeCollection { get; private set; }

		/// <summary>
		/// Initializes the runtime update manager.
		/// </summary>
		override public void Initialize()
		{
			this.UpdateOrder = ManagerOrderConstants.UpdateManagerUpdateOrder;
			this.RunTimeCollection = new RunTimeCollection<IAmUpdateable>
			{
				KeyFunction = updateable => updateable.UpdateOrder
			};
			base.Initialize();
		}

		/// <summary>
		/// Adds the updateable.
		/// </summary>
		/// <param name="updateable">The updateable.</param>
		public void AddUpdateable(IAmUpdateable updateable)
		{
			this.RunTimeCollection.AddModel(updateable);
		}

		/// <summary>
		/// Removes the updateable.
		/// </summary>
		/// <param name="updateable">The updateable.</param>
		public void RemoveUpdateable(IAmUpdateable updateable)
		{
			this.RunTimeCollection.RemoveModel(updateable);
		}

		/// <summary>
		/// Changes the updateable update order.
		/// </summary>
		/// <param name="newUpdateOrder">The new update order.</param>
		/// <param name="updateable">The updateable.</param>
		public void ChangeUpdateableOrder(int newUpdateOrder, IAmUpdateable updateable)
		{
			this.RemoveUpdateable(updateable);
			updateable.UpdateOrder = newUpdateOrder;
			this.AddUpdateable(updateable);
		}

		/// <summary>
		/// Updates the active updateables.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		override public void Update(GameTime gameTime)
		{
			foreach (var kvp in this.RunTimeCollection.ActiveModels)
			{
				this.RunTimeCollection.CurrentKey = kvp.Key;

				foreach (var updateable in kvp.Value)
				{
					if (true == this.RunTimeCollection.PendingRemovals.Contains(updateable))
						continue;

					updateable.Update(gameTime, this.Game.Services);
				}

				this.RunTimeCollection.ResolvePendingModels();
				this.RunTimeCollection.CurrentKey = null;
			}

			base.Update(gameTime);
			this.RunTimeCollection.ResolvePendingLists();
		}
	}
}
