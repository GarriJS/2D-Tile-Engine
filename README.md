# Game

A 2D game engine built on [MonoGame](https://monogame.net/) (DesktopGL), with a tile-based level editor built on top of it.

## Requirements

- .NET SDK 8 or later. The projects target .NET 8; the SDK in use is .NET 10.
- Windows. MonoGame DesktopGL runs elsewhere too, but the project is only built and tested on Windows.

## Build, test and run

```
dotnet build src/Game.sln
dotnet test src/Game.sln
```

The build restores the MonoGame content tools (`dotnet tool restore`, from the one manifest in `src/.config`) and compiles the content in `BaseContent` and `LevelEditor` along the way. The build treats every warning as an error.

To run the level editor:

```
dotnet run --project src/LevelEditor
```

Or start the `LevelEditor` project from Visual Studio. Content is loaded from the program's folder, so it does not matter which folder it is started from.

## Using the level editor

| Input | Does |
|---|---|
| Left mouse button | Paints the selected tile under the cursor (layer 1) |
| <code>`</code> (the tilde key) or gamepad Back | Quits |
| F1 | Turns the debug overlay (frame and update rates, UI bounds) on and off |

The buttons at the bottom create, save and unload a level. Saved levels are listed in their own panel, and clicking one loads it. While a level is open, the spritesheet panel picks the tile to paint and the tile grid button shows or hides the grid.

Levels are saved as JSON in `Levels/LevelEditorContent/TileMaps/` in the repository, so they are versioned with the code. Outside a source checkout they go to `%AppData%\Game\Levels` instead.

## Solution layout

| Project | Holds |
|---|---|
| `Engine` | The engine: start-up, assets, input, drawing and updating, graphics, areas, collision, and disk models |
| `BaseContent` | Shared content (fonts, images, a tileset, input actions) and the content exporter |
| `Common` | Shared game features built on the engine: the user interface, cursors and tiling |
| `LevelEditor` | The level editor application |
| `Tests/Mocks/EngineTests`, `Tests/Mocks/CommonTests`, `Tests/Mocks/LevelEditorTests` | xUnit tests that use mocks in place of the graphics device, mirroring the folders of the project they test |
| `Tests/Integration/EngineIntegrationTests` | xUnit tests that run the real engine, with a real window and graphics device |

Each project depends only on the ones above it in this table.

## How the engine fits together

### Modules

A game is a list of modules on top of the engine. `LevelEditor/Program.cs` is the whole of it:

1. Build the `EngineSettings`.
2. Create the `Engine` with them.
3. Give it the loading instructions, which say where each content folder is.
4. Add the modules in layer order (`CommonModule`, then `LevelEditorModule`), each after the modules it depends on.
5. Run it.

A module implements `IEngineModule`, which has three methods, each called once:

- `GetServices` creates the module's services. It can look up anything earlier layers registered, with `GetRequiredService`, which fails at start-up naming the missing service.
- `GetRegistrations` returns what the module adds: disk model assemblies, model processors, asset types and named functions.
- `GetStartup` returns the models to process when the game starts, such as the opening user interface, and optionally the first control context.

### Start-up phases

The engine starts in phases. Each phase finishes for every service before the next one begins:

1. Every service is created.
2. Services that implement `IConfigure` are configured.
3. Every module's registrations are loaded.
4. The game components (the engine's managers) initialize.
5. Services that implement `ILoadContent` load their content.
6. Services that implement `IPrepare` get ready.
7. Each module starts (`GetStartup`).

Within a phase the engine goes layer by layer: engine services first, then each module in the order it was added. A service may rely on earlier phases being finished for every service, and on earlier layers having finished the current phase. It must not rely on another service in its own layer having finished the current phase: the order within a layer is not part of the contract. The engine enforces this by running each phase for a service before the services of its layer that it takes in its constructor, so relying on one of them fails on the first run rather than by luck. Work that needs that belongs in a later phase, usually `IPrepare`.

### Settings

`EngineSettings` holds the choices a game makes about how the engine runs: the starting window size, whether the window can be resized, whether the system cursor shows, the quit key and gamepad button, the debug key, whether debug mode is on at start, the debug font, the log folder and the minimum log level. Any key or button can be `null` to turn it off.

### Assets

Textures, fonts, sounds, songs and shaders are assets. A module adds an asset type with `AssetRegistration.For<TAsset>(provider)`, where the provider lists the names it can load and loads them.

- An asset loads the first time it is checked out (`TryCheckout`), and the object passed as the holder keeps it loaded for as long as that object is alive.
- A scope (`CreateScope`, `Persist`) keeps assets loaded regardless of holders until the scope is destroyed.
- `Sweep` unloads every asset with no live holders and no scope. `CollectAndSweep` runs a garbage collection first, so it is meant for transitions such as unloading a level, not for every frame.

A missing texture is drawn with a visible debug texture rather than crashing.

### Named functions

Click handlers and cursor updaters are referred to by name in models, so modules register them under a name in `GetRegistrations`. Functions are stored by their delegate type and then by name, and looked up with `GetFunction<T>(name)`, so a name only has to be unique among functions of the same type. Registering a name twice for the same type stops start-up. When a lookup fails, the message says whether nothing has the name or a function of another type does, naming both types. The level editor checks every click handler name it uses at start-up, so a mistake shows straight away rather than when a panel first opens.

### Logging

`ILoggingService.Log(level, source, message)` records something that went wrong or is worth knowing, such as a duplicate asset name or a font that is not loaded. The level is a `LogLevel` (`Trace`, `Debug`, `Info`, `Warn`, `Error`), and messages below `EngineSettings.MinimumLogLevel` are skipped. The source is the name of the class logging.

Every message goes to the debugger. When `EngineSettings.LogDirectory` is not `null`, it also goes to a file for the run in that folder, named after the start time and process id (`game-20261215-104201-123-4567.log`), so two copies of the game never share a file. Only the newest 5 files are kept. The level editor logs `Info` and above to `logs/` next to the program.

`Log` never waits on the disk and never throws. It queues the line, and a background task writes the queue in order to the open file, which other programs can read while the game runs. If messages come faster than they can be written, the extra ones are dropped and the count is logged. The engine writes out the queue when it is disposed, and when the game crashes it logs the exception first.

### Drawing and updating

Drawables and updateables are added to the runtime draw, overlaid draw and update services, and run in order of their draw layer or update order each frame. They can be added, removed or moved to another layer while the frame is running, including by themselves. Changes to the layer being run take effect from the next frame, so a frame never sees a list change under it.

While the world is drawn, `DrawContext.VisibleArea` holds the part of the world the camera can see, and drawables skip what is outside it with `DrawContext.IsVisible(bounds)`. Independent graphics, area outlines and drawable rectangles skip themselves when off screen, and a tile map layer only visits the rows and columns on screen, so the cost of drawing follows the screen rather than the size of the level. The overlaid draw leaves `VisibleArea` null, which means "draw everything". A drawable of your own that may be off screen should check it too.

## Tests

```
dotnet test src/Game.sln
```

- Tests use xUnit and Moq. Shared helpers live in a `...TestHelpers` static class, imported with `using static`.
- Test parallelization is turned off in `EngineTests`.
- Creating a MonoGame `Game` opens a native SDL window, and creating dozens of them from test threads has crashed the test host. Tests that need a `Game` share one through `GameFixture`: derive from `GameTestBase` and put the class in `[Collection(GameCollection.Name)]`. Do not create a `Game` of your own in a test, and do not register services on the shared one.

### Integration tests

`EngineIntegrationTests` starts the real engine once, with a small window and a real graphics device, and runs it frame by frame. A test module records each step of start-up, and textures are built in code, so the project needs no content. So is the font: `IntegrationFont` draws every glyph as a solid block of the same size, so where text lands can be checked pixel by pixel. The module registers it before content loads, and it is the engine's debug font, so the FPS and TPS counters exist.

- Put each test class in `[Collection(EngineCollection.Name)]` and take the `EngineHost` in its constructor. Use `[SkippableFact]` (or `[SkippableTheory]`) and start with `engineHost.SkipIfUnavailable()`, so the tests skip on a machine with no graphics device instead of failing. Where a device is expected, set `ENGINE_REQUIRE_GRAPHICS_DEVICE=1` and they fail instead; CI does this.
- CI has no graphics card, so the workflow installs Mesa's llvmpipe, a software OpenGL driver, next to the integration test binaries.
- The window and its graphics context belong to the engine's own thread, so do all engine work inside `engineHost.Invoke(...)`. `engineHost.RunFrames(n)` runs whole frames: one update and one draw each.
- Leave the engine as you found it: remove anything you add to it and put the camera back, as every test shares it.
- `Render(...)` in `IntegrationTestHelpers` draws offscreen and returns the pixels to assert on. It also saves a screenshot to `TestResults/EngineIntegrationTests/Screenshots/`, so you can see what was drawn.

The frame scenario measures real frames (time, managed memory allocated and garbage collections) for an empty scene and a 10,000 tile grid, and writes `TestResults/EngineIntegrationTests/frame-report.md`. It takes a few seconds and its times depend on the machine, so it only runs when asked. Run it in Release: a Debug build turns off the optimizations the game ships with, and its times can point the wrong way.

```
ENGINE_FRAME_SCENARIO=1 dotnet test src/Tests/Integration/EngineIntegrationTests -c Release --filter FullyQualifiedName~FrameScenario
```

In PowerShell, set the variable first with `$env:ENGINE_FRAME_SCENARIO = "1"`.

## Code style

The conventions are written down in [.claude/CLAUDE.md](.claude/CLAUDE.md), and `.editorconfig` makes the build enforce the parts it can check, such as `this.` qualification, naming, modifier order and unused usings.

CI also fails when formatting doesn't match `.editorconfig` (whitespace, line endings, final newlines and using order). Check it, or fix it, before pushing:

```
dotnet format src/Game.sln --verify-no-changes
dotnet format src/Game.sln
```

## License

The code is free to use under the [MIT License](LICENSE).

The fonts in `src/BaseContent/BaseContent/Fonts` are not covered by it. They keep their own creators' terms, which have not been checked yet, so check them before reusing the fonts.
