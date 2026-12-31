using Engine.Debugging.Models.Contracts;
using Engine.Physics.Areas.Models.Contracts;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models
{
	/// <summary>
	/// Represents the outline of an area, drawn on a draw layer in a color. Areas are only geometry, so this is what is added
	/// to a draw service, or to a debug draw runtime to show the area only in debug mode.
	/// </summary>
	public sealed class AreaOutline : IAmDrawable, IAmDebugDrawable
	{
		/// <summary>
		/// Gets or sets the area outlined. The outline follows it as it moves or changes size.
		/// </summary>
		public required IAmAArea Area { get; set; }

		/// <inheritdoc />
		public int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the color the outline is drawn in.
		/// </summary>
		public Color Color { get; set; } = Color.White;

		/// <inheritdoc />
		/// <remarks>Draws nothing when the area is outside the draw context's visible area.</remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			if (false == drawContext.IsVisible(this.Area.Bounds))
				return;

			this.Area.DrawOutline(gameTime, drawContext, this.Color);
		}

		/// <inheritdoc />
		/// <remarks>Draws nothing when the area is outside the draw context's visible area.</remarks>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext)
		{
			if (false == drawContext.IsVisible(this.Area.Bounds))
				return;

			this.Area.DrawOutline(gameTime, drawContext, this.Color);
		}
	}
}
