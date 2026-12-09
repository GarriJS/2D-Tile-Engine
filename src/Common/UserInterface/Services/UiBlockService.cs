using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.DiskModels.UserInterface;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Models.SubAreas;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Represents a user interface block service.
	/// </summary>
	/// <remarks>
	/// Initializes the user interface block service.
	/// </remarks>
	/// <param name="imageService">The image service.</param>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="scrollStateService">The scroll state service.</param>
	/// <param name="uiMarginService">The ui margin service.</param>
	/// <param name="uiRowService">The ui row service.</param>
	sealed public class UiBlockService(IImageService imageService, ICursorService cursorService, IScrollStateService scrollStateService, IUiMarginService uiMarginService, IUiRowService uiRowService) : IUiBlockService
	{
		readonly private IImageService _imageService = imageService;
		readonly private ICursorService _cursorService = cursorService;
		readonly private IScrollStateService _scrollStateService = scrollStateService;
		readonly private IUiMarginService _uiMarginService = uiMarginService;
		readonly private IUiRowService _uiRowService = uiRowService;

		/// <summary>
		/// Get the user interface block from the model.
		/// </summary>
		/// <param name="uiBlockModel">The user interface block model.</param>
		/// <param name="outterArea">The encapsulating area of the block.</param>
		/// <returns>The user interface block.</returns>
		public UiBlock GetUiBlockFromModel(UiBlockModel uiBlockModel, SubArea outterArea = null)
		{
			var rows = new List<UiRow>();

			foreach (var rowModel in uiBlockModel.Rows ?? [])
			{
				var row = this._uiRowService.GetUiRowFromModel(rowModel);
				rows.Add(row);
			}

			var margin = this._uiMarginService.GetUiMarginFromModel(uiBlockModel.Margin); 
			IAmAGraphic background = null;

			if (uiBlockModel.BackgroundTexture is not null)
				background = this._imageService.GetImageFromModel(uiBlockModel.BackgroundTexture);

			Cursor hoverCursor = null;

			if ((false == string.IsNullOrEmpty(uiBlockModel.HoverCursorName)) &&
				(false == this._cursorService.Cursors.TryGetValue(uiBlockModel.HoverCursorName, out hoverCursor)))
			{
				// LOGGING
			}

			var scrollState = this._scrollStateService.GetScrollStateFromModel(uiBlockModel.ScrollStateModel);
			var result = new UiBlock
			{
				UiRowService = this._uiRowService,
				Name = uiBlockModel.Name,
				ResizeTexture = uiBlockModel.ResizeTexture,
				FlexRows = uiBlockModel.FlexRows,
				ExtendBackgroundToMargin = uiBlockModel.ExtendBackgroundToMargin,
				Margin = margin,
				HorizontalJustificationType = uiBlockModel.HorizontalJustificationType,
				VerticalJustificationType = uiBlockModel.VerticalJustificationType,
				Graphic = background,
				ScrollState = scrollState,
				HoverCursor = hoverCursor,
			};
			result._rows.AddRange(rows);

			return result;
		}
	}
}
