using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.Core.Constants;
using Common.DiskModels.Controls;
using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enum;
using Engine.Graphics.Services.Contracts;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Common.Controls.Cursors.Services
{
	/// <summary>
	/// Represents a cursors service.
	/// </summary>
	/// <param name="graphicService">The graphic service.</param>
	/// <param name="functionService">The function service.</param>
	public sealed class CursorService(IGraphicService graphicService, IFunctionService functionService) : ICursorService
	{
		private readonly IGraphicService _graphicService = graphicService;
		private readonly IFunctionService _functionService = functionService;

		/// <summary>
		/// Gets or sets the cursor control component, which the module assigns once every service it depends on exists.
		/// </summary>
		public CursorControlComponent CursorControlComponent { get; set; }

		private readonly Dictionary<string, Cursor> _cursors = [];

		/// <summary>
		/// Gets the cursors.
		/// </summary>
		public IReadOnlyDictionary<string, Cursor> Cursors { get => this._cursors; }

		/// <summary>
		/// Loads the content.
		/// </summary>
		public void LoadContent()
		{
			//TODO find a better way to load the cursor
			var cursorModel = new CursorModel
			{
				CursorName = CommonCursorNames.BasicCursorName,
				AboveUi = true,
				Graphic = new SimpleImageModel
				{
					TextureName = "mouse",
					TextureRegion = new TextureRegionModel
					{
						TextureRegionType = TextureRegionType.Simple,
						TextureBox = new Rectangle
						{
							Width = 18,
							Height = 28
						},
						DisplayArea = new SubAreaModel
						{
							Width = 18,
							Height = 28
						}
					}
				}
			};
			var cursor = this.GetCursorFromModel(cursorModel, addCursor: true);
			this.CursorControlComponent.SetPrimaryCursor(cursor);
		}

		/// <summary>
		/// Gets the cursor from the model.
		/// </summary>
		/// <param name="cursorModel">The cursor model.</param>
		/// <param name="addCursor">A value indicating whether to add the cursors.</param>
		/// <param name="drawLayerOffset">The draw layer offset.</param>
		/// <returns>The cursor.</returns>
		public Cursor GetCursorFromModel(CursorModel cursorModel, bool addCursor = false, byte drawLayerOffset = 0)
		{
			if (cursorModel is null)
				return null;

			Action<Cursor, GameTime> cursorUpdater = null;

			// A cursor may have no updater, but a name that matches none is a mistake that would otherwise go unnoticed.
			if ((false == string.IsNullOrEmpty(cursorModel.CursorUpdaterName)) &&
				(false == this._functionService.TryGetFunction(cursorModel.CursorUpdaterName, out cursorUpdater)))
				throw new InvalidOperationException($"No cursor updater is registered for '{cursorModel.CursorUpdaterName}'.");

			var graphic = this._graphicService.GetGraphicFromModel(cursorModel.Graphic);
			var cursor = new Cursor
			{
				DrawLayer = (cursorModel.AboveUi ? RunTimeConstants.BaseAboveUiCursorDrawLayer : RunTimeConstants.BaseBelowUiCursorDrawLayer) + drawLayerOffset,
				UpdateOrder = RunTimeConstants.BaseCursorUpdateOrder,
				CursorName = cursorModel.CursorName,
				Offset = cursorModel.Offset,
				Position = this.CursorControlComponent.CursorPosition,
				Graphic = graphic,
				CursorUpdater = cursorUpdater
			};

			if (true == addCursor)
				this._cursors.Add(cursor.CursorName, cursor);

			return cursor;
		}
	}
}
