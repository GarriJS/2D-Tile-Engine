using Engine.Physics.Areas.Models.SubAreas;

namespace Engine.Physics.Areas.Models.Contracts
{
	/// <summary>
	/// Represents something whose size is a sub area, placed by whatever owns it, such as the text cursor inside its text.
	/// </summary>
	public interface IHaveASubArea
	{
		/// <summary>
		/// Gets the sub area.
		/// </summary>
		public SubArea SubArea { get; }
	}
}
