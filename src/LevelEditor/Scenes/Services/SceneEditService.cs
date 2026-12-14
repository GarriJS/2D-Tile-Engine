using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Services.Contracts;
using Common.DiskModels.Tiling;
using Common.Scenes.Models;
using Common.Tiling.Models;
using Common.Tiling.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enum;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using LevelEditor.Controls.Contexts;
using LevelEditor.Scenes.Models;
using LevelEditor.Scenes.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LevelEditor.Scenes.Services
{
	/// <summary>
	/// Represents a scene edit service.
	/// </summary>
	/// <remarks>
	/// Initializes a new instance of the scene edit service.
	/// </remarks>
	/// <param name="areaService">The area service.</param>
	/// <param name="runtimeDrawService">The runtime draw service.</param>
	/// <param name="sceneEditorPanelService">The scene editor panel service.</param>
	/// <param name="controlService">The control service.</param>
	/// <param name="graphicsDeviceService">The graphics device service.</param>
	/// <param name="editorState">The editor state.</param>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="hoverStateService">The hover state service.</param>
	/// <param name="tileService">The tile service.</param>
	/// <param name="independentGraphicService">The independent graphic service.</param>
	/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
	/// <param name="assetService">The asset service.</param>
	public sealed class SceneEditService(IAreaService areaService, IRuntimeDrawService runtimeDrawService, ISceneEditorPanelService sceneEditorPanelService, IControlService controlService, IGraphicsDeviceService graphicsDeviceService, EditorState editorState, ICursorService cursorService, IHoverStateService hoverStateService, ITileService tileService, IIndependentGraphicService independentGraphicService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService, IAssetService assetService) : ISceneEditService
	{
		private readonly IAreaService _areaService = areaService;
		private readonly IRuntimeDrawService _runtimeDrawService = runtimeDrawService;
		private readonly ISceneEditorPanelService _sceneEditorPanelService = sceneEditorPanelService;
		private readonly IControlService _controlService = controlService;
		private readonly IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;
		private readonly EditorState _editorState = editorState;
		private readonly ICursorService _cursorService = cursorService;
		private readonly IHoverStateService _hoverStateService = hoverStateService;
		private readonly ITileService _tileService = tileService;
		private readonly IIndependentGraphicService _independentGraphicService = independentGraphicService;
		private readonly IRuntimeOverlaidDrawService _runtimeOverlaidDrawService = runtimeOverlaidDrawService;
		private readonly IAssetService _assetService = assetService;

		/// <summary>
		/// Gets the current scene.
		/// </summary>
		public Scene CurrentScene { get; private set; }

		/// <summary>
		/// Gets the add tile Block.
		/// </summary>
		public AddTileComponent AddTileComponent { get; private set; }

		/// <summary>
		/// Loads the content.
		/// </summary>
		public void LoadContent()
		{
			this.AddTileComponent = new AddTileComponent(this, this._editorState, this._cursorService, this._tileService, this._hoverStateService, this._independentGraphicService, this._runtimeOverlaidDrawService);
		}

		/// <summary>
		/// Creates a new scene.
		/// </summary>
		/// <param name="setCurrent">A value indicating whether to set the new scene as the current scene.</param>
		/// <param name="sceneName">The scene name.</param>
		/// <returns>The new scene.</returns>
		public Scene CreateNewScene(bool setCurrent, string sceneName = null)
		{
			var areaModel = new AreaModel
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
				DrawLayer = 1,
			};
			var result = this.CreateNewScene(setCurrent, tileMap, sceneName);

			return result;
		}

		/// <summary>
		/// Creates a new scene.
		/// </summary>
		/// <param name="setCurrent">A value indicating whether to set the new scene as the current scene.</param>
		/// <param name="tileMap">The tile map of the scene.</param>
		/// <param name="sceneName">The scene name.</param>
		/// <returns>The new scene.</returns>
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

		/// <summary>
		/// Restores the scene editing controls.
		/// </summary>
		public void RestoreSceneEditControls()
		{
			var sceneEditControlContext = new SceneEditControlContext(this._cursorService, this._hoverStateService, this.AddTileComponent);
			this._controlService.SetControlContext(sceneEditControlContext);
		}

		/// <summary>
		/// Unloads the current scene along with its editing user interface.
		/// </summary>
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
			this._runtimeDrawService.RemoveDrawable(this.CurrentScene.TileMap);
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

		/// <summary>
		/// Sets the current scene.
		/// </summary>
		/// <param name="scene"></param>
		public void SetCurrentScene(Scene scene)
		{
			this._sceneEditorPanelService.ShowSceneEditPanels();
			var sceneEditControlContext = new SceneEditControlContext(this._cursorService, this._hoverStateService, this.AddTileComponent);
			this._controlService.SetControlContext(sceneEditControlContext);

			if (this.CurrentScene?.TileMap is not null)
				this._runtimeDrawService.RemoveDrawable(this.CurrentScene.TileMap);

			this._runtimeDrawService.AddDrawable(scene.TileMap);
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
						Width = 320,
						Height = 320
					},
					DisplayArea = new SubAreaModel
					{
						Width = this._graphicsDeviceService.GraphicsDevice.Viewport.Width,
						Height = this._graphicsDeviceService.GraphicsDevice.Viewport.Height
					}
				}
			};
			this.AddTileComponent.SetBackgroundGraphic(simpleImageModel);

			if (false == this.AddTileComponent.BackgroundGraphicActive)
				this.AddTileComponent.ToggleBackgroundGraphic();

			this.CurrentScene = scene;
		}
	}
}
