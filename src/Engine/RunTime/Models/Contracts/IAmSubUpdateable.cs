using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models.Contracts
{
	/// <summary>
	/// Represents something that is updated by another updateable.
	/// </summary>
	public interface IAmSubUpdateable
	{
		/// <summary>
		/// Updates the updateable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void Update(GameTime gameTime);
	}
}
