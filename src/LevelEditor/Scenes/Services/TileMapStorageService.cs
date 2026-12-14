using Common.DiskModels.Tiling;
using Common.DiskModels.Tiling.Options;
using Engine.Core.Files.Services.Contracts;
using Engine.DiskModels;
using LevelEditor.LevelEditorContent;
using LevelEditor.Scenes.Services.Contracts;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace LevelEditor.Scenes.Services
{
	/// <summary>
	/// Represents a tile map storage service.
	/// </summary>
	/// <remarks>
	/// Initializes a new instance of the tile map storage service.
	/// </remarks>
	/// <param name="jsonService">The json service.</param>
	/// <param name="diskModelTypeResolver">The disk model type resolver.</param>
	public sealed class TileMapStorageService(IJsonService jsonService, DiskModelTypeResolver diskModelTypeResolver) : ITileMapStorageService
	{
		private readonly IJsonService _jsonService = jsonService;
		private readonly JsonSerializerOptions _tileMapOptions = TilingOptions.CreateTileMapOptions(diskModelTypeResolver);

		/// <summary>
		/// The folder the tile maps are stored in.
		/// </summary>
		private const string TileMapFolderName = "TileMaps";

		/// <summary>
		/// Gets the names of the tile maps saved on disk.
		/// </summary>
		/// <returns>The saved tile map names.</returns>
		public string[] GetSavedTileMapNames()
		{
			var result = this._jsonService.GetJsonFileNames(ContentManagerParams.ContentManagerName, TileMapFolderName);

			return result;
		}

		/// <summary>
		/// Determines whether a tile map has been saved under the name.
		/// </summary>
		/// <param name="tileMapName">The tile map name.</param>
		/// <returns>A value indicating whether the tile map exists.</returns>
		public bool SavedTileMapExists(string tileMapName)
		{
			var filePath = this._jsonService.GetJsonFilePath(ContentManagerParams.ContentManagerName, TileMapFolderName, tileMapName);

			var result = File.Exists(filePath);

			return result;
		}

		/// <summary>
		/// Saves the tile map model under its own tile map name.
		/// </summary>
		/// <param name="tileMapModel">The tile map model.</param>
		/// <returns>A value indicating whether the tile map model was saved.</returns>
		public bool SaveTileMap(TileMapModel tileMapModel)
		{
			var tileMapName = tileMapModel?.TileMapName;

			if (false == this._jsonService.IsValidFileName(tileMapName))
			{
				Debug.WriteLine($"Saving failed, invalid tile map name: '{tileMapName}'");

				return false;
			}

			try
			{
				var filePath = this._jsonService.GetJsonFilePath(ContentManagerParams.ContentManagerName, TileMapFolderName, tileMapName, createDirectoryIfDoesNotExist: true);
				var serializer = new ModelSerializer<TileMapModel>();
				serializer.Serialize(filePath, tileMapModel, this._tileMapOptions);
			}
			catch (Exception ex)
			{
				Debug.WriteLine($"Saving failed for '{tileMapName}': {ex.Message}");

				return false;
			}

			return true;
		}

		/// <summary>
		/// Loads the tile map model.
		/// </summary>
		/// <param name="tileMapName">The tile map name.</param>
		/// <returns>The tile map model, or null when the file is missing or cannot be read.</returns>
		public TileMapModel LoadTileMapModel(string tileMapName)
		{
			try
			{
				var serializer = new ModelSerializer<TileMapModel>();
				using var tileMapStream = this._jsonService.GetJsonFileStream(ContentManagerParams.ContentManagerName, TileMapFolderName, tileMapName);

				if (tileMapStream is null)
				{
					Debug.WriteLine($"Loading failed, no saved tile map named '{tileMapName}'");

					return null;
				}

				var tileMapModel = serializer.Deserialize(tileMapStream, this._tileMapOptions);

				return tileMapModel;
			}
			catch (Exception ex)
			{
				Debug.WriteLine($"Loading failed for '{tileMapName}': {ex.Message}");

				return null;
			}
		}
	}
}
