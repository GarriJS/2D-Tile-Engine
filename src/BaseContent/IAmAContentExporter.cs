using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace BaseContent
{
	/// <summary>
	/// Represents a content exporter
	/// </summary>
	public interface IAmAContentExporter
	{
		/// <summary>
		/// Gets or sets the content manager name.
		/// </summary>
		public string ContentManagerName { get; }

		/// <summary>
		/// Gets or sets the initial disc models.
		/// </summary>
		public List<object> InitialDiscModels { get; set; }

		/// <summary>
		/// Gets the names of the content in one of this content's folders.
		/// </summary>
		/// <remarks>
		/// The folder of each kind of content is named by the kind that uses it, so the caller gives it rather than the exporter
		/// knowing the kinds.
		/// </remarks>
		/// <param name="folderName">The folder inside the content, such as Fonts.</param>
		/// <returns>The content names, which are none when the folder does not exist.</returns>
		public List<string> GetContentNames(string folderName);

		/// <summary>
		/// Initializes the content manager.
		/// </summary>
		/// <param name="graphicsDeviceManager">The graphics device manager.</param>
		/// <returns>The content manager.</returns>
		public ContentManager InitializeContentManager(GraphicsDeviceManager graphicsDeviceManager);
	}
}
