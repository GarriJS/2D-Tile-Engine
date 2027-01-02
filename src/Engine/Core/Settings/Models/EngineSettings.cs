using Engine.Controls.Models;
using Engine.Core.Assets.Enums;
using Engine.Debugging.Enums;
using Engine.Screens.Enums;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Engine.Core.Settings.Models
{
	/// <summary>
	/// Represents the choices a game makes about how the engine runs, such as the window size and the quit and debug keys.
	/// </summary>
	public sealed class EngineSettings
	{
		/// <summary>
		/// Gets or sets the starting width of the window, in pixels.
		/// </summary>
		public required int WindowWidth { get; set; }

		/// <summary>
		/// Gets or sets the starting height of the window, in pixels.
		/// </summary>
		public required int WindowHeight { get; set; }

		/// <summary>
		/// Gets or sets the color the screen is cleared to each frame, before the world is drawn.
		/// </summary>
		public required Color BackgroundColor { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the user can resize the window.
		/// </summary>
		public required bool AllowWindowResizing { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the operating system's mouse cursor shows over the window. Turn it off when the
		/// game draws its own cursor.
		/// </summary>
		public required bool ShowSystemCursor { get; set; }

		/// <summary>
		/// Gets or sets the key that quits the game while held, or null for no quit key.
		/// </summary>
		public required Keys? QuitKey { get; set; }

		/// <summary>
		/// Gets or sets the button on the first gamepad that quits the game while held, or null for no quit button.
		/// </summary>
		public required Buttons? QuitButton { get; set; }

		/// <summary>
		/// Gets or sets the key that turns debug mode on and off, or null for no debug key.
		/// </summary>
		public required Keys? DebugToggleKey { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether debug mode is on when the game starts.
		/// </summary>
		public required bool StartInDebugMode { get; set; }

		/// <summary>
		/// Gets or sets the name of the font the debug counters are written in, or null for no debug counters.
		/// </summary>
		public required string? DebugSpriteFontName { get; set; }

		/// <summary>
		/// Gets or sets the folder the log files go in, or null to log to the debugger only. Each run writes its own file, and
		/// only the newest few are kept.
		/// </summary>
		public required string? LogDirectory { get; set; }

		/// <summary>
		/// Gets or sets the lowest level that is logged, such as <see cref="LogLevel.Info"/> to skip trace and debug messages.
		/// </summary>
		public required LogLevel MinimumLogLevel { get; set; }

		/// <summary>
		/// Gets or sets where background asset loads run: on the main thread, a slice of each frame at a time, which works on
		/// every platform, or on one worker thread, which keeps frames smooth while a large load runs.
		/// </summary>
		public required AssetLoadingMode AssetLoadingMode { get; set; }

		/// <summary>
		/// Gets or sets the resolution the game is drawn at, such as 320 by 180 for pixel art, which is then scaled into the
		/// window; or null to draw straight to the window at its own size.
		/// </summary>
		public required Point? GameResolution { get; set; }

		/// <summary>
		/// Gets or sets how the game resolution is scaled up to the window, when one is set.
		/// </summary>
		public required ResolutionScaling ResolutionScaling { get; set; }

		/// <summary>
		/// Gets or sets the name of the collision rule, a <c>Func&lt;CollisionContext, bool&gt;</c> a module registers among its
		/// functions to decide if two overlapping collision areas collide, or null for no rule, so every overlap is a collision.
		/// A named rule must be registered with that type, or the engine throws at startup.
		/// </summary>
		public required string? CollisionRuleName { get; set; }

		/// <summary>
		/// Determines if the player is asking to quit, by holding the quit key or the quit button.
		/// </summary>
		/// <param name="keyboardState">The keyboard state.</param>
		/// <param name="gamePadState">The state of the first gamepad.</param>
		/// <returns>A value indicating whether the game should quit.</returns>
		public bool IsQuitRequested(KeyboardState keyboardState, GamePadState gamePadState)
		{
			var quitKeyHeld = (this.QuitKey is Keys quitKey) &&
							  (true == keyboardState.IsKeyDown(quitKey));
			var quitButtonHeld = (this.QuitButton is Buttons quitButton) &&
								 (true == gamePadState.IsButtonDown(quitButton));
			var result = quitKeyHeld || quitButtonHeld;

			return result;
		}

		/// <summary>
		/// Determines if the player has just pressed the debug key.
		/// </summary>
		/// <param name="controlState">The control state.</param>
		/// <returns>A value indicating whether debug mode should be turned on or off.</returns>
		public bool IsDebugToggleRequested(ControlState controlState)
		{
			var result = (this.DebugToggleKey is Keys debugToggleKey) &&
						 (true == controlState.KeyIsFresh(debugToggleKey));

			return result;
		}
	}
}
