using Common.Controls.CursorInteractions.Models;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.DiskModels.UserInterface;
using Common.UserInterface.Models;
using Common.UserInterface.Models.Contracts;
using Common.UserInterface.Services.Contracts;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Common.UserInterface.Services
{
    /// <summary>
    /// Represents a user interface row service.
    /// </summary>
    /// <remarks>
    /// Initializes the user interface row service.
    /// </remarks>
    /// <param name="uiElementService">The ui element service.</param>
    /// <param name="imageService">The image service.</param>
    /// <param name="cursorService">The cursor service.</param>
    /// <param name="uiMarginService">The ui margin service.</param>
    /// <param name="uiScreenService">The ui screen service.</param>
    sealed public class UiRowService(IUiElementService uiElementService, IImageService imageService, ICursorService cursorService, IUiMarginService uiMarginService, IUiScreenService uiScreenService) : IUiRowService
    {
		readonly private IUiElementService _uiElementService = uiElementService;
		readonly private IImageService _imageService = imageService;
		readonly private ICursorService _cursorService = cursorService;
		readonly private IUiMarginService _uiMarginService = uiMarginService;
		readonly private IUiScreenService _uiScreenService = uiScreenService;

        /// <summary>
        /// Gets the user interface row.
        /// </summary>
        /// <param name="uiRowModel">The user interface block row.</param>
        /// <returns>The user interface row.</returns>
        public UiRow GetUiRowFromModel(UiRowModel uiRowModel)
        {
            var subElements = new List<IAmAUiElement>();

            foreach (var subElementModel in uiRowModel.Elements ?? [])
            {
                var subElement = this._uiElementService.GetUiElement(subElementModel);
                subElements.Add(subElement);
            }

            var margin = this._uiMarginService.GetUiMarginFromModel(uiRowModel.Margin);
            IAmAGraphic background = null;

            if (uiRowModel.BackgroundTexture is not null)
                background = this._imageService.GetImageFromModel(uiRowModel.BackgroundTexture);

            Cursor hoverCursor = null;

            if ((false == string.IsNullOrEmpty(uiRowModel.HoverCursorName)) &&
                (false == this._cursorService.Cursors.TryGetValue(uiRowModel.HoverCursorName, out hoverCursor)))
            {
                // LOGGING
            }

            var result = new UiRow
            {
                UiElementService = this._uiElementService,
                UiScreenService = this._uiScreenService,
                Name = uiRowModel.Name,
                ResizeTexture = uiRowModel.ResizeTexture,
                ExtendBackgroundToMargin = uiRowModel.ExtendBackgroundToMargin,
                Margin = margin,
                HorizontalJustificationType = uiRowModel.HorizontalJustificationType,
                VerticalJustificationType = uiRowModel.VerticalJustificationType,
                Graphic = background,
                HoverCursor = hoverCursor
            };
            result._elements.AddRange(subElements);

            return result;
        }

        /// <summary>
        /// Splits the row to accommodate the max width.
        /// </summary>
        /// <param name="uiRow">The user interface row.</param>
        /// <param name="maxWidth">The max width.</param>
        /// <param name="targetWidth">The target width.</param>
        /// <returns>The split rows.</returns>
        public UiRow[] SplitRow(UiRow uiRow, float maxWidth, float? targetWidth = null)
        {
            if (false == targetWidth.HasValue)
                targetWidth = maxWidth;

            if (uiRow.TotalWidth <= targetWidth)
                return [uiRow];

            var rows = new List<UiRow>();
            var elementList = new List<IAmAUiElement>();

            foreach (var element in uiRow._elements)
            {
                var listWidth = elementList.Sum(e => e.TotalWidth) + uiRow.Margin.LeftMargin + uiRow.Margin.RightMargin;

                if (listWidth + element.TotalWidth > targetWidth)
                { 
                    var newRow = new UiRow
                    {
                        UiElementService = this._uiElementService,
                        UiScreenService = this._uiScreenService,
                        Name = $"{uiRow.Name}_{rows.Count + 1}",
                        ResizeTexture = uiRow.ResizeTexture,
                        ExtendBackgroundToMargin = uiRow.ExtendBackgroundToMargin,
                        Margin = uiRow.Margin.Copy(),
                        HorizontalJustificationType = uiRow.HorizontalJustificationType,
                        VerticalJustificationType = uiRow.VerticalJustificationType,
                        Graphic = uiRow.Graphic, //copy
                        HoverCursor = uiRow.HoverCursor,
                        CursorConfiguration = uiRow.BaseCursorConfiguration as CursorConfiguration //copy
                    };
                    newRow._elements.AddRange(elementList);
                    rows.Add(newRow);
                    elementList.Clear();
                }

                elementList.Add(element);
            }

            if (0 != elementList.Count)
            {
                var lastRow = new UiRow
                {
                    UiElementService = this._uiElementService,
                    UiScreenService = this._uiScreenService,
                    Name = $"{uiRow.Name}_{rows.Count + 1}",
                    ResizeTexture = uiRow.ResizeTexture,
                    ExtendBackgroundToMargin = uiRow.ExtendBackgroundToMargin,
                    Margin = uiRow.Margin.Copy(),
                    HorizontalJustificationType = uiRow.HorizontalJustificationType,
                    VerticalJustificationType = uiRow.VerticalJustificationType,
                    Graphic = uiRow.Graphic, //copy?
                    HoverCursor = uiRow.HoverCursor,
                    CursorConfiguration = uiRow.BaseCursorConfiguration as CursorConfiguration //copy
                };
                lastRow._elements.AddRange(elementList);
                rows.Add(lastRow);
            }

            var result = rows.ToArray();

            return result;
        }
    }
}
