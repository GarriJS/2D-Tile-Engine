using System.Collections.Generic;

namespace Engine.RunTime.Models.Contracts
{
	/// <summary>
	/// Represents something updated as several updateables, each at its own update order, such as a character whose movement
	/// runs before the updates of other things and whose animation state runs after them.
	/// </summary>
	/// <remarks>
	/// The update service adds each updateable on its own, so other updateables can run between them. It reads the list only
	/// when the group is added or removed. After adding an updateable to the group, add the group again; updateables already
	/// added are left as they are. Before taking an updateable out of the group, remove it from the update service on its own.
	/// </remarks>
	public interface IHaveUpdateables
	{
		/// <summary>
		/// Gets the updateables.
		/// </summary>
		public IReadOnlyList<IAmUpdateable> Updateables { get; }
	}
}
