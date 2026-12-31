using Engine.Core.Initialization.Models.Contracts;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Initialization.Services.Contracts
{
	/// <summary>
	/// Answers questions about the game's loading instructions: which content managers there are, and which content of each
	/// kind each one loads. Services read the instructions through it rather than holding them.
	/// </summary>
	public interface ILoadingInstructionsService
	{
		/// <summary>
		/// Tries to get the content manager with the name.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="contentManager">The content manager, or null when none has the name.</param>
		/// <returns>A value indicating whether a content manager has the name.</returns>
		public bool TryGetContentManager(string contentManagerName, [NotNullWhen(true)] out ContentManager? contentManager);

		/// <summary>
		/// Gets the content manager names.
		/// </summary>
		/// <returns>A list of content manager names.</returns>
		public IList<string> GetContentManagerNames();

		/// <summary>
		/// Gets the names of the content of a kind that the content manager loads.
		/// </summary>
		/// <typeparam name="TContentKind">The content kind. Only linkages in its content folder are read.</typeparam>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>The content names, or an empty list when the kind or the content manager has none.</returns>
		public IList<string> GetContentNamesForContentManager<TContentKind>(string contentManagerName) where TContentKind : IAmAContentKind;
	}
}
