using BaseContent.BaseContentConstants.Controls;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.Controls.Models.Contracts;
using Common.DiskModels.Tiling;
using Common.Tiling.Constants;
using Common.Tiling.Services.Contracts;
using Engine.Cameras.Services.Contracts;
using Engine.Controls.Models;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using LevelEditor.Scenes.Services.Contracts;
using Microsoft.Xna.Framework;

namespace LevelEditor.Scenes.Models
{
	/// <summary>
	/// Represents the component that places tiles when the cursor is clicked.
	/// </summary>
	/// <param name="sceneEditService">The scene edit service.</param>
	/// <param name="editorState">The editor state.</param>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="tileService">The tile service.</param>
	/// <param name="hoverStateService">The hover state service.</param>
	/// <param name="graphicService">The graphic service.</param>
	/// <param name="runtimeWorldDrawService">The runtime world draw service, which draws the background grid in the world.</param>
	/// <param name="cameraService">The camera service, whose view the background grid covers.</param>
	public sealed class AddTileComponent(ISceneEditService sceneEditService, EditorState editorState, ICursorService cursorService, ITileService tileService, IHoverStateService hoverStateService, IGraphicService graphicService, IRuntimeWorldDrawService runtimeWorldDrawService, ICameraService cameraService) : IAmACursorControlContextComponent
	{
		private readonly ISceneEditService _sceneEditService = sceneEditService;
		private readonly EditorState _editorState = editorState;
		private readonly ICursorService _cursorService = cursorService;
		private readonly ITileService _tileService = tileService;
		private readonly IHoverStateService _hoverStateService = hoverStateService;
		private readonly IGraphicService _graphicService = graphicService;
		private readonly IRuntimeWorldDrawService _runtimeWorldDrawService = runtimeWorldDrawService;
		private readonly ICameraService _cameraService = cameraService;

		/// <summary>
		/// The draw layer of the background grid, above the tiles and below the cursors. The editor places tiles on layer 1 of
		/// maps drawn from layer 0, so they draw on layer 1.
		/// </summary>
		private const int BackgroundGraphicDrawLayer = 2;

		/// <summary>
		/// Gets a value indicating whether the background grid is active.
		/// </summary>
		public bool BackgroundGraphicActive { get; private set; }

		/// <summary>
		/// Gets the background grid.
		/// </summary>
		public GridBackground BackgroundGraphic { get; private set; }

		/// <inheritdoc />
		public void ConsumeControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			var hoverState = this._hoverStateService.GetCursorHoverState();
			this.ConsumeControlState(gameTime, controlState, priorControlState, hoverState);
		}

		/// <inheritdoc />
		public void ConsumeControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState, HoverState hoverState)
		{
			if (false == controlState.ActionNameIsActive(BaseControlNames.LeftClick))
				return;

			if ((this._sceneEditService.CurrentScene is null) ||
				(this._editorState.AddTileParameters is null) ||
				(true == hoverState.IsOverUi))
				return;

			var tilePosition = this._tileService.GetLocalTileCoordinates(this._cursorService.CursorControlComponent.CursorPosition.Coordinates);
			var tileModel = new TileModel
			{
				Row = (int)tilePosition.Y / TileConstants.TILE_SIZE,
				Column = (int)tilePosition.X / TileConstants.TILE_SIZE,
				Graphic = this._editorState.AddTileParameters.TileGraphic,
			};
			var tile = this._tileService.GetTileFromModel(tileModel);
			this._sceneEditService.CurrentScene.TileMap.AddTile(1, tile);

			// The tile may have created a new layer, which is drawn once the map is added again.
			this._runtimeWorldDrawService.AddDrawableGroup(this._sceneEditService.CurrentScene.TileMap);
		}

		/// <summary>
		/// Sets the background grid's graphic.
		/// </summary>
		/// <param name="graphicModel">The graphic model, which should repeat to fill the size it is drawn at.</param>
		/// <param name="patternSize">The world distance after which the graphic's pattern repeats.</param>
		public void SetBackgroundGraphic(GraphicBaseModel graphicModel, int patternSize)
		{
			if ((this.BackgroundGraphic is not null) &&
				(true == this.BackgroundGraphicActive))
				this._runtimeWorldDrawService.RemoveDrawable(this.BackgroundGraphic);

			var graphic = this._graphicService.GetGraphicFromModel(graphicModel);
			this.BackgroundGraphic = new GridBackground
			{
				DrawLayer = BackgroundGraphicDrawLayer,
				Camera = this._cameraService.Camera,
				Graphic = graphic,
				PatternSize = patternSize,
			};

			if (true == this.BackgroundGraphicActive)
				this._runtimeWorldDrawService.AddDrawable(this.BackgroundGraphic);
		}

		/// <summary>
		/// Toggles the background grid.
		/// </summary>
		public void ToggleBackgroundGraphic()
		{
			if (true == this.BackgroundGraphicActive)
				this._runtimeWorldDrawService.RemoveDrawable(this.BackgroundGraphic);
			else
				this._runtimeWorldDrawService.AddDrawable(this.BackgroundGraphic);

			this.BackgroundGraphicActive = false == this.BackgroundGraphicActive;
		}
	}
}
