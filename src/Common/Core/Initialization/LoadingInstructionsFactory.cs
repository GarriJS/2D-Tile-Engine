using BaseContent;
using Common.Tiling.Models;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.BuiltIn;
using Engine.Core.Initialization.Models.Contracts;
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
			var linkages = new List<ContentManagerLinkage>();

			foreach (var contentExporter in contentExporters)
			{
				var contentManager = contentExporter.InitializeContentManager(graphicsDeviceManager);

				contentManagers.Add(contentExporter.ContentManagerName, contentManager);
				AddLinkages<ControlContentKind>(linkages, contentExporter);
				AddLinkages<FontContentKind>(linkages, contentExporter);
				AddLinkages<ImageContentKind>(linkages, contentExporter);
				AddLinkages<SoundEffectContentKind>(linkages, contentExporter);
				AddLinkages<TileSetContentKind>(linkages, contentExporter);
			}

			var result = new LoadingInstructions
			{
				ContentManagers = contentManagers,
				Linkages = linkages,
			};

			return result;
		}

		/// <summary>
		/// Adds a linkage of the content kind for each piece of content the exporter has in the kind's folder.
		/// </summary>
		/// <typeparam name="TContentKind">The content kind.</typeparam>
		/// <param name="linkages">The linkages to add to.</param>
		/// <param name="contentExporter">The content exporter.</param>
		private static void AddLinkages<TContentKind>(List<ContentManagerLinkage> linkages, IAmAContentExporter contentExporter) where TContentKind : IAmAContentKind
		{
			var contentNames = contentExporter.GetContentNames(TContentKind.ContentFolder);

			foreach (var contentName in contentNames)
			{
				var linkage = new ContentManagerLinkage
				{
					ContentManagerName = contentExporter.ContentManagerName,
					ContentFolder = TContentKind.ContentFolder,
					ContentName = contentName,
				};

				linkages.Add(linkage);
			}
		}
	}
}
