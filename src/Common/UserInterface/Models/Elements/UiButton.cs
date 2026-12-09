using Common.Controls.CursorInteractions.Models;
using Common.Controls.CursorInteractions.Models.Contracts;
using Common.UserInterface.Models.Contracts;
using Common.UserInterface.Models.Elements.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Common.UserInterface.Models.Elements
{
	/// <summary>
	/// Represents a user interface button.
	/// </summary>
	sealed public class UiButton : UiElementBase, IHaveGraphicText, ICanBeClicked, IHaveAClickAnimation
	{
		/// <summary>
		/// Gets or sets the pressed text offset. 
		/// </summary>
		public Vector2 PressedTextOffset { get; set; } = new Vector2(0, 5); 

		/// <summary>
		/// Gets or sets the clickable area scaler.
		/// </summary>
		required public Vector2 ClickableAreaScaler { get; set; }

		/// <summary>
		/// Gets or sets the graphic text.
		/// </summary>
		public IAmGraphicText GraphicText { get => this.SimpleText; }

		/// <summary>
		/// Gets or sets the simple text.
		/// </summary>
		required public SimpleText SimpleText { get; set; }

		/// <summary>
		/// Gets or sets the clickable animation.
		/// </summary>
		required public TriggeredAnimation ClickAnimation { get; set; }

		/// <summary>
		/// Raises the click event.
		/// </summary>
		/// <param name="cursorInteraction">The cursor interaction.</param>
		public void RaiseClickEvent(CursorInteraction cursorInteraction)
		{
			this.CursorConfiguration?.RaiseClickEvent(cursorInteraction);
		}

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
		override public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var graphicOffset = offset + (this.CachedOffset ?? default);
			this.Graphic?.Draw(gameTime, drawContext, coordinates, color, graphicOffset);
			this.ClickAnimation?.Draw(gameTime, drawContext, coordinates, color, graphicOffset);

			if (this.GraphicText is not null)
			{
				var textDimensions = this.GraphicText.GetTextDimensions();
				var centeredOffset = new Vector2
				{ 
					X = (this.SubArea.Width - textDimensions.X) / 2f,
					Y = (this.SubArea.Height - textDimensions.Y) / 2f
				};
				var animationOffset = Vector2.Zero;

				if (true == this.ClickAnimation?.AnimationIsTrigged)
					animationOffset = this.PressedTextOffset;

				var graphicTextOffset = graphicOffset + centeredOffset + animationOffset;
				this.GraphicText.Write(gameTime, drawContext, coordinates, graphicTextOffset);
			}
		}

		/// <summary>
		/// Disposes of the user interface button.
		/// </summary>
		override public void Dispose()
		{
			this.CursorConfiguration?.Dispose();
		}
	}
}
