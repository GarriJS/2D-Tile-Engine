using BaseContent;
using BaseContent.BaseContentConstants.Fonts;
using Common.Core.Initialization;
using Engine.Core.Assets.Enums;
using Engine.Core.Settings.Models;
using Engine.Debugging.Enums;
using Engine.Screens.Enums;
using LevelEditor.Core.Initialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;

// Choose how the engine runs. The editor draws its own cursor, so the system one is hidden.
var settings = new EngineSettings
{
	WindowWidth = 1080,
	WindowHeight = 720,
	BackgroundColor = Color.CornflowerBlue,
	AllowWindowResizing = true,
	ShowSystemCursor = false,
	QuitKey = Keys.OemTilde,
	QuitButton = Buttons.Back,
	DebugToggleKey = Keys.F1,
	StartInDebugMode = false,
	DebugSpriteFontName = FontNames.MonoLight,
	LogDirectory = Path.Combine(AppContext.BaseDirectory, "logs"),
	MinimumLogLevel = LogLevel.Info,
	AssetLoadingMode = AssetLoadingMode.MainThread,
	GameResolution = null,
	ResolutionScaling = ResolutionScaling.WholeNumber,
	CollisionRuleName = null,
};

// Create the game object
using var game = new Engine.Engine(settings);

// Set the loading instructions
List<IAmAContentExporter> contentExporters =
[
	new ContentExporter(LevelEditor.LevelEditorContent.ContentManagerParams.ContentManagerName),
	new ContentExporter(BaseContent.BaseContent.ContentManagerParams.ContentManagerName),
];
var loadingInstructions = LoadingInstructionsFactory.GetLoadingInstructions(contentExporters, game.Graphics);
game.SetLoadingInstructions(loadingInstructions);

// Add the modules, each layer after the ones it depends on
game.AddModule(new CommonModule());
game.AddModule(new LevelEditorModule());

// Run the game
game.Run();
