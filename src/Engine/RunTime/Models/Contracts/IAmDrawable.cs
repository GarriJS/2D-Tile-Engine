using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models.Contracts
{
    /// <summary>
    /// Represents something drawable.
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
