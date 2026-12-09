using Common.Controls.Contexts;
using Common.Controls.CursorInteractions.Models;
using Common.Controls.CursorInteractions.Models.Contracts;
using Common.Controls.CursorInteractions.Services.Contracts;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.DiskModels.UserInterface;
using Common.DiskModels.UserInterface.Contracts;
using Common.DiskModels.UserInterface.Elements;
using Common.UserInterface.Constants;
using Common.UserInterface.Enums;
using Common.UserInterface.Models;
using Common.UserInterface.Models.Contracts;
using Common.UserInterface.Models.Elements;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Models.SubAreas;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Represents a user interface element service.
	/// </summary>
	/// <remarks>
	/// Initializes the user interface element service.
	/// </remarks>
	/// <param name="gameServices">The game services.</param>
	/// <param name="functionService">The function service.</param>
	/// <param name="graphicService">The graphic service.</param>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="uiMarginService">The ui margin service.</param>
	/// <param name="graphicTextService">The graphic text service.</param>
	/// <param name="cursorInteractionService">The cursor interaction service.</param>
	/// <param name="animationService">The animation service.</param>
	/// <param name="uiScreenService">The ui screen service.</param>
	/// <param name="fontService">The font service.</param>
	/// <param name="controlService">The control service.</param>
	sealed public class UiElementService(GameServiceContainer gameServices, IFunctionService functionService, IGraphicService graphicService, ICursorService cursorService, IUiMarginService uiMarginService, IGraphicTextService graphicTextService, ICursorInteractionService cursorInteractionService, IAnimationService animationService, IUiScreenService uiScreenService, IFontService fontService, IControlService controlService) : IUiElementService
	{
		readonly private GameServiceContainer _gameServices = gameServices;
		readonly private IFunctionService _functionService = functionService;
		readonly private IGraphicService _graphicService = graphicService;
		readonly private ICursorService _cursorService = cursorService;
		readonly private IUiMarginService _uiMarginService = uiMarginService;
		readonly private IGraphicTextService _graphicTextService = graphicTextService;
		readonly private ICursorInteractionService _cursorInteractionService = cursorInteractionService;
		readonly private IAnimationService _animationService = animationService;
		readonly private IUiScreenService _uiScreenService = uiScreenService;
		readonly private IFontService _fontService = fontService;
		readonly private IControlService _controlService = controlService;

		/// <summary>
		/// Gets the user interface element.
		/// </summary>
		/// <param name="uiElementModel">The user interface element model.</param>
		/// <returns>The user interface element.</returns>
		public IAmAUiElement GetUiElement(IAmAUiElementModel uiElementModel)
		{
			var baseMembers = this.GetBaseElementMembers(uiElementModel);
			IAmAUiElement uiElement = uiElementModel switch
			{
				UiTextModel uiTextModel => this.GetUiText(uiTextModel, baseMembers),
				UiWritableTextModel uiWritableTextModel => this.GetUiWritableText(uiWritableTextModel, baseMembers),
				UiButtonModel uiButtonModel => this.GetUiButton(uiButtonModel, baseMembers),
				_ => null,
			};

			if (uiElement is null)
			{
				// LOGGING

				return null;
			}

			if (uiElement is ICanBeClicked clickableElement)
				uiElement.BaseCursorConfiguration.AddPressSubscription(this.CheckForUiElementClick);

			if (true == this._functionService.TryGetFunction<Action<CursorInteraction>>(uiElementModel.HoverEventName, out var hoverAction))
				uiElement.BaseCursorConfiguration.AddHoverSubscription(hoverAction);

			if (true == this._functionService.TryGetFunction<Action<CursorInteraction>>(uiElementModel.PressEventName, out var pressAction))
				uiElement.BaseCursorConfiguration.AddPressSubscription(pressAction);

			return uiElement;
		}

		/// <summary>
		/// Gets the base user interface element members.
		/// </summary>
		/// <param name="uiElementModel">The user interface element model.</param>
		/// <returns>A dictionary binding the member name to the member.</returns>
		private Dictionary<string, object> GetBaseElementMembers(IAmAUiElementModel uiElementModel)
		{
			if (uiElementModel is null)
				return null;

			var result = new Dictionary<string, object>();
			var area = this.GetElementArea(uiElementModel);
			result["area"] = area;
			var margin = this._uiMarginService.GetUiMarginFromModel(uiElementModel.Margin);
			result["margin"] = margin;

			if (uiElementModel.Graphic is not null)
			{
				var graphic = this._graphicService.GetGraphicFromModel(uiElementModel.Graphic);

				if ((true == uiElementModel.ResizeTexture) ||
					(graphic is CompositeImage compositeImage))
				{
					var dimensions = new SubArea
					{
						Width = area.Width,
						Height = area.Height
					};
					graphic.SetDrawDimensions(dimensions);
				}

				result["graphic"] = graphic;
			}

			if ((false == string.IsNullOrEmpty(uiElementModel.HoverCursorName)) &&
				(true == this._cursorService.Cursors.TryGetValue(uiElementModel.HoverCursorName, out var hoverCursor)))
				result["hoverCursor"] = hoverCursor;

			return result;
		}

		/// <summary>
		/// Gets the user interface text.
		/// </summary>
		/// <param name="uiTextModel">The user interface text model.</param>
		/// <param name="baseElements">The base elements.</param>
		/// <returns>The user interface text.</returns>
		private UiText GetUiText(UiTextModel uiTextModel, Dictionary<string, object> baseElements)
		{
			var area = baseElements.GetValueOrDefault("area") as SubArea;
			var cursorConfiguration = this._cursorInteractionService.GetCursorConfiguration(area, null);
			var simpleText = this._graphicTextService.GetSimpleTextFromModel(uiTextModel.Text);
			var uiText = new UiText
			{
				Name = uiTextModel.Name,
				HorizontalSizeType = uiTextModel.HorizontalSizeType,
				VerticalSizeType = uiTextModel.VerticalSizeType,
				SubArea = area,
				Margin = baseElements.GetValueOrDefault("margin") as UiMargin? ?? default,
				Graphic = baseElements.GetValueOrDefault("graphic") as IAmAGraphic,
				HoverCursor = baseElements.GetValueOrDefault("hoverCursor") as Cursor,
				CursorConfiguration = cursorConfiguration,
				SimpleText = simpleText
			};

			return uiText;
		}

		/// <summary>
		/// Gets the user interface writable text.
		/// </summary>
		/// <param name="uiWritableTextModel">The user interface writable text model.</param>
		/// <param name="baseElements">The base elements.</param>
		/// <returns>The user interface writable text.</returns>
		private UiWritableText GetUiWritableText(UiWritableTextModel uiWritableTextModel, Dictionary<string, object> baseElements)
		{
			var area = baseElements.GetValueOrDefault("area") as SubArea;
			var clickableArea = new SubArea
			{
				Width = area.Width * uiWritableTextModel.ClickableAreaScaler.X,
				Height = area.Height * uiWritableTextModel.ClickableAreaScaler.Y
			};
			var clickableOffset = new Vector2
			{
				X = (area.Width - clickableArea.Width) / 2,
				Y = (area.Height - clickableArea.Height) / 2
			};
			var cursorConfiguration = this._cursorInteractionService.GetCursorConfiguration(area, clickableArea, clickOffset: clickableOffset);
			var writableText = this._graphicTextService.GetWritableTextFromModel(uiWritableTextModel.Text, (int)area.Width);
			var graphic = baseElements.GetValueOrDefault("graphic") as IAmAGraphic;
			var activeGraphic = this._graphicService.GetGraphicFromModel(uiWritableTextModel.ActiveGraphic);
			activeGraphic.SetDrawDimensions(graphic.Dimensions);
			var uiWritableText = new UiWritableText
			{
				Name = uiWritableTextModel.Name,
				HorizontalSizeType = uiWritableTextModel.HorizontalSizeType,
				VerticalSizeType = uiWritableTextModel.VerticalSizeType,
				HorizontalTextJustificationType = uiWritableTextModel.HorizontalTextJustificationType,
				SubArea = area,
				Margin = baseElements.GetValueOrDefault("margin") as UiMargin? ?? default,
				Graphic = graphic,
				HoverCursor = baseElements.GetValueOrDefault("hoverCursor") as Cursor,
				CursorConfiguration = cursorConfiguration,
				ClickableAreaScaler = uiWritableTextModel.ClickableAreaScaler,
				WritableText = writableText,
				ActiveGraphic = activeGraphic
			};
			uiWritableText.BaseCursorConfiguration?.AddClickSubscription(this.TriggerUiWriting);

			return uiWritableText;
		}

		/// <summary>
		/// Gets the user interface uiWritableText.
		/// </summary>
		/// <param name="uiButtonModel">The user interface uiWritableText model.</param>
		/// <param name="baseElements">The base elements.</param>
		/// <returns>The user interface uiWritableText.</returns>
		private UiButton GetUiButton(UiButtonModel uiButtonModel, Dictionary<string, object> baseElements)
		{
			var area = baseElements.GetValueOrDefault("area") as SubArea;
			var simpleText = this._graphicTextService.GetSimpleTextFromModel(uiButtonModel.Text);
			var clickableArea = new SubArea
			{
				Width = area.Width * uiButtonModel.ClickableAreaScaler.X,
				Height = area.Height * uiButtonModel.ClickableAreaScaler.Y
			};
			var clickableOffset = new Vector2
			{
				X = (area.Width - clickableArea.Width) / 2,
				Y = (area.Height - clickableArea.Height) / 2
			};
			var cursorConfiguration = this._cursorInteractionService.GetCursorConfiguration(area, clickableArea, clickOffset: clickableOffset);
			TriggeredAnimation clickAnimation = null;

			if (uiButtonModel.ClickableAreaAnimation is not null)
			{
				var animation = this._animationService.GetFixedAnimationFromModel(uiButtonModel.ClickableAreaAnimation, (int)clickableArea.Width, (int)clickableArea.Height);

				if (animation is TriggeredAnimation triggeredAnimation)
					clickAnimation = triggeredAnimation;
			}

			var uiButton = new UiButton
			{
				Name = uiButtonModel.Name,
				HorizontalSizeType = uiButtonModel.HorizontalSizeType,
				VerticalSizeType = uiButtonModel.VerticalSizeType,
				SubArea = area,
				Margin = baseElements.GetValueOrDefault("margin") as UiMargin? ?? default,
				Graphic = baseElements.GetValueOrDefault("graphic") as IAmAGraphic,
				HoverCursor = baseElements.GetValueOrDefault("hoverCursor") as Cursor,
				CursorConfiguration = cursorConfiguration,
				ClickableAreaScaler = uiButtonModel.ClickableAreaScaler,
				SimpleText = simpleText,
				ClickAnimation = clickAnimation
			};
			uiButton.BaseCursorConfiguration?.AddClickSubscription(this.TriggerUiButtonClickAnimation);

			if (true == this._functionService.TryGetFunction<Action<CursorInteraction>>(uiButtonModel.ClickEventName, out var clickAction))
				uiButton.BaseCursorConfiguration?.AddClickSubscription(clickAction);

			return uiButton;
		}

		/// <summary>
		/// Updates the element height.
		/// </summary>
		/// <param name="element">The element.</param>
		/// <param name="width">The width.</param>
		public void UpdateElementWidth(IAmAUiElement element, float width)
		{
			element.SubArea.Width = width;
			element.Graphic.SetDrawDimensions(element.SubArea);

			if (element is ICanBeClicked clickable)
			{
				clickable.BaseCursorConfiguration.SubArea = new SubArea
				{
					Width = clickable.SubArea.Width * clickable.ClickableAreaScaler.X,
					Height = clickable.SubArea.Height * clickable.ClickableAreaScaler.Y
				};
				clickable.BaseCursorConfiguration.ClickOffset = new Vector2
				{
					X = (clickable.SubArea.Width - clickable.BaseCursorConfiguration.ClickArea.Width) / 2,
					Y = (clickable.SubArea.Height - clickable.BaseCursorConfiguration.ClickArea.Height) / 2
				};
			}

			if (element is UiWritableText writableText)
			{ 
				writableText.ActiveGraphic.SetDrawDimensions(element.SubArea);
			}

			//TODO updates press and hover areas?

			if (element is not IHaveAClickAnimation hasAClickAnimation)
			{
				return;
			}

			if (hasAClickAnimation.ClickAnimation?.Frames is null)
				return;

			foreach (var frame in hasAClickAnimation.ClickAnimation.Frames)
			{
				var subArea = new SubArea
				{
					Width = element.BaseCursorConfiguration.SubArea.Width,
					Height = frame.Dimensions.Height
				};

				frame.SetDrawDimensions(subArea);
			}
		}

		/// <summary>
		/// Updates the element height.
		/// </summary>
		/// <param name="element">The element.</param>
		/// <param name="height">The height.</param>
		public void UpdateElementHeight(IAmAUiElement element, float height)
		{
			element.SubArea.Height = height;
			element.Graphic.SetDrawDimensions(element.SubArea);

			if (element is ICanBeClicked clickable)
			{
				clickable.BaseCursorConfiguration.SubArea = new SubArea
				{
					Width = clickable.SubArea.Width * clickable.ClickableAreaScaler.X,
					Height = clickable.SubArea.Height * clickable.ClickableAreaScaler.Y
				};
				clickable.BaseCursorConfiguration.ClickOffset = new Vector2
				{
					X = (clickable.SubArea.Width - clickable.BaseCursorConfiguration.ClickArea.Width) / 2,
					Y = (clickable.SubArea.Height - clickable.BaseCursorConfiguration.ClickArea.Height) / 2
				};
			}

			if (element is UiWritableText writableText)
			{
				writableText.ActiveGraphic.SetDrawDimensions(element.SubArea);
			}

			//TODO updates press and hover areas?

			if (element is not IHaveAClickAnimation hasAClickAnimation)
			{
				return;
			}

			if (hasAClickAnimation.ClickAnimation?.Frames is null)
				return;

			foreach (var frame in hasAClickAnimation.ClickAnimation.Frames)
			{
				var subArea = new SubArea
				{
					Width = frame.Dimensions.Width,
					Height = element.BaseCursorConfiguration.SubArea.Height
				};

				frame.SetDrawDimensions(subArea);
			}
		}

		/// <summary>
		/// Gets the element area.
		/// </summary>
		/// <param name="elementModel">The user interface element model.</param>
		/// <returns>The element area.</returns>
		private SubArea GetElementArea(IAmAUiElementModel elementModel)
		{
			if (true == elementModel.FixedSized.HasValue)
			{
				var fixedSize = elementModel.FixedSized.Value;

				if (0 > fixedSize.X)
					fixedSize.X = 0;

				if (0 > fixedSize.Y)
					fixedSize.Y = 0;

				var fixedResult = new SubArea
				{
					Width = fixedSize.X,
					Height = fixedSize.Y,
				};

				return fixedResult;
			}

			if (this._uiScreenService?.ScreenZoneSize is null)
				return default;

			SubArea elementFitDimensions = null;

			if ((UiElementSizeType.FitContent == elementModel.HorizontalSizeType) ||
				(UiElementSizeType.FitContent == elementModel.VerticalSizeType))
				elementFitDimensions = this.GetElementFitDimensions(elementModel);

			var uiElementHorizontalSize = elementModel.HorizontalSizeType switch
			{
				UiElementSizeType.ExtraSmall => this._uiScreenService.ScreenZoneSize.Width * ElementSizesScalars.ExtraSmall.X,
				UiElementSizeType.Small => this._uiScreenService.ScreenZoneSize.Width * ElementSizesScalars.Small.X,
				UiElementSizeType.Medium => this._uiScreenService.ScreenZoneSize.Width * ElementSizesScalars.Medium.X,
				UiElementSizeType.Large => this._uiScreenService.ScreenZoneSize.Width * ElementSizesScalars.Large.X,
				UiElementSizeType.ExtraLarge => this._uiScreenService.ScreenZoneSize.Width * ElementSizesScalars.ExtraLarge.X,
				UiElementSizeType.FitContent => elementFitDimensions.Width,
				_ => 0
			};
			var uiElementVerticalSize = elementModel.VerticalSizeType switch
			{
				UiElementSizeType.ExtraSmall => this._uiScreenService.ScreenZoneSize.Height * ElementSizesScalars.ExtraSmall.Y,
				UiElementSizeType.Small => this._uiScreenService.ScreenZoneSize.Height * ElementSizesScalars.Small.Y,
				UiElementSizeType.Medium => this._uiScreenService.ScreenZoneSize.Height * ElementSizesScalars.Medium.Y,
				UiElementSizeType.Large => this._uiScreenService.ScreenZoneSize.Height * ElementSizesScalars.Large.Y,
				UiElementSizeType.ExtraLarge => this._uiScreenService.ScreenZoneSize.Height * ElementSizesScalars.ExtraLarge.Y,
				UiElementSizeType.FitContent => elementFitDimensions.Height,
				_ => 0
			};
			var result = new SubArea
			{
				Width = uiElementHorizontalSize,
				Height = uiElementVerticalSize
			};

			return result;
		}

		/// <summary>
		/// Gets the element fit dimensions.
		/// </summary>
		/// <param name="elementModel">The element model.</param>
		/// <returns>The element fit dimensions.</returns>
		private SubArea GetElementFitDimensions(IAmAUiElementModel elementModel)
		{
            var width = 0;
			var height = 0;
			var result = new SubArea
			{
				Width = -1,
				Height = -1
			};

			if (elementModel.Graphic is not null)
				result = elementModel.Graphic.GetDimensions();

			switch (elementModel)
			{
				case UiTextModel uiTextModel:

					if (uiTextModel.Text is null)
						break;

					if (false == string.IsNullOrEmpty(uiTextModel.Text.FontName))
					{
						var font = this._fontService.GetSpriteFont(uiTextModel.Text.FontName);
                        var textDimensions = this._graphicTextService.MeasureTextLines(font, [.. uiTextModel.Text.TextLines.Select(e => e.Text)]);

                        if (textDimensions.Y <= 0)
                            textDimensions.Y = font.LineSpacing;

                        if (textDimensions.X <= 0)
                            textDimensions.X = font.MeasureString("W").X * (uiTextModel.Text.MaxLineCharacterCount ?? 1);

                        result.Width = (int)Math.Max(
							textDimensions.X,
							width);
						result.Height = (int)Math.Max(
							textDimensions.Y,
							height);
					}

					if (uiTextModel.Text is SimpleTextWithMarginModel simpleTextWithMarginModel)
					{
						result.Width += (simpleTextWithMarginModel.Margin?.LeftMargin ?? 0)
										+ (simpleTextWithMarginModel.Margin?.RightMargin ?? 0);
						result.Height += (simpleTextWithMarginModel.Margin?.TopMargin ?? 0)
										 + (simpleTextWithMarginModel.Margin?.BottomMargin ?? 0);
					}

					break;

				case UiWritableTextModel uiWritableTextModel:

					if (uiWritableTextModel.Text is null)
						break;

					if (false == string.IsNullOrEmpty(uiWritableTextModel.Text.FontName))
					{
						var font = this._fontService.GetSpriteFont(uiWritableTextModel.Text.FontName);
                        var textDimensions = this._graphicTextService.MeasureTextLines(font, [.. uiWritableTextModel.Text.TextLines.Select(e => e.Text)]);

                        if (textDimensions.Y <= 0)
                            textDimensions.Y = font.LineSpacing;

                        if (textDimensions.X <= 0)
                            textDimensions.X = font.MeasureString("W").X * (uiWritableTextModel.Text.MaxLineCharacterCount ?? 1);

                        result.Width = (int)Math.Max(
							textDimensions.X,
							width);
						result.Height = (int)Math.Max(
							textDimensions.Y,
							height);
                    }

					break;

				case UiButtonModel uiButtonModel:

					if (uiButtonModel.ClickableAreaAnimation is null)
						break;

					var restingFrame = uiButtonModel.ClickableAreaAnimation?.Frames[uiButtonModel.ClickableAreaAnimation.RestingFrameIndex];

					if (restingFrame is not null)
						result = restingFrame.GetDimensions();

					break;
			}

			return result;
		}

		/// <summary>
		/// Checks the user interface element for a click.
		/// </summary>
		/// <param name="cursorInteraction">The cursor interaction.</param>
		private void CheckForUiElementClick(CursorInteraction cursorInteraction)
		{
			var clickableLocation = new Vector2
			{
				X = cursorInteraction.SubjectLocation.X + cursorInteraction.Subject.BaseCursorConfiguration.ClickOffset.X + ((cursorInteraction.Subject.SubArea.Width - cursorInteraction.Subject.BaseCursorConfiguration.ClickArea.Width) / 2),
				Y = cursorInteraction.SubjectLocation.Y + cursorInteraction.Subject.BaseCursorConfiguration.ClickOffset.Y + ((cursorInteraction.Subject.SubArea.Height - cursorInteraction.Subject.BaseCursorConfiguration.ClickArea.Height) / 2)
			};

			switch (cursorInteraction.Subject)
			{
				case UiWritableText writableText:

					if ((clickableLocation.X <= cursorInteraction.CursorLocation.X) &&
						(clickableLocation.X + writableText.BaseCursorConfiguration.ClickArea.Width >= cursorInteraction.CursorLocation.X) &&
						(clickableLocation.Y <= cursorInteraction.CursorLocation.Y) &&
						(clickableLocation.Y + writableText.BaseCursorConfiguration.ClickArea.Height >= cursorInteraction.CursorLocation.Y))
						writableText.RaiseClickEvent(cursorInteraction);

					break;

				case UiButton button:

					if ((clickableLocation.X <= cursorInteraction.CursorLocation.X) &&
						(clickableLocation.X + button.BaseCursorConfiguration.ClickArea.Width >= cursorInteraction.CursorLocation.X) &&
						(clickableLocation.Y <= cursorInteraction.CursorLocation.Y) &&
						(clickableLocation.Y + button.BaseCursorConfiguration.ClickArea.Height >= cursorInteraction.CursorLocation.Y))
						button.RaiseClickEvent(cursorInteraction);

					break;
			}
		}

		/// <summary>
		/// Triggers the user interface elements click animation.
		/// </summary>
		/// <param name="cursorInteraction">The cursor interaction.</param>
		private void TriggerUiButtonClickAnimation(CursorInteraction cursorInteraction)
		{
			if (cursorInteraction.Subject is UiButton button)
				button.ClickAnimation?.TriggerAnimation(allowReset: true);
		}

		/// <summary>
		/// Triggers the user interface writing.
		/// </summary>
		/// <param name="cursorInteraction">The cursor interaction.</param>
		private void TriggerUiWriting(CursorInteraction cursorInteraction)
		{
			if (cursorInteraction.Subject is not UiWritableText writableText)
				return;

			var uiWritableTextControlContext = new UiWritableTextControlContext(this._gameServices);
			uiWritableTextControlContext.SetWritableText(writableText);
			this._controlService.SetControlContext(uiWritableTextControlContext);
			writableText.Active = true;
		}
	}
}
