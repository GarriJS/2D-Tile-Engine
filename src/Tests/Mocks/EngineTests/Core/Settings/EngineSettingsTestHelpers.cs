using Engine.Core.Assets.Enums;
using Engine.Core.Settings.Models;
using Engine.Debugging.Enums;
using Engine.Screens.Enums;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EngineTests.Core.Settings
{
	public static class EngineSettingsTestHelpers
	{
		public static EngineSettings CreateEngineSettings(bool allowWindowResizing = true, bool showSystemCursor = false)
		{
			var result = new EngineSettings
			{
				WindowWidth = 1080,
				WindowHeight = 720,
				BackgroundColor = Color.CornflowerBlue,
				AllowWindowResizing = allowWindowResizing,
				ShowSystemCursor = showSystemCursor,
				QuitKey = Keys.OemTilde,
				QuitButton = Buttons.Back,
				DebugToggleKey = Keys.F1,
				StartInDebugMode = false,
				DebugSpriteFontName = "Monolight",
				LogDirectory = null,
				MinimumLogLevel = LogLevel.Trace,
				AssetLoadingMode = AssetLoadingMode.MainThread,
				GameResolution = null,
				ResolutionScaling = ResolutionScaling.WholeNumber,
				CollisionRuleName = null,
			};

			return result;
		}
	}
}
