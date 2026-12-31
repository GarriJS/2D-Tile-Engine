namespace Engine.Graphics.Models.Contracts
{
	/// <summary>
	/// Represents something shown on screen by a graphic, so code can reach the graphic without knowing the owner's type.
	/// </summary>
	public interface IHaveAGraphic
	{
		/// <summary>
		/// Gets the graphic.
		/// </summary>
		public IAmAGraphic Graphic { get; }
	}
}
