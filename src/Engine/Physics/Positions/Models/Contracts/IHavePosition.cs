namespace Engine.Physics.Positions.Models.Contracts
{
	/// <summary>
	/// Represents something placed in the world, such as something the camera can follow.
	/// </summary>
	public interface IHavePosition
	{
		/// <summary>
		/// Gets the position.
		/// </summary>
		public Position Position { get; }
	}
}
