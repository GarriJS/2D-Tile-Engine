using Microsoft.Xna.Framework;

namespace Common.Controls.Cursors.Models
{
	/// <summary>
	/// Represents a hover state.
	/// </summary>
	public sealed class HoverState
	{
		/// <summary>
		/// Gets or initializes the hover location.
		/// </summary>
		public Vector2 HoverLocation { get; init; }

		/// <summary>
		/// Gets or initializes a value indicating whether the user interface claims the hover location, so that the world below should ignore it.
		/// </summary>
		public bool IsOverUi { get; init; }
	}
}
