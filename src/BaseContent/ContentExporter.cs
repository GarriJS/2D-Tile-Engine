using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BaseContent
{
	/// <summary>
	/// Represents a content exporter
	/// </summary>
	/// <param name="contentManagerName">The content manager name.</param>
	public sealed class ContentExporter(string contentManagerName) : IAmAContentExporter
	{
		/// <summary>
		/// Gets the content manager name, which is also the name of the content's folder.
		/// </summary>
		public string ContentManagerName { get; } = contentManagerName;

		/// <summary>
		/// Gets or sets the initial disc models.
		/// </summary>
		public List<object> InitialDiscModels { get; set; }

		/// <summary>
		/// Gets the names of the controls files.
		/// </summary>
		/// <returns>The control names.</returns>
		public List<string> GetControlNames()
		{
			var result = this.GetFileNames("Controls");

			return result;
		}

		/// <summary>
		/// Gets the names of the fonts.
		/// </summary>
		/// <returns>The font names.</returns>
		public List<string> GetFontNames()
		{
			var result = this.GetFileNames("Fonts");

			return result;
		}

		/// <summary>
		/// Gets the names of the images.
		/// </summary>
		/// <returns>The image names.</returns>
		public List<string> GetImageNames()
		{
			var result = this.GetFileNames("Images");

			return result;
		}

		/// <summary>
		/// Gets the names of the tile sets.
		/// </summary>
		/// <returns>The tile set names.</returns>
		public List<string> GetTilesetNames()
		{
			var result = this.GetFileNames("Tilesets");

			return result;
		}

		/// <summary>
		/// Creates the content manager, which loads the compiled content from the program's folder.
		/// </summary>
		/// <param name="graphicsDeviceManager">The graphics device manager.</param>
		/// <returns>The content manager.</returns>
		public ContentManager InitializeContentManager(GraphicsDeviceManager graphicsDeviceManager)
		{
			var serviceProvider = new BaseServiceProvider(graphicsDeviceManager);
			var contentManager = new ContentManager(serviceProvider, AppContext.BaseDirectory);

			return contentManager;
		}

		/// <summary>
		/// Gets the names, without extensions, of the files in one of this content's folders.
		/// </summary>
		/// <remarks>
		/// The folders are found from the program's folder, where the build puts the compiled content, so the content is found
		/// whatever the working directory is.
		/// </remarks>
		/// <param name="folderName">The folder inside the content, such as Fonts.</param>
		/// <returns>The file names, which are none when the folder does not exist.</returns>
		private List<string> GetFileNames(string folderName)
		{
			var folderPath = Path.Combine(AppContext.BaseDirectory, this.ContentManagerName, folderName);

			if (false == Directory.Exists(folderPath))
				return [];

			var filePaths = Directory.GetFiles(folderPath);
			var result = filePaths.Select(Path.GetFileNameWithoutExtension)
								  .ToList();

			return result;
		}
	}
}
