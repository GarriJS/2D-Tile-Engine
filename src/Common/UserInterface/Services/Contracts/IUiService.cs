using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Engine.Controls.Models;
using Engine.Core.Contracts;
using Microsoft.Xna.Framework;

namespace Common.UserInterface.Services.Contracts
{
	/// <summary>
	/// Owns the user interface screen, and runs and draws it.
	/// </summary>
	public interface IUiService : IPostLoadInitialize
	{
		/// <summary>
		/// Gets the screen.
		/// </summary>
		public UiScreen Screen { get; }

		/// <summary>
		/// Gets the pointer.
		/// </summary>
		public UiPointer Pointer { get; }

		/// <summary>
		/// Creates the node and its children from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The node.</returns>
		public UiNode Build(UiNodeModel model);

		/// <summary>
		/// Creates a panel from the model and adds it to the screen.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The panel.</returns>
		public UiNode AddPanel(PanelNodeModel model);

		/// <summary>
		/// Creates a panel from the model and opens it as a modal.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The modal.</returns>
		public UiNode ShowModal(PanelNodeModel model);

		/// <summary>
		/// Removes the node with the id from the screen, or from its parent when it is not at the top.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <returns>A value indicating whether a node was removed.</returns>
		public bool Remove(string id);

		/// <summary>
		/// Determines whether the user interface claims the point, so that the world below should ignore it.
		/// </summary>
		/// <param name="point">The point.</param>
		/// <returns>A value indicating whether the user interface claims the point.</returns>
		public bool ClaimsPointer(Vector2 point);

		/// <summary>
		/// Lays out the screen and processes the pointer. Call once a frame.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		public void Update(GameTime gameTime, ControlState controlState);
	}
}
