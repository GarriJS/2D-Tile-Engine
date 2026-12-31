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
	/// Keeps tile maps as JSON files in the level editor content's <c>TileMaps</c> folder.
	/// </summary>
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

		/// <inheritdoc />
		public string[] GetSavedTileMapNames()
		{
			var result = this._jsonService.GetJsonFileNames(ContentManagerParams.ContentManagerName, TileMapFolderName);

			return result;
		}

		/// <inheritdoc />
		public bool SavedTileMapExists(string tileMapName)
		{
			var filePath = this._jsonService.GetJsonFilePath(ContentManagerParams.ContentManagerName, TileMapFolderName, tileMapName);

			var result = File.Exists(filePath);

			return result;
		}

		/// <inheritdoc />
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

		/// <inheritdoc />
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
