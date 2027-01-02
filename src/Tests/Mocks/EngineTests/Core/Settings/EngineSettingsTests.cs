using Engine.Controls.Models;
using Engine.Core.Assets.Enums;
using Engine.Core.Settings.Models;
using Engine.Debugging.Enums;
using Engine.Screens.Enums;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EngineTests.Core.Settings
{
	public sealed class EngineSettingsTests
	{
		private static EngineSettings CreateSettings(Keys? quitKey = Keys.OemTilde, Buttons? quitButton = Buttons.Back, Keys? debugToggleKey = Keys.F1)
		{
			var result = new EngineSettings
			{
				WindowWidth = 1080,
				WindowHeight = 720,
				BackgroundColor = Color.CornflowerBlue,
				AllowWindowResizing = true,
				ShowSystemCursor = false,
				QuitKey = quitKey,
				QuitButton = quitButton,
				DebugToggleKey = debugToggleKey,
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

		private static GamePadState CreateGamePadState(Buttons buttons)
		{
			var gamePadButtons = new GamePadButtons(buttons);
			var result = new GamePadState(default, default, gamePadButtons, default);

			return result;
		}

		private static ControlState CreateControlState(params Keys[] freshKeys)
		{
			var result = new ControlState
			{
				MouseState = default,
				MousePosition = default,
				MouseVerticalScrollDelta = 0,
				TypedText = string.Empty,
				FreshPressedKeys = [.. freshKeys],
				PressedKeys = [],
				FreshActionControls = [],
				ActiveActionControls = [],
			};

			return result;
		}

		[Fact]
		public void IsQuitRequested_ReturnsTrue_WhenTheQuitKeyIsHeld()
		{
			var settings = CreateSettings();

			var result = settings.IsQuitRequested(new KeyboardState(Keys.OemTilde), default);

			Assert.True(result);
		}

		[Fact]
		public void IsQuitRequested_ReturnsTrue_WhenTheQuitButtonIsHeld()
		{
			var settings = CreateSettings();

			var result = settings.IsQuitRequested(default, CreateGamePadState(Buttons.Back));

			Assert.True(result);
		}

		[Fact]
		public void IsQuitRequested_ReturnsFalse_WhenNeitherIsHeld()
		{
			var settings = CreateSettings();

			var result = settings.IsQuitRequested(new KeyboardState(Keys.A), CreateGamePadState(Buttons.A));

			Assert.False(result);
		}

		[Fact]
		public void IsQuitRequested_ReturnsFalse_WhenThereIsNoQuitKeyOrButton()
		{
			var settings = CreateSettings(quitKey: null, quitButton: null);

			var result = settings.IsQuitRequested(new KeyboardState(Keys.OemTilde), CreateGamePadState(Buttons.Back));

			Assert.False(result);
		}

		[Fact]
		public void IsQuitRequested_UsesTheConfiguredKey_InsteadOfTilde()
		{
			var settings = CreateSettings(quitKey: Keys.Escape);

			Assert.True(settings.IsQuitRequested(new KeyboardState(Keys.Escape), default));
			Assert.False(settings.IsQuitRequested(new KeyboardState(Keys.OemTilde), default));
		}

		[Fact]
		public void IsDebugToggleRequested_ReturnsTrue_WhenTheDebugKeyWasJustPressed()
		{
			var settings = CreateSettings();

			var result = settings.IsDebugToggleRequested(CreateControlState(Keys.F1));

			Assert.True(result);
		}

		[Fact]
		public void IsDebugToggleRequested_ReturnsFalse_WhenAnotherKeyWasPressed()
		{
			var settings = CreateSettings();

			var result = settings.IsDebugToggleRequested(CreateControlState(Keys.F2));

			Assert.False(result);
		}

		[Fact]
		public void IsDebugToggleRequested_ReturnsFalse_WhenThereIsNoDebugKey()
		{
			var settings = CreateSettings(debugToggleKey: null);

			var result = settings.IsDebugToggleRequested(CreateControlState(Keys.F1));

			Assert.False(result);
		}
	}
}
