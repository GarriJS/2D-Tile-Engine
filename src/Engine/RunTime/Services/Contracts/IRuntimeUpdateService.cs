using Engine.RunTime.Models.Contracts;

namespace Engine.RunTime.Services.Contracts
{
	/// <summary>
	/// Updates everything added to it once a frame, lowest update order first. Adding something here is how it joins the
	/// game loop.
	/// </summary>
	public interface IRuntimeUpdateService
	{
		/// <summary>
		/// Adds the updateable at its update order, so it is updated every frame until removed. Adding it again does nothing,
		/// unless its update order changed, in which case it moves. Adding or removing during an update is safe; the change
		/// takes effect from the next frame at the latest.
		/// </summary>
		/// <param name="updateable">The updateable.</param>
		public void AddUpdateable(IAmUpdateable updateable);

		/// <summary>
		/// Removes the updateable. An updateable that is not added is ignored.
		/// </summary>
		/// <param name="updateable">The updateable.</param>
		public void RemoveUpdateable(IAmUpdateable updateable);

		/// <summary>
		/// Adds each of the group's updateables on its own, at its own update order, so other updateables can run between
		/// them. Adding the group again adds only the updateables not yet added, and moves any whose update order changed.
		/// </summary>
		/// <param name="updateableGroup">The updateable group.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when the group is null.</exception>
		public void AddUpdateableGroup(IHaveUpdateables updateableGroup);

		/// <summary>
		/// Removes each of the group's updateables.
		/// </summary>
		/// <param name="updateableGroup">The updateable group.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when the group is null.</exception>
		public void RemoveUpdateableGroup(IHaveUpdateables updateableGroup);

		/// <summary>
		/// Moves the updateable to another update order and sets its <see cref="IAmUpdateable.UpdateOrder"/>. It is added if it
		/// was not already.
		/// </summary>
		/// <param name="newUpdateOrder">The new update order.</param>
		/// <param name="updateable">The updateable.</param>
		public void ChangeUpdateableOrder(int newUpdateOrder, IAmUpdateable updateable);
	}
}
