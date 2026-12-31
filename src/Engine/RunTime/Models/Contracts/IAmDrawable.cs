using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models.Contracts
{
	/// <summary>
	/// Represents something that draws itself where it is, and can be added to a draw runtime. Lower draw layers are drawn
	/// first, so higher layers appear on top.
	/// </summary>
	public interface IAmDrawable
	{
		/// <summary>
		/// Gets or sets the draw layer.
		/// </summary>
		public int DrawLayer { get; set; }

		/// <summary>
		/// Draws the drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext);
	}
}
