using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models.Contracts
{
	/// <summary>
	/// Represents something that changes over time and can be added to the runtime update service. Lower update orders run
	/// first.
	/// </summary>
	public interface IAmUpdateable
	{
		/// <summary>
		/// Gets or sets the update order. Setting it does not move an updateable that is already added; use
		/// <see cref="Services.Contracts.IRuntimeUpdateService.ChangeUpdateableOrder"/> for that.
		/// </summary>
		public int UpdateOrder { get; set; }

		/// <summary>
		/// Moves the updateable on by one frame.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void Update(GameTime gameTime);
	}
}
