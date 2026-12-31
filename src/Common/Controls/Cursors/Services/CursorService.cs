using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.Core.Constants;
using Common.DiskModels.Controls;
using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Engine.Graphics.Services.Contracts;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Common.Controls.Cursors.Services
{
	/// <summary>
	/// Builds cursors, looking up each cursor's updater by name, and makes the basic cursor the primary one when content loads.
	/// </summary>
	/// <param name="graphicService">The graphic service.</param>
	/// <param name="functionService">The function service.</param>
	public sealed class CursorService(IGraphicService graphicService, IFunctionService functionService) : ICursorService
	{
		private readonly IGraphicService _graphicService = graphicService;
		private readonly IFunctionService _functionService = functionService;

		/// <inheritdoc />
		/// <remarks>The module assigns this once every service it depends on exists.</remarks>
		public CursorControlComponent CursorControlComponent { get; set; }

		private readonly Dictionary<string, Cursor> _cursors = [];

		/// <inheritdoc />
		public IReadOnlyDictionary<string, Cursor> Cursors { get => this._cursors; }

		/// <inheritdoc />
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

		/// <inheritdoc />
		public Cursor GetCursorFromModel(CursorModel cursorModel, bool addCursor = false, byte drawLayerOffset = 0)
		{
			if (cursorModel is null)
				return null;

			Action<Cursor, GameTime> cursorUpdater = null;

			// A cursor may have no updater, but a name that matches none, or a function of the wrong type, is a mistake that
			// would otherwise go unnoticed, so it throws.
			if (false == string.IsNullOrEmpty(cursorModel.CursorUpdaterName))
				cursorUpdater = this._functionService.GetFunction<Action<Cursor, GameTime>>(cursorModel.CursorUpdaterName);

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
