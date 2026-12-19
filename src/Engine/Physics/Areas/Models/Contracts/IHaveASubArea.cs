using Engine.Physics.Areas.Models.SubAreas;

namespace Engine.Physics.Areas.Models.Contracts
{
	/// <summary>
	/// Represents something that has a sub area.
	/// </summary>
	public interface IHaveASubArea
	{
		/// <summary>
		/// Gets the sub area.
		/// </summary>
		public SubArea SubArea { get; }
	}
}
