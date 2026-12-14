using BaseContent;
using Common.Core.Initialization;
using LevelEditor.Core.Initialization;
using System.Collections.Generic;

// Create the game object
using var game = new Engine.Engine();

// Debug
game.InDebugMode = false;
game.DebugSpriteFontName = "Monolight";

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
