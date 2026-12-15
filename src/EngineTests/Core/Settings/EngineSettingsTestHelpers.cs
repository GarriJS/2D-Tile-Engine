using Engine.Core.Settings.Models;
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
				AllowWindowResizing = allowWindowResizing,
				ShowSystemCursor = showSystemCursor,
				QuitKey = Keys.OemTilde,
				QuitButton = Buttons.Back,
				DebugToggleKey = Keys.F1,
				StartInDebugMode = false,
				DebugSpriteFontName = "Monolight",
			};

			return result;
		}
	}
}
