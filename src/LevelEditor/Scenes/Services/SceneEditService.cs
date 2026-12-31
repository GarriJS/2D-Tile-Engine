using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Services.Contracts;
using Common.Scenes.Models;
using Common.Tiling.Models;
using Common.Tiling.Services.Contracts;
using Engine.Cameras.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Areas.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using LevelEditor.Controls.Contexts;
using LevelEditor.Scenes.Models;
using LevelEditor.Scenes.Services.Contracts;
using Microsoft.Xna.Framework;

namespace LevelEditor.Scenes.Services
{
	/// <summary>
	/// Keeps the current scene, draws its tile map in the world and switches to the scene edit control context while editing.
	/// </summary>
	/// <param name="areaService">The area service.</param>
	/// <param name="runtimeWorldDrawService">The runtime world draw service.</param>
	/// <param name="sceneEditorPanelService">The scene editor panel service.</param>
	/// <param name="controlService">The control service.</param>
	/// <param name="editorState">The editor state.</param>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="hoverStateService">The hover state service.</param>
	/// <param name="tileService">The tile service.</param>
	/// <param name="graphicService">The graphic service.</param>
	/// <param name="cameraService">The camera service.</param>
	/// <param name="assetService">The asset service.</param>
	public sealed class SceneEditService(IAreaService areaService, IRuntimeWorldDrawService runtimeWorldDrawService, ISceneEditorPanelService sceneEditorPanelService, IControlService controlService, EditorState editorState, ICursorService cursorService, IHoverStateService hoverStateService, ITileService tileService, IGraphicService graphicService, ICameraService cameraService, IAssetService assetService) : ISceneEditService
	{
		private readonly IAreaService _areaService = areaService;
		private readonly IRuntimeWorldDrawService _runtimeWorldDrawService = runtimeWorldDrawService;
		private readonly ISceneEditorPanelService _sceneEditorPanelService = sceneEditorPanelService;
		private readonly IControlService _controlService = controlService;
		private readonly EditorState _editorState = editorState;
		private readonly ICursorService _cursorService = cursorService;
		private readonly IHoverStateService _hoverStateService = hoverStateService;
		private readonly ITileService _tileService = tileService;
		private readonly IGraphicService _graphicService = graphicService;
		private readonly ICameraService _cameraService = cameraService;
		private readonly IAssetService _assetService = assetService;

		/// <summary>
		/// The world distance after which the background grid's texture repeats.
		/// </summary>
		private const int GridPatternSize = 320;

		/// <inheritdoc />
		public Scene CurrentScene { get; private set; }

		/// <inheritdoc />
		public AddTileComponent AddTileComponent { get; private set; }

		/// <inheritdoc />
		public void LoadContent()
		{
			this.AddTileComponent = new AddTileComponent(this, this._editorState, this._cursorService, this._tileService, this._hoverStateService, this._graphicService, this._runtimeWorldDrawService, this._cameraService);
		}

		/// <inheritdoc />
		public Scene CreateNewScene(bool setCurrent, string sceneName = null)
		{
			var areaModel = new SimpleAreaModel
			{
				Position = new PositionModel
				{
					X = 0,
					Y = 0,
				},
				Width = 0,
				Height = 0,
			};
			var area = this._areaService.GetAreaFromModel(areaModel);
			var tileMap = new TileMap
			{
				TileMapName = $"Test TileMap",
				Area = area,
				DrawLayer = 0,
			};
			var result = this.CreateNewScene(setCurrent, tileMap, sceneName);

			return result;
		}

		/// <inheritdoc />
		public Scene CreateNewScene(bool setCurrent, TileMap tileMap, string sceneName = null)
		{
			var scene = new Scene
			{
				TileMap = tileMap,
				SceneName = sceneName,
			};

			if (true == setCurrent)
				this.SetCurrentScene(scene);

			return scene;
		}

		/// <inheritdoc />
		public void RestoreSceneEditControls()
		{
			var sceneEditControlContext = new SceneEditControlContext(this._cursorService, this._hoverStateService, this.AddTileComponent);
			this._controlService.SetControlContext(sceneEditControlContext);
		}

		/// <inheritdoc />
		public void UnloadCurrentScene()
		{
			if (this.CurrentScene is null)
				return;

			this.RemoveCurrentScene();

			// Nothing refers to the scene any more, so its textures can be unloaded. This is a separate call from the removal so
			// that nothing left over from it still refers to the scene.
			this._assetService.CollectAndSweep();
		}

		/// <summary>
		/// Removes the current scene along with its editing user interface.
		/// </summary>
		private void RemoveCurrentScene()
		{
			this._runtimeWorldDrawService.RemoveDrawableGroup(this.CurrentScene.TileMap);
			this._sceneEditorPanelService.HideSceneEditPanels();

			if (true == this.AddTileComponent.BackgroundGraphicActive)
				this.AddTileComponent.ToggleBackgroundGraphic();

			this._editorState.AddTileParameters = null;

			if (true == this._cursorService.Cursors.TryGetValue(CommonCursorNames.BasicCursorName, out var basicCursor))
				this._cursorService.CursorControlComponent.SetPrimaryCursor(basicCursor, maintainHoverState: true);

			this._cursorService.CursorControlComponent.ClearSecondaryCursors();
			var startControlContext = new LevelEditorStartControlContext(this._cursorService, this._hoverStateService);
			this._controlService.SetControlContext(startControlContext);
			this.CurrentScene = null;
		}

		/// <inheritdoc />
		public void SetCurrentScene(Scene scene)
		{
			this._sceneEditorPanelService.ShowSceneEditPanels();
			var sceneEditControlContext = new SceneEditControlContext(this._cursorService, this._hoverStateService, this.AddTileComponent);
			this._controlService.SetControlContext(sceneEditControlContext);

			if (this.CurrentScene?.TileMap is not null)
				this._runtimeWorldDrawService.RemoveDrawableGroup(this.CurrentScene.TileMap);

			this._runtimeWorldDrawService.AddDrawableGroup(scene.TileMap);

			// The grid is resized to the camera's view each draw, so its display area here is only a starting size.
			var simpleImageModel = new SimpleImageModel
			{
				TextureName = "tile_grid_light",
				TextureRegion = new TextureRegionModel
				{
					TextureRegionType = TextureRegionType.Tile,
					TextureBox = new Rectangle
					{
						X = 0,
						Y = 0,
						Width = GridPatternSize,
						Height = GridPatternSize
					},
					DisplayArea = new SubAreaModel
					{
						Width = GridPatternSize,
						Height = GridPatternSize
					}
				}
			};
			this.AddTileComponent.SetBackgroundGraphic(simpleImageModel, GridPatternSize);

			if (false == this.AddTileComponent.BackgroundGraphicActive)
				this.AddTileComponent.ToggleBackgroundGraphic();

			this.CurrentScene = scene;
		}
	}
}
