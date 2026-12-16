using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Initialization.Services.Contracts
{
	/// <summary>
	/// Represents a loading instructions service.
	/// </summary>
	public interface ILoadingInstructionsService
	{
		/// <summary>
		/// Tries to get the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="contentManager">The content manager.</param>
		/// <returns>A value indicating whether the content manager was returned.</returns>
		public bool TryGetContentManager(string contentManagerName, [NotNullWhen(true)] out ContentManager? contentManager);

		/// <summary>
		/// Gets the content manager names.
		/// </summary>
		/// <returns>A list of content manager names.</returns>
		public IList<string> GetContentManagerNames();

		/// <summary>
		/// Gets the control names for the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>A list of control names for the content manager name.</returns>
		public IList<string> GetControlNamesForContentManager(string contentManagerName);

		/// <summary>
		/// Gets the font names for the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>A list of font names for the content manager name.</returns>
		public IList<string> GetFontNamesForContentManager(string contentManagerName);

		/// <summary>
		/// Gets the tile set names for the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>A list of tile set names for the content manager name.</returns>
		public IList<string> GetTileSetNamesForContentManager(string contentManagerName);

		/// <summary>
		/// Gets the image names for the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>A list of image names for the content manager name.</returns>
		public IList<string> GetImageNamesForContentManager(string contentManagerName);
	}
}
