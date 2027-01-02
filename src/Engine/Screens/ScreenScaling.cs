using Engine.Screens.Enums;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Screens
{
	/// <summary>
	/// Works out where the game's image goes in the window, and where a window point is in the game.
	/// </summary>
	internal static class ScreenScaling
	{
		/// <summary>
		/// Gets the rectangle of the window the game's image is drawn into, centered, with bars around it.
		/// </summary>
		/// <param name="windowSize">The window's size, in pixels.</param>
		/// <param name="gameSize">The game resolution.</param>
		/// <param name="resolutionScaling">How the game is scaled up.</param>
		/// <returns>The rectangle, which is empty when the window has no size, such as when it is minimized.</returns>
		internal static Rectangle GetGameArea(Point windowSize, Point gameSize, ResolutionScaling resolutionScaling)
		{
			if ((0 >= windowSize.X) ||
				(0 >= windowSize.Y) ||
				(0 >= gameSize.X) ||
				(0 >= gameSize.Y))
				return Rectangle.Empty;

			var fitScale = MathF.Min(windowSize.X / (float)gameSize.X, windowSize.Y / (float)gameSize.Y);
			var scale = ((ResolutionScaling.WholeNumber == resolutionScaling) && (1 <= fitScale)) ? MathF.Floor(fitScale) : fitScale;
			var width = Math.Min(windowSize.X, (int)MathF.Round(gameSize.X * scale));
			var height = Math.Min(windowSize.Y, (int)MathF.Round(gameSize.Y * scale));
			var result = new Rectangle
			{
				X = (windowSize.X - width) / 2,
				Y = (windowSize.Y - height) / 2,
				Width = width,
				Height = height,
			};

			return result;
		}

		/// <summary>
		/// Turns a point in the window into the game pixel it is over.
		/// </summary>
		/// <param name="windowPoint">The point in the window, in pixels.</param>
		/// <param name="gameArea">The rectangle of the window the game's image is drawn into.</param>
		/// <param name="gameSize">The game resolution.</param>
		/// <returns>The point in the game, which is outside the game when the window point is over a bar.</returns>
		internal static Vector2 WindowToGame(Vector2 windowPoint, Rectangle gameArea, Point gameSize)
		{
			if ((0 >= gameArea.Width) ||
				(0 >= gameArea.Height))
				return windowPoint;

			var result = new Vector2
			{
				X = (windowPoint.X - gameArea.X) * gameSize.X / gameArea.Width,
				Y = (windowPoint.Y - gameArea.Y) * gameSize.Y / gameArea.Height,
			};

			return result;
		}
	}
}
