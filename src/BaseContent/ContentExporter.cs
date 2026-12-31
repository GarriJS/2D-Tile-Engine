using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BaseContent
{
	/// <summary>
	/// Represents a content project whose compiled content sits in a folder named after its content manager.
	/// </summary>
	/// <param name="contentManagerName">The content manager name.</param>
	public sealed class ContentExporter(string contentManagerName) : IAmAContentExporter
	{
		/// <inheritdoc />
		/// <remarks>This is also the name of the content's folder.</remarks>
		public string ContentManagerName { get; } = contentManagerName;

		/// <inheritdoc />
		public List<object> InitialDiscModels { get; set; }

		/// <inheritdoc />
		/// <remarks>Loads the compiled content from the program's folder.</remarks>
		public ContentManager InitializeContentManager(GraphicsDeviceManager graphicsDeviceManager)
		{
			var serviceProvider = new BaseServiceProvider(graphicsDeviceManager);
			var contentManager = new ContentManager(serviceProvider, AppContext.BaseDirectory);

			return contentManager;
		}

		/// <inheritdoc />
		/// <remarks>
		/// The names are the file names without extensions. The folders are found from the program's folder, where the build
		/// puts the compiled content, so the content is found whatever the working directory is.
		/// </remarks>
		public List<string> GetContentNames(string folderName)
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
