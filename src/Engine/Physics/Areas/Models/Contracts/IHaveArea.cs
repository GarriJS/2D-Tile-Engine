using Engine.Physics.Positions.Models.Contracts;

namespace Engine.Physics.Areas.Models.Contracts
{
	/// <summary>
	/// Represents something that has an area.
	/// </summary>
	public interface IHaveArea : IHavePosition
	{
		/// <summary>
		/// Gets the area.
		/// </summary>
		public IAmAArea Area { get; }
	}
}
