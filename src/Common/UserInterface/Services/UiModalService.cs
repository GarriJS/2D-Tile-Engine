using Common.Controls.CursorInteractions.Services.Contracts;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.Core.Constants;
using Common.DiskModels.UserInterface;
using Common.UserInterface.Constants;
using Common.UserInterface.Enums;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Models;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Represents a user interface modal service.
	/// </summary>
	/// <remarks>
	/// Initializes the user interface modal service.
	/// </remarks>
	/// <param name="imageService">The image service.</param>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="cursorInteractionService">The cursor interaction service.</param>
	/// <param name="scrollStateService">The scroll state service.</param>
	/// <param name="uiBlockService">The ui block service.</param>
	/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
	/// <param name="uiScreenService">The ui screen service.</param>
	/// <param name="graphicsDeviceService">The graphics device service.</param>
	/// <param name="positionService">The position service.</param>
	public class UiModalService(IImageService imageService, ICursorService cursorService, ICursorInteractionService cursorInteractionService, IScrollStateService scrollStateService, IUiBlockService uiBlockService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService, IUiScreenService uiScreenService, IGraphicsDeviceService graphicsDeviceService, IPositionService positionService) : IUiModalService
	{
		readonly private IImageService _imageService = imageService;
		readonly private ICursorService _cursorService = cursorService;
		readonly private ICursorInteractionService _cursorInteractionService = cursorInteractionService;
		readonly private IScrollStateService _scrollStateService = scrollStateService;
		readonly private IUiBlockService _uiBlockService = uiBlockService;
		readonly private IRuntimeOverlaidDrawService _runtimeOverlaidDrawService = runtimeOverlaidDrawService;
		readonly private IUiScreenService _uiScreenService = uiScreenService;
		readonly private IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;
		readonly private IPositionService _positionService = positionService;

		/// <summary>
		/// The active user interface modals.
		/// </summary>
		readonly private List<UiModal> _activeUiModals = [];

        /// <summary>
        /// Gets a value indicating whether there are active user interface modals.
        /// </summary>
        public bool HasActiveModals { get => this._activeUiModals.Count != 0; }

        /// <summary>
        /// Gets the active user interface modals.
        /// </summary>
        public List<UiModal> ActiveUiModals { get => this._activeUiModals; }

		/// <summary>
		/// Gets the active user interface modal from the model.
		/// </summary>
		/// <param name="uiModalModel">The user interface modal model.</param>
		/// <returns>The user interface modal.</returns>
		public UiModal GeActivetUiModalFromModel(UiModalModel uiModalModel) => this.GetUiModalFromModel(uiModalModel, true);

		/// <summary>
		/// Gets the user interface modal from the model.
		/// </summary>
		/// <param name="uiModalModel">The user interface modal model.</param>
		/// <param name="makeActive">A value indicating whether to make the modal active.</param>
		/// <returns>The user interface modal.</returns>
		public UiModal GetUiModalFromModel(UiModalModel uiModalModel, bool makeActive = true)
		{
			var area = this.GetModalArea(uiModalModel);
			var blocks = new List<UiBlock>();

			foreach (var uiBlockModel in uiModalModel.Blocks ?? [])
			{
				var block = this._uiBlockService.GetUiBlockFromModel(uiBlockModel, area.ToSubArea);
				blocks.Add(block);
			}

			//if (((uiModalModel.ScrollStateModel is null) ||
			//	 (true == uiModalModel.ScrollStateModel.DisableScrolling)) &&
			//	(contentHeight > area.Height))
			//{
			//	var exessHeight = contentHeight - area.Height;
			//	var scrollableBlocks = blocks.Where(e => false == e.ScrollState?.DisableScrolling)
			//								 .ToArray();
			//	var splitExessHeight = exessHeight / scrollableBlocks.Length;

			//	foreach (var scrollableBlock in scrollableBlocks)
			//		scrollableBlock.ScrollState.MaxVisibleHeight -= splitExessHeight;
			//}

			IAmAGraphic background = null;

			if (uiModalModel.BackgroundTexture is not null)
			{
				background = this._imageService.GetImageFromModel(uiModalModel.BackgroundTexture);

				if ((true == uiModalModel.ResizeTexture) ||
					(background is CompositeImage))
					background.SetDrawDimensions(area.ToSubArea);
			}

			Cursor hoverCursor = null;

			if ((false == string.IsNullOrEmpty(uiModalModel.HoverCursorName)) &&
				(false == this._cursorService.Cursors.TryGetValue(uiModalModel.HoverCursorName, out hoverCursor)))
			{
				// LOGGING
			}

			var scrollState = this._scrollStateService.GetScrollStateFromModel(uiModalModel.ScrollStateModel);
			var cursorConfiguration = this._cursorInteractionService.GetCursorConfiguration(area.ToSubArea, null);
			var result = new UiModal
			{
				ResetCalculateCachedOffsets = true,
				Name = uiModalModel.Name,
				ResizeTexture = uiModalModel.ResizeTexture,
				DrawLayer = RunTimeConstants.BaseUiDrawLayer,
				VerticalJustificationType = uiModalModel.VerticalJustificationType,
				HorizontalModalSizeType = uiModalModel.HorizontalModalSizeType,
				VerticalModalSizeType = uiModalModel.VerticalModalSizeType,
				Graphic = background,
				Area = area,
				ScrollState = scrollState,
				HoverCursor = hoverCursor,
				CursorConfiguration = cursorConfiguration
			};
			result.Blocks.AddRange(blocks);

			if (true == makeActive)
				this.AddActiveModal(result);

			return result;
		}

		/// <summary>
		/// Add the active modal.
		/// </summary>
		/// <param name="uiModal">The user interface modal.</param>
		/// <returns>A value indicating whether the user interface modal was not active.</returns>
		public bool AddActiveModal(UiModal uiModal)
		{
			if (true == this._activeUiModals.Contains(uiModal))
				return false;

            this._runtimeOverlaidDrawService.AddDrawable(uiModal);
			this._activeUiModals.Add(uiModal);

			return true;
		}

		/// <summary>
		/// Removes the active modal.
		/// </summary>
		/// <param name="uiModal">The user interface modal.</param>
		/// <returns>A value indicating whether the user interface modal was active.</returns>
		public bool RemoveActiveModal(UiModal uiModal)
		{ 
			if (false == this._activeUiModals.Contains(uiModal))
				return false;

            this._runtimeOverlaidDrawService.RemoveDrawable(uiModal);
			this._activeUiModals.Remove(uiModal);

			return true;
		}

		/// <summary>
		/// Gets the modal area.
		/// </summary>
		/// <param name="uiModalModel">The user interface modal model.</param>
		/// <returns>The modal area.</returns>
		private SimpleArea GetModalArea(UiModalModel uiModalModel)
		{
			if (true == uiModalModel.FixedSized.HasValue)
			{
				var fixedSize = uiModalModel.FixedSized.Value;

				if (0 > fixedSize.X)
					fixedSize.X = 0;

				if (0 > fixedSize.Y)
					fixedSize.Y = 0;

				var fixedPosition = this.GetModalPostion(uiModalModel, fixedSize.X, fixedSize.Y);
				var fixedResult = new SimpleArea
				{
					Width = fixedSize.X,
					Height = fixedSize.Y,
					Position = fixedPosition
				};

				return fixedResult;
			}

			if (this._uiScreenService?.ScreenZoneSize is null)
				return default;

			var uiElementHorizontalSize = uiModalModel.HorizontalModalSizeType switch
			{
				UiModalSizeType.ExtraSmall => this._uiScreenService.ScreenZoneSize.Width * ModalSizesScalars.ExtraSmall.X,
				UiModalSizeType.Small => this._uiScreenService.ScreenZoneSize.Width * ModalSizesScalars.Small.X,
				UiModalSizeType.Medium => this._uiScreenService.ScreenZoneSize.Width * ModalSizesScalars.Medium.X,
				UiModalSizeType.Large => this._uiScreenService.ScreenZoneSize.Width * ModalSizesScalars.Large.X,
				UiModalSizeType.ExtraLarge => this._uiScreenService.ScreenZoneSize.Width * ModalSizesScalars.ExtraLarge.X,
				UiModalSizeType.Fullscreen => this._graphicsDeviceService.GraphicsDevice.PresentationParameters.BackBufferWidth,
				_ => 0
			};
			var uiElementVerticalSize = uiModalModel.VerticalModalSizeType switch
			{
				UiModalSizeType.ExtraSmall => this._uiScreenService.ScreenZoneSize.Height * ModalSizesScalars.ExtraSmall.Y,
				UiModalSizeType.Small => this._uiScreenService.ScreenZoneSize.Height * ModalSizesScalars.Small.Y,
				UiModalSizeType.Medium => this._uiScreenService.ScreenZoneSize.Height * ModalSizesScalars.Medium.Y,
				UiModalSizeType.Large => this._uiScreenService.ScreenZoneSize.Height * ModalSizesScalars.Large.Y,
				UiModalSizeType.ExtraLarge => this._uiScreenService.ScreenZoneSize.Height * ModalSizesScalars.ExtraLarge.Y,
				UiModalSizeType.Fullscreen => this._graphicsDeviceService.GraphicsDevice.PresentationParameters.BackBufferHeight,
				_ => 0
			};
			var position = this.GetModalPostion(uiModalModel, uiElementHorizontalSize, uiElementVerticalSize);
			var result = new SimpleArea
			{
				Width = uiElementHorizontalSize,
				Height = uiElementVerticalSize,
				Position = position
			};

			return result;
		}

		/// <summary>
		/// Gets the modal position.
		/// </summary>
		/// <param name="uiModalModel">The user interface modal model.</param>
		/// <param name="width">The modal width.</param>
		/// <param name="height">The modal height.</param>
		/// <returns>The modal position.</returns>
		private Position GetModalPostion(UiModalModel uiModalModel, float width, float height)
		{
			var x = uiModalModel.HorizontalLocationType switch
			{
				UiModalHorizontalLocationType.Left => 0f,
				UiModalHorizontalLocationType.Center => (this._graphicsDeviceService.GraphicsDevice.PresentationParameters.BackBufferWidth - width) / 2,
				UiModalHorizontalLocationType.Right => this._graphicsDeviceService.GraphicsDevice.PresentationParameters.BackBufferWidth - width,
				_ => 0
			};
			var y = uiModalModel.VerticalLocationType switch
			{
				UiModalVerticalLocationType.Top => 0f,
				UiModalVerticalLocationType.Center => (this._graphicsDeviceService.GraphicsDevice.PresentationParameters.BackBufferHeight - height) / 2,
				UiModalVerticalLocationType.Bottom => this._graphicsDeviceService.GraphicsDevice.PresentationParameters.BackBufferHeight - height,
				_ => 0
			};
			var positionModel = new PositionModel
			{
				X = x,
				Y = y
			};
			var result = this._positionService.GetPositionFromModel(positionModel);

			return result;
		}
	}
}
