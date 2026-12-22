using System.Collections.Generic;

namespace Engine.RunTime.Models.Contracts
{
	/// <summary>
	/// Represents something drawn as several drawables, each on its own draw layer, such as a tile map that draws each of its
	/// layers separately.
	/// </summary>
	/// <remarks>
	/// The draw services add each drawable on its own, so other drawables can be drawn between them. They read the list only
	/// when the group is added or removed. After adding a drawable to the group, add the group again; drawables already added
	/// are left as they are. Before taking a drawable out of the group, remove it from the draw service on its own.
	/// </remarks>
	public interface IHaveDrawables
	{
		/// <summary>
		/// Gets the drawables.
		/// </summary>
		public IReadOnlyList<IAmDrawable> Drawables { get; }
	}
}
