using Common.UserInterface.Nodes;

namespace Common.Debugging.Services.Contracts
{
	/// <summary>
	/// Adds debug pictures for Common's features, such as outlining the user interface node under the cursor in debug mode.
	/// </summary>
	public interface ICommonDebugService
	{
		/// <summary>
		/// Outlines the bounds of the user interface node, until the bounds are cleared.
		/// </summary>
		/// <param name="node">The node.</param>
		public void ShowDebugUiBounds(UiNode node);

		/// <summary>
		/// Removes the outline of any user interface node.
		/// </summary>
		public void ClearDebugUiBounds();
	}
}
