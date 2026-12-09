using Common.UserInterface.Nodes;

namespace LevelEditor.Scenes.Services.Contracts
{
	/// <summary>
	/// Represents a scene cursor interaction service.
	/// </summary>
	public interface ISceneCursorInteractionService
	{
		/// <summary>
		/// Process the unload scene button click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessUnloadSceneButtonClickEvent(UiNode node);

		/// <summary>
		/// Process the close save scene modal click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessCloseSaveSceneModalClickEvent(UiNode node);

		/// <summary>
		/// Process the create scene button click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void PrcoessCreateSceneButtonClickEvent(UiNode node);

		/// <summary>
		/// Process the load scene button click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessLoadSceneButtonClickEvent(UiNode node);

		/// <summary>
		/// Process the toggle tile grid click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessToggleTileGridClickEvent(UiNode node);

		/// <summary>
		/// Process the save scene button click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessSaveSceneButtonClickEvent(UiNode node);

		/// <summary>
		/// Opens the save scene modal.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessOpenSaveSceneModalClickEvent(UiNode node);
	}
}
