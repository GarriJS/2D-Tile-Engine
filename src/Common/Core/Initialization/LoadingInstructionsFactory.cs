using BaseContent;
using Engine.Core.Initialization.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace Common.Core.Initialization
{
	/// <summary>
	/// Represents a factory of the loading instructions of a set of content exporters.
	/// </summary>
	public static class LoadingInstructionsFactory
	{
		/// <summary>
		/// Gets the loading instructions, linking each exported name to the content manager it loads from.
		/// </summary>
		/// <param name="contentExporters">The content exporters.</param>
		/// <param name="graphicsDeviceManager">The graphics device manager.</param>
		/// <returns>The loading instructions.</returns>
		public static LoadingInstructions GetLoadingInstructions(IEnumerable<IAmAContentExporter> contentExporters, GraphicsDeviceManager graphicsDeviceManager)
		{
			var contentManagers = new Dictionary<string, ContentManager>();
			var controlLinkages = new List<ContentManagerLinkage>();
			var fontLinkages = new List<ContentManagerLinkage>();
			var tilesetLinkages = new List<ContentManagerLinkage>();
			var imageLinkages = new List<ContentManagerLinkage>();

			foreach (var contentExporter in contentExporters)
			{
				var contentManager = contentExporter.InitializeContentManager(graphicsDeviceManager);
				var controlNames = contentExporter.GetControlNames();
				var fontNames = contentExporter.GetFontNames();
				var tilesetNames = contentExporter.GetTilesetNames();
				var imageNames = contentExporter.GetImageNames();

				contentManagers.Add(contentExporter.ContentManagerName, contentManager);
				AddLinkages(controlLinkages, contentExporter.ContentManagerName, controlNames);
				AddLinkages(fontLinkages, contentExporter.ContentManagerName, fontNames);
				AddLinkages(tilesetLinkages, contentExporter.ContentManagerName, tilesetNames);
				AddLinkages(imageLinkages, contentExporter.ContentManagerName, imageNames);
			}

			var result = new LoadingInstructions
			{
				ContentManagers = contentManagers,
				FontLinkages = fontLinkages,
				ImageLinkages = imageLinkages,
				TilesetLinkages = tilesetLinkages,
				ControlLinkages = controlLinkages,
			};

			return result;
		}

		/// <summary>
		/// Adds a linkage to the content manager for each name.
		/// </summary>
		/// <param name="linkages">The linkages to add to.</param>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="contentNames">The content names.</param>
		private static void AddLinkages(List<ContentManagerLinkage> linkages, string contentManagerName, IEnumerable<string> contentNames)
		{
			foreach (var contentName in contentNames)
			{
				var linkage = new ContentManagerLinkage
				{
					ContentManagerName = contentManagerName,
					ContentName = contentName,
				};

				linkages.Add(linkage);
			}
		}
	}
}
