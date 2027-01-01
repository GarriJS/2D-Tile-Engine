using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Runs the game's updateables in MonoGame's update, keeping them in a run time collection by update order.
	/// </summary>
	/// <param name="game">The game.</param>
	public sealed class RuntimeUpdateManager(Game game) : GameComponent(game), IRuntimeUpdateService
	{
		/// <summary>
		/// The updateables, by update order.
		/// </summary>
		private readonly RunTimeCollection<IAmUpdateable> _runTimeCollection = new()
		{
			KeyFunction = updateable => updateable.UpdateOrder
		};

		/// <summary>
		/// Initializes the runtime update manager.
		/// </summary>
		public override void Initialize()
		{
			this.UpdateOrder = ManagerOrderConstants.UPDATE_MANAGER_UPDATE_ORDER;
			base.Initialize();
		}

		/// <inheritdoc />
		public void AddUpdateable(IAmUpdateable updateable)
		{
			this._runTimeCollection.AddModel(updateable);
		}

		/// <inheritdoc />
		public void RemoveUpdateable(IAmUpdateable updateable)
		{
			this._runTimeCollection.RemoveModel(updateable);
		}

		/// <inheritdoc />
		public void AddUpdateableGroup(IHaveUpdateables updateableGroup)
		{
			ArgumentNullException.ThrowIfNull(updateableGroup);

			foreach (var updateable in updateableGroup.Updateables)
				this.AddUpdateable(updateable);
		}

		/// <inheritdoc />
		public void RemoveUpdateableGroup(IHaveUpdateables updateableGroup)
		{
			ArgumentNullException.ThrowIfNull(updateableGroup);

			foreach (var updateable in updateableGroup.Updateables)
				this.RemoveUpdateable(updateable);
		}

		/// <inheritdoc />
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
		public override void Update(GameTime gameTime)
		{
			this._runTimeCollection.ForEachActive(static (updateable, state) => updateable.Update(state), gameTime);

			base.Update(gameTime);
		}
	}
}
