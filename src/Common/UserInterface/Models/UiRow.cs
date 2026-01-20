using Common.Controls.CursorInteraction.Models;
using Common.Controls.CursorInteraction.Models.Abstract;
using Common.Controls.CursorInteraction.Models.Contracts;
using Common.Controls.Cursors.Models;
using Common.UserInterface.Enums;
using Common.UserInterface.Models.Contracts;
using Common.UserInterface.Models.LayoutInfo;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models;
using Engine.Physics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// Represents a user interface row.
	/// </summary>
	public class UiRow : IAmAUiZoneChild, IHaveASubArea, IHaveAHoverCursor, ICanBeHovered<UiRow>, IDisposable
	{
		/// <summary>
		/// Gets or sets the cached offset.
		/// </summary>
		public Vector2? CachedOffset { get; set; }

		/// <summary>
		/// Gets or sets the user interface row name.
		/// </summary>
		public string UiRowName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the user interface row should flex.
		/// </summary>
		public bool Flex { get; set; }

		/// <summary>
		/// Gets the total width.
		/// </summary>
		public float TotalWidth { get => this.Margin.LeftMargin + this.InsideWidth + this.Margin.RightMargin; }

		/// <summary>
		/// Gets the total height.
		/// </summary>
		public float TotalHeight { get => this.Margin.TopMargin + this.InsideHeight + this.Margin.BottomMargin; }

		/// <summary>
		/// Get the inside width.
		/// </summary>
		public float InsideWidth { get => this.Area.Width; }

		/// <summary>
		/// Gets the inside height.
		/// </summary>
		public float InsideHeight { get => this.Area.Height; }

		/// <summary>
		/// Gets or sets the user interface margin
		/// </summary>
		public UiMargin Margin { get; set; }

		/// <summary>
		/// Gets or sets the user interface horizontal justification type. 
		/// </summary>
		public UiHorizontalJustificationType HorizontalJustificationType { get; set; }

		/// <summary>
		/// Gets or sets the user interface vertical justification type.
		/// </summary>
		public UiVerticalJustificationType VerticalJustificationType { get; set; }

		/// <summary>
		/// Gets or sets the area.
		/// </summary>
		public SubArea Area { get; set; }

		/// <summary>
		/// Gets the graphic.
		/// </summary>
		public IAmAGraphic Graphic { get; set; }

		/// <summary>
		/// Gets or sets the hover cursor.
		/// </summary>
		public Cursor HoverCursor { get; set; }

		/// <summary>
		/// Gets the base hover configuration.
		/// </summary>
		public BaseCursorConfiguration BaseCursorConfiguration { get => this.CursorConfiguration; }

		/// <summary>
		/// Gets or sets the hover configuration.
		/// </summary>
		public CursorConfiguration<UiRow> CursorConfiguration { get; set; }

		/// <summary>
		/// Gets or sets the elements.
		/// </summary>
		public List<IAmAUiElement> Elements { get; set; }

		/// <summary>
		/// Raises the hover event.
		/// </summary>
		/// <param name="cursorInteraction">The cursor interaction.</param>
		public void RaiseHoverEvent(CursorInteraction<UiRow> cursorInteraction)
		{
			this.CursorConfiguration?.RaiseHoverEvent(cursorInteraction);
		}

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="gameServices">The game services.</param>
		/// <param name="position">The position.</param>
		/// <param name="offset">The offset.</param>
		public void Draw(GameTime gameTime, GameServiceContainer gameServices, Position position, Vector2 offset = default)
		{
			var graphicOffset = offset + (this.CachedOffset ?? default);
			this.Graphic?.Draw(gameTime, gameServices, position, graphicOffset);

			foreach (var element in this.Elements ?? [])
			{
				element.Draw(gameTime, gameServices, position, graphicOffset + (element.CachedElementOffset ?? default));
			}
		}

		/// <summary>
		/// Updates the offsets.
		/// </summary>
		public void UpdateOffsets()
		{
			foreach (var layout in this.EnumerateLayout() ?? [])
			{
				layout.Element.CachedElementOffset = layout.Offset;
			}
		}

		/// <summary>
		/// Enumerates the layout.
		/// </summary>
		/// <returns>The enumerated layout.</returns>
		public IEnumerable<ElementLayoutInfo> EnumerateLayout()
		{
			var contentWidth = this.Elements.Sum(e => e.TotalWidth);
			var horizontalOffset = this.HorizontalJustificationType switch
			{
				UiHorizontalJustificationType.Center => (this.TotalWidth - contentWidth) / 2,
				UiHorizontalJustificationType.Right => this.TotalWidth - contentWidth,
				_ => 0
			};

			if (horizontalOffset < 0)
				horizontalOffset = 0;

			foreach (var element in this.Elements ?? [])
			{
				var elementLeft = horizontalOffset + element.Margin.LeftMargin;
				var elementRight = elementLeft + element.InsideWidth;

				var verticalOffset = this.VerticalJustificationType switch
				{
					UiVerticalJustificationType.Center => (element.TotalHeight - this.InsideHeight) / 2,
					UiVerticalJustificationType.Bottom => element.TotalHeight - this.InsideHeight,
					_ => 0
				};

				if (verticalOffset < 0)
					verticalOffset = 0;

				var elementTop = verticalOffset + element.Margin.TopMargin;
				var elementBottom = elementTop + element.InsideHeight;
				var result = new ElementLayoutInfo
				{
					Element = element,
					Offset = new Vector2
					{
						X = elementLeft,
						Y = elementTop
					}
				};

				yield return result;

				horizontalOffset += element.TotalWidth;
			}
		}

		/// <summary>
		/// Disposes of the user interface row.
		/// </summary>
		public void Dispose()
		{
			foreach (var subElement in this.Elements ?? Enumerable.Empty<IAmAUiElement>())
			{
				subElement?.Dispose();
			}
		}
	}
}
