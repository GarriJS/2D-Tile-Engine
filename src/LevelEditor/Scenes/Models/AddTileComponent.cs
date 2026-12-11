using BaseContent.BaseContentConstants.Controls;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.Controls.Models.Contracts;
using Common.DiskModels.Tiling;
using Common.Tiling.Services.Contracts;
using Engine.Controls.Models;
using Engine.Core.Constants;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Graphics.Models;
using Engine.Graphics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using LevelEditor.Scenes.Services.Contracts;
using Microsoft.Xna.Framework;

namespace LevelEditor.Scenes.Models
{
	/// <summary>
	/// Represents a add tile Block.
	/// </summary>
	/// <remarks>
	/// Initializes a add tile control Block.
	/// </remarks>
	/// <param name="sceneEditService">The scene edit service.</param>
	/// <param name="editorState">The editor state.</param>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="tileService">The tile service.</param>
	/// <param name="hoverStateService">The hover state service.</param>
	/// <param name="independentGraphicService">The independent graphic service.</param>
	/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
	public sealed class AddTileComponent(ISceneEditService sceneEditService, EditorState editorState, ICursorService cursorService, ITileService tileService, IHoverStateService hoverStateService, IIndependentGraphicService independentGraphicService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService) : IAmACursorControlContextComponent
	{
		private readonly ISceneEditService _sceneEditService = sceneEditService;
		private readonly EditorState _editorState = editorState;
		private readonly ICursorService _cursorService = cursorService;
		private readonly ITileService _tileService = tileService;
		private readonly IHoverStateService _hoverStateService = hoverStateService;
		private readonly IIndependentGraphicService _independentGraphicService = independentGraphicService;
		private readonly IRuntimeOverlaidDrawService _runtimeOverlaidDrawService = runtimeOverlaidDrawService;

		/// <summary>
		/// Gets a value indicating whether the background TileGraphic is active.
		/// </summary>
		public bool BackgroundGraphicActive { get; private set; }

		/// <summary>
		/// Gets the background TileGraphic.
		/// </summary>
		public IndependentGraphic BackgroundGraphic { get; private set; }

		/// <summary>
		/// Consumes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		public void ConsumeControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			var hoverState = this._hoverStateService.GetCursorHoverState();
			this.ConsumeControlState(gameTime, controlState, priorControlState, hoverState);
		}

		/// <summary>
		/// Consumes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		/// <param name="hoverState">The hover state.</param>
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
		}

		/// <summary>
		/// Sets the background TileGraphic.
		/// </summary>
		/// <param name="textureRegionImageModel">The texture region image model.</param>
		public void SetBackgroundGraphic(GraphicBaseModel textureRegionImageModel)
		{
			var independentGraphicModel = new IndependentGraphicModel
			{
				Position = new PositionModel
				{
					X = 0,
					Y = 0,
				},
				Graphic = textureRegionImageModel
			};

			if ((this.BackgroundGraphic is not null) &&
				(true == this.BackgroundGraphicActive))
				this._runtimeOverlaidDrawService.RemoveDrawable(this.BackgroundGraphic);

			this.BackgroundGraphic = this._independentGraphicService.GetIndependentGraphicFromModel(independentGraphicModel);

			if (true == this.BackgroundGraphicActive)
				this._runtimeOverlaidDrawService.AddDrawable(this.BackgroundGraphic);
		}

		/// <summary>
		/// Toggles the background TileGraphic.
		/// </summary>
		public void ToggleBackgroundGraphic()
		{
			if (true == this.BackgroundGraphicActive)
				this._runtimeOverlaidDrawService.RemoveDrawable(this.BackgroundGraphic);
			else
				this._runtimeOverlaidDrawService.AddDrawable(this.BackgroundGraphic);

			this.BackgroundGraphicActive = false == this.BackgroundGraphicActive;
		}
	}
}
