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
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Represents a user interface zone service.
	/// </summary>
	/// <remarks>
	/// Initializes the user interface zone service.
	/// </remarks>
	/// <param name="gameServices">The game services.</param>
	sealed public class UIZoneService(GameServiceContainer gameServices) : IUiZoneService
	{
		readonly private GameServiceContainer _gameServices = gameServices;

        /// <summary>
        /// Tries to unload the user interface zones by name.
        /// </summary>
        /// <param name="uiZoneName">The name of the user interface zone.</param>
        /// <param name="inActiveGroupOnly">Indicates whether to unload only from the active user interface group.</param>
        /// <returns>A value indicating whether the user interface zones were successfully unloaded.</returns>
        public bool TryUnloadUserInterfaceZonesByName(string uiZoneName, bool inActiveGroupOnly)
		{
			var uiGroupService = this._gameServices.GetService<IUiGroupService>();
			UiZone[] uiZones;

			if (true == inActiveGroupOnly)
			{
				var uiGroup = uiGroupService.GetActiveUserInterfaceGroup();

				if (uiGroup is null)
					return false;

				uiZones = [.. uiGroup._zones.Where(e => e.Name == uiZoneName)];
				uiGroup._zones.RemoveAll(uiZones.Contains);
			}
			else 
			{
				uiZones = [.. uiGroupService.UserInterfaceGroups.SelectMany(e => e._zones).Where(e => e.Name == uiZoneName)];

				foreach (var uiGroup in uiGroupService.UserInterfaceGroups)
				{
					uiGroup._zones.RemoveAll(uiZones.Contains);
				}
			}

			if (0 == uiZones.Length)
				return false;

			var runtimeOverlaidDrawService = this._gameServices.GetService<IRuntimeOverlaidDrawService>();

            foreach (var uiZone in uiZones)
			{
                runtimeOverlaidDrawService.RemoveDrawable(uiZone);
				uiZone.Dispose();
            }

			return true;
        }

        /// <summary>
        /// Gets the user interface zone from the model.
        /// </summary>
        /// <param name="uiZoneModel">The user interface model.</param>
        /// <returns>The user interface zone.</returns>
        public UiZone GetUiZoneFromModel(UiZoneModel uiZoneModel)
		{
			var uiZoneService = this._gameServices.GetService<IUiScreenService>();
			var imageService = this._gameServices.GetService<IImageService>();
			var cursorService = this._gameServices.GetService<ICursorService>();
			var cursorInteractionService = this._gameServices.GetService<ICursorInteractionService>();
			var scrollStateService = this._gameServices.GetService<IScrollStateService>();
			var uiBlockService = this._gameServices.GetService<IUiBlockService>();

			if (false == uiZoneService.UiScreenZones.TryGetValue(uiZoneModel.UiZonePositionType, out UiScreenZone uiScreenZone))
				uiScreenZone = uiZoneService.UiScreenZones[UiZonePositionType.Unknown];

			var blocks = new List<UiBlock>();

			foreach (var uiBlockModel in uiZoneModel.Blocks ?? [])
			{
				var block = uiBlockService.GetUiBlockFromModel(uiBlockModel);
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
				background = imageService.GetImageFromModel(uiZoneModel.BackgroundTexture);

				if ((true == uiZoneModel.ResizeTexture) ||
					(background is CompositeImage))
					background.SetDrawDimensions(uiScreenZone.Area.ToSubArea);
			}

			Cursor hoverCursor = null;

			if ((false == string.IsNullOrEmpty(uiZoneModel.HoverCursorName)) &&
				(false == cursorService.Cursors.TryGetValue(uiZoneModel.HoverCursorName, out hoverCursor)))
			{
				// LOGGING
			}

			var scrollState = scrollStateService.GetScrollStateFromModel(uiZoneModel.ScrollStateModel);
			var cursorConfiguration = cursorInteractionService.GetCursorConfiguration(uiScreenZone.Area.ToSubArea, null);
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
