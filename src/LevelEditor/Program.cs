using Engine.DiskModels;
using LevelEditor;
using LevelEditor.Core.Initialization;
using System.Reflection;

// Create the game object
using var game = new Engine.Engine();

// Debug
game.InDebugMode = false;
game.DebugSpriteFontName = "Monolight";

// Registers the assemblies
game.DiskModelTypeResolver.RegisterAssembly(Assembly.GetAssembly(typeof(BaseDiskModel)));
game.DiskModelTypeResolver.RegisterAssembly(Assembly.GetAssembly(typeof(Common.DiskModels.ModelProcessorExporter)));

// Set the loading instructions
var loadingInstructions = GameContainer.GetLoadingInstructions(game._graphics);
game.SetLoadingInstructions(loadingInstructions);
game.SetInitialControlContextProvider(LevelEditorInitializer.GetInitialControlContext);

// Add the external service providers, each layer after the ones it depends on
game.AddExternalServiceProvider(Common.Core.Initialization.ServiceExporter.GetServiceContractPairs);
game.AddExternalServiceProvider(ServiceExporter.GetServiceContractPairs);

// Add the external model processor mappings
game.AddModelProcessingMapProvider(Common.DiskModels.ModelProcessorExporter.GetModelProcessingMappings);

// Add the asset registration providers
game.AddAssetRegistrationProvider(Common.Core.Initialization.CommonInitializer.GetAssetRegistrations);

// Add the initial models
game.AddInitialModelsProvider(LevelEditorInitializer.GetInitialUiModels);

// Add the function providers
game.AddFunctionProvider(LevelEditorInitializer.GetFunctionProviders);
game.AddFunctionProvider(Common.Core.Initialization.CommonInitializer.GetFunctionProviders);

// Run the game
GameContainer.Game = game;
game.Run();
