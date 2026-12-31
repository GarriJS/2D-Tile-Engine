using Common.Controls.Cursors.Models;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Microsoft.Xna.Framework;

namespace LevelEditor.Spritesheets.Services.Contracts
{
	/// <summary>
	/// Builds a panel with a button for each sprite of a spritesheet, and turns a click on one into a cursor that places that
	/// sprite as a tile.
	/// </summary>
	public interface ISpritesheetButtonService
	{
		/// <summary>
		/// The spritesheet button click event processor.
		/// </summary>
		/// <param name="node">The clicked button.</param>
		public void SpritesheetButtonClickEventProcessor(UiNode node);

		/// <summary>
		/// Updates the spritesheet button trailing cursor.
		/// </summary>
		/// <param name="cursor">The cursor.</param>
		/// <param name="gameTime">The game time.</param>
		public void SpritesheetButtonCursorUpdater(Cursor cursor, GameTime gameTime);

		/// <summary>
		/// Gets the panel model holding a button for each sprite of the spritesheet.
		/// </summary>
		/// <param name="spritesheetName">The spritesheet name.</param>
		/// <returns>The panel model.</returns>
		public PanelNodeModel GetSpritesheetPanelModel(string spritesheetName);

		/// <summary>
		/// Gets the user interface buttons for the spritesheet.
		/// </summary>
		/// <param name="spritesheetName">The spritesheet name.</param>
		/// <param name="spriteDimensions">The sprite dimensions.</param>
		/// <returns>The buttons, or null when the spritesheet is not loaded.</returns>
		public ButtonNodeModel[][] GetUiButtonsForSpritesheet(string spritesheetName, Point spriteDimensions);
	}
}
