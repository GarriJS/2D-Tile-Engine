using Common.Controls.CursorInteractions.Models;
using Common.Controls.CursorInteractions.Models.Abstract;
using Common.Controls.Cursors.Models;
using Common.UserInterface.Enums;
using Common.UserInterface.Models.Contracts;
using Common.UserInterface.Services;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Common.UserInterface.Models.Elements.Abstract
{
	/// <summary>
	/// Represents a user interface element base class.
	/// </summary>
	abstract public class UiElementBase : IAmAUiElement
	{
		/// <summary>
		/// Gets or sets the cached offset.
		/// </summary>
		public Vector2? CachedOffset { get; set; }

		/// <summary>
		/// Gets or sets the user interface element name.
		/// </summary>
		required public string Name { get; set; }

        /// <summary>
        /// Gets a value indicating whether the user interface element has a flexible width.
        /// </summary>
        public bool IsFlexWidth { get => true == UiGroupService._dynamicSizedTypes.Contains(this.HorizontalSizeType); }

        /// <summary>
        /// Gets a value indicating whether the user interface element has a flexible height.
        /// </summary>
        public bool IsFlexHeight { get => true == UiGroupService._dynamicSizedTypes.Contains(this.VerticalSizeType); }

        /// <summary>
        /// Gets the total width.
        /// </summary>
        public float TotalWidth { get => this.Margin.LeftMargin + this.InsideWidth + this.Margin.RightMargin; }

		/// <summary>
		/// Gets the total height.
		/// </summary>
		public float TotalHeight { get => this.Margin.TopMargin + this.InsideHeight + this.Margin.BottomMargin; }

		/// <summary>
		/// Gets the inside width.
		/// </summary>
		public float InsideWidth { get => this.SubArea.Width; }

		/// <summary>
		/// Gets the inside height.
		/// </summary>
		public float InsideHeight { get => this.SubArea.Height; }

		/// <summary>
		/// Gets or sets the horizontal user interface size type.
		/// </summary>
		public UiElementSizeType HorizontalSizeType { get; set; }

		/// <summary>
		/// Gets or sets the vertical user interface size type.
		/// </summary>
		public UiElementSizeType VerticalSizeType { get; set; }

		/// <summary>
		/// Gets or sets the area.
		/// </summary>
		required public SubArea SubArea { get; set; }

		/// <summary>
		/// Gets or sets the user interface margin.
		/// </summary>
		required public UiMargin Margin { get; set; }

		/// <summary>
		/// Gets the SimpleText.
		/// </summary>
		required public IAmAGraphic Graphic { get; set; }

		/// <summary>
		/// Gets or sets the hover cursor.
		/// </summary>
		required public Cursor HoverCursor { get; set; }

		/// <summary>
		/// Gets the base cursor configuration.
		/// </summary>
		public BaseCursorConfiguration BaseCursorConfiguration { get => this.CursorConfiguration; }

		/// <summary>
		/// Gets or sets the cursor configuration
		/// </summary>
		required public CursorConfiguration CursorConfiguration { protected get; init; }

		/// <summary>
		/// Raises the hover event.
		/// </summary>
		/// <param name="cursorInteraction">The cursor interaction.</param>
		public void RaiseHoverEvent(CursorInteraction cursorInteraction)
		{
			this.CursorConfiguration?.RaiseHoverEvent(cursorInteraction);
		}

		/// <summary>
		/// Raises the press event.
		/// </summary>
		/// <param name="cursorInteraction">The cursor interaction.</param>
		public void RaisePressEvent(CursorInteraction cursorInteraction)
		{
			this.CursorConfiguration?.RaisePressEvent(cursorInteraction);
		}

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		abstract public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default);

		/// <summary>
		/// Draws the debug drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		virtual public void DrawDebug(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var graphicOffset = offset + (this.CachedOffset ?? default);
			this.SubArea.Draw(gameTime, drawContext, coordinates, color, graphicOffset);
		}

		/// <summary>
		/// Disposes of the user interface button.
		/// </summary>
		abstract public void Dispose();
	}
}
