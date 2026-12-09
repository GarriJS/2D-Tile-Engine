using Common.UserInterface.Nodes;

namespace Common.Debugging.Services.Contracts
{
	/// <summary>
	/// Represents a common debug service.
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
