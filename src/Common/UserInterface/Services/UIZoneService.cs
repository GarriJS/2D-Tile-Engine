using Common.Controls.CursorInteractions.Services.Contracts;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.Core.Constants;
using Common.DiskModels.UserInterface;
using Common.UserInterface.Enums;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Represents a user interface zone service.
	/// </summary>
	/// <remarks>
	/// Initializes the user interface zone service.
	/// </remarks>
	/// <param name="uiScreenService">The ui screen service.</param>
	/// <param name="imageService">The image service.</param>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="cursorInteractionService">The cursor interaction service.</param>
	/// <param name="scrollStateService">The scroll state service.</param>
	/// <param name="uiBlockService">The ui block service.</param>
	sealed public class UIZoneService(IUiScreenService uiScreenService, IImageService imageService, ICursorService cursorService, ICursorInteractionService cursorInteractionService, IScrollStateService scrollStateService, IUiBlockService uiBlockService) : IUiZoneService
	{
		readonly private IUiScreenService _uiScreenService = uiScreenService;
		readonly private IImageService _imageService = imageService;
		readonly private ICursorService _cursorService = cursorService;
		readonly private ICursorInteractionService _cursorInteractionService = cursorInteractionService;
		readonly private IScrollStateService _scrollStateService = scrollStateService;
		readonly private IUiBlockService _uiBlockService = uiBlockService;

        /// <summary>
        /// Gets the user interface zone from the model.
        /// </summary>
        /// <param name="uiZoneModel">The user interface model.</param>
        /// <returns>The user interface zone.</returns>
        public UiZone GetUiZoneFromModel(UiZoneModel uiZoneModel)
		{
			if (false == this._uiScreenService.UiScreenZones.TryGetValue(uiZoneModel.UiZonePositionType, out UiScreenZone uiScreenZone))
				uiScreenZone = this._uiScreenService.UiScreenZones[UiZonePositionType.Unknown];

			var blocks = new List<UiBlock>();

			foreach (var uiBlockModel in uiZoneModel.Blocks ?? [])
			{
				var block = this._uiBlockService.GetUiBlockFromModel(uiBlockModel);
				blocks.Add(block);
			}

			//if (((uiZoneModel.ScrollStateModel is null) ||
			//	 (true == uiZoneModel.ScrollStateModel.DisableScrolling)) &&
			//	(contentHeight > uiScreenZone.Area.Height))
			//{
			//	var exessHeight = contentHeight - uiScreenZone.Area.Height;
			//	var scrollableBlocks = blocks.Where(e => false == e.ScrollState?.DisableScrolling)
			//								 .ToArray();
			//	var splitExessHeight = exessHeight / scrollableBlocks.Length;

			//	foreach (var scrollableBlock in scrollableBlocks)
			//		scrollableBlock.ScrollState.MaxVisibleHeight -= splitExessHeight;
			//}

			IAmAGraphic background = null;

			if (uiZoneModel.BackgroundTexture is not null)
			{
				background = this._imageService.GetImageFromModel(uiZoneModel.BackgroundTexture);

				if ((true == uiZoneModel.ResizeTexture) ||
					(background is CompositeImage))
					background.SetDrawDimensions(uiScreenZone.Area.ToSubArea);
			}

			Cursor hoverCursor = null;

			if ((false == string.IsNullOrEmpty(uiZoneModel.HoverCursorName)) &&
				(false == this._cursorService.Cursors.TryGetValue(uiZoneModel.HoverCursorName, out hoverCursor)))
			{
				// LOGGING
			}

			var scrollState = this._scrollStateService.GetScrollStateFromModel(uiZoneModel.ScrollStateModel);
			var cursorConfiguration = this._cursorInteractionService.GetCursorConfiguration(uiScreenZone.Area.ToSubArea, null);
			var result = new UiZone
			{
				ResetCalculateCachedOffsets = true,
				Name = uiZoneModel.Name,
				DrawLayer = RunTimeConstants.BaseUiDrawLayer,
				VerticalJustificationType = uiZoneModel.VerticalJustificationType,
				Graphic = background,
				ScrollState = scrollState,
				HoverCursor = hoverCursor,
				CursorConfiguration = cursorConfiguration,
				UserInterfaceScreenZone = uiScreenZone
			};
			result.Blocks.AddRange(blocks);

			return result;
		}
	}
}
