# Engine

A 2D game engine built on [MonoGame](https://monogame.net/) (DesktopGL), targeting .NET 8. It gives a game a start-up sequence, assets, saving and loading, an update and draw loop, images, animations and text, keyboard and mouse input with text editing, a camera, areas and collision detection, and debugging and logging.

The engine depends only on MonoGame. A game connects to it by adding **modules**: each module hands the engine its services, its registrations and what to do when the game starts. The engine runs everything in a fixed order and gives each module the services of the engine and of the modules added before it.

- [Connecting a game](#connecting-a-game)
- [Settings](#settings)
- [Content and loading instructions](#content-and-loading-instructions)
- [Modules](#modules)
- [Start-up phases](#start-up-phases)
- [The services the engine provides](#the-services-the-engine-provides)
- [The game loop](#the-game-loop)
- [Updating and drawing](#updating-and-drawing)
- [Assets](#assets)
- [Disk models and model processing](#disk-models-and-model-processing)
- [Named functions](#named-functions)
- [Named types](#named-types)
- [Graphics](#graphics)
- [Text](#text)
- [Audio](#audio)
- [Input](#input)
- [Camera](#camera)
- [Positions, areas and collisions](#positions-areas-and-collisions)
- [Debugging](#debugging)
- [Logging](#logging)
- [Other services and helpers](#other-services-and-helpers)
- [Not yet supported](#not-yet-supported)

## Connecting a game

A game's entry point does five things:

1. Build the `EngineSettings`.
2. Create the `Engine` with them.
3. Give it the `LoadingInstructions`, which say where the content is. They are set after the engine is created because building content managers needs the engine's services.
4. Add the modules in layer order, each after the modules it depends on.
5. Run it.

```csharp
var settings = new EngineSettings
{
	WindowWidth = 1280,
	WindowHeight = 720,
	BackgroundColor = Color.Black,
	AllowWindowResizing = true,
	ShowSystemCursor = true,
	QuitKey = Keys.Escape,
	QuitButton = Buttons.Back,
	DebugToggleKey = Keys.F1,
	StartInDebugMode = false,
	DebugSpriteFontName = "DebugFont",
	LogDirectory = Path.Combine(AppContext.BaseDirectory, "logs"),
	MinimumLogLevel = LogLevel.Info,
	CollisionRuleName = null,
};

using var engine = new Engine.Engine(settings);

var contentManager = new ContentManager(engine.Services, AppContext.BaseDirectory);
var loadingInstructions = new LoadingInstructions
{
	ContentManagers = new Dictionary<string, ContentManager>
	{
		["GameContent"] = contentManager,
	},
	Linkages =
	[
		new ContentManagerLinkage
		{
			ContentManagerName = "GameContent",
			ContentFolder = ImageContentKind.ContentFolder,
			ContentName = "Player",
		},
		new ContentManagerLinkage
		{
			ContentManagerName = "GameContent",
			ContentFolder = FontContentKind.ContentFolder,
			ContentName = "DebugFont",
		},
		new ContentManagerLinkage
		{
			ContentManagerName = "GameContent",
			ContentFolder = ControlContentKind.ContentFolder,
			ContentName = "Controls",
		},
	],
};

engine.SetLoadingInstructions(loadingInstructions);
engine.AddModule(new SharedFeaturesModule());
engine.AddModule(new MyGameModule());
engine.Run();
```

`Engine` derives from MonoGame's `Game`, so `engine.Services`, `engine.Content`, `engine.Window` and the rest of `Game` are available. It also exposes `Settings`, `Graphics` (the `GraphicsDeviceManager`) and `DiskModelTypeResolver`.

Running the engine without calling `SetLoadingInstructions` fails at once with a message saying so.

## Settings

`EngineSettings` holds every choice a game makes about how the engine runs. All of its properties are required, and any key, button, font, folder or rule can be `null` to turn that feature off.

| Setting | Does |
|---|---|
| `WindowWidth`, `WindowHeight` | The starting window size in pixels. The camera's viewport starts at this size. |
| `BackgroundColor` | The color the screen is cleared to each frame, before anything is drawn. |
| `AllowWindowResizing` | Whether the player can resize the window. The camera follows the window size. |
| `ShowSystemCursor` | Whether the operating system's cursor shows. Turn it off when the game draws its own. |
| `QuitKey`, `QuitButton` | A key, and a button on the first gamepad, that quit the game while held. |
| `DebugToggleKey` | The key that turns debug mode on and off. |
| `StartInDebugMode` | Whether debug mode is on when the game starts. |
| `DebugSpriteFontName` | The font the FPS and TPS counters are written in, which is also the fallback font. `null` means no counters. |
| `LogDirectory` | The folder log files go in. `null` logs to the debugger only. |
| `MinimumLogLevel` | The lowest `LogLevel` that is logged. |
| `CollisionRuleName` | The name of the function that decides which overlaps are collisions. `null` makes every overlap a collision. See [Collisions](#collisions). |
| `AssetLoadingMode` | Where background asset loads run: `MainThread`, a slice of each frame, or `WorkerThread`. See [Loading in the background](#loading-in-the-background). |
| `GameResolution` | The resolution the game is drawn at, such as 320 by 180 for pixel art, scaled up to the window. `null` draws straight to the window at its own size. See [Resolution scaling](#resolution-scaling). |
| `ResolutionScaling` | How the game resolution is scaled up to the window: `WholeNumber` or `Fit`. |

## Content and loading instructions

The engine reads content through MonoGame content managers. `LoadingInstructions` holds:

- `ContentManagers`: each content manager, by name.
- `Linkages`: one `ContentManagerLinkage` per piece of content, giving the content manager's name, the folder inside it, and the content's name.

Content is found by **content kind**. A content kind is a class that implements `IAmAContentKind` and names the folder its content lives in, through a static `ContentFolder` property. The engine reads four kinds, in `Engine.Core.Initialization.Models.BuiltIn`:

| Kind | Folder | Holds |
|---|---|---|
| `ImageContentKind` | `Images` | Textures, compiled by the content pipeline |
| `FontContentKind` | `Fonts` | Sprite fonts, compiled by the content pipeline |
| `SoundEffectContentKind` | `SoundEffects` | Sound effects, compiled by the content pipeline |
| `ControlContentKind` | `Controls` | JSON files of input actions (see [Actions](#actions)) |

A linkage belongs to a kind when its `ContentFolder` equals the kind's `ContentFolder`, so always set it from the kind (`ImageContentKind.ContentFolder`) rather than writing the string by hand. A mistyped folder is never read. Folder names are case sensitive on some systems.

Content is loaded from `<content manager root>/<content manager name>/<folder>/<content name>`. With the content manager rooted at `AppContext.BaseDirectory`, as above, the files are:

```
<program folder>/
	GameContent/
		Images/Player.xnb
		Fonts/DebugFont.xnb
		SoundEffects/Jump.xnb
		Controls/Controls.json
```

Several content managers can be used at once, so content from different projects can live side by side. When two content managers have content of the same kind and name, the first one's is used and the conflict is reported.

A game adds a kind of content of its own by adding a class:

```csharp
public sealed class SongContentKind : IAmAContentKind
{
	public static string ContentFolder { get; } = "Songs";
}
```

`ILoadingInstructionsService.GetContentNamesForContentManager<SongContentKind>(contentManagerName)` then lists that kind's content, and a `ContentAssetProvider` can load it as an asset (see [Assets](#assets)).

The module that reads the kind registers it with `ContentKindRegistration.For<SongContentKind>()` in `ModuleRegistrations.ContentKinds`. At start-up, once every module has registered, the engine logs a warning for each linkage whose folder no registered kind reads, as such content would otherwise be silently never loaded.

## Modules

A module implements `IEngineModule`. The engine calls each of its three methods once, at a set point in start-up, and passes the `GameServiceContainer` holding every service registered so far.

```csharp
public sealed class MyGameModule : IEngineModule
{
	public (Type type, object provider)[] GetServices(GameServiceContainer gameServices)
	{
		var loggingService = gameServices.GetRequiredService<ILoggingService>();
		var runtimeUpdateService = gameServices.GetRequiredService<IRuntimeUpdateService>();
		var playerService = new PlayerService(loggingService, runtimeUpdateService);

		(Type type, object provider)[] result =
		[
			(typeof(IPlayerService), playerService),
		];

		return result;
	}

	public ModuleRegistrations GetRegistrations(GameServiceContainer gameServices)
	{
		var playerService = gameServices.GetRequiredService<IPlayerService>();
		var playerProcessor = ModelProcessor.For<PlayerModel, Player>(model => playerService.GetPlayerFromModel(model));
		var result = new ModuleRegistrations
		{
			DiskModelAssemblies = [typeof(PlayerModel).Assembly],
			ModelProcessors = [playerProcessor],
			AssetRegistrations = [],
			Functions =
			[
				new FunctionGroup<Func<CollisionContext, bool>>
				{
					["GameCollisionRule"] = playerService.IsCollision,
				},
			],
			ContentKinds = [],
		};

		return result;
	}

	public ModuleStartup GetStartup(GameServiceContainer gameServices)
	{
		var playerModel = new PlayerModel { /* ... */ };
		var result = new ModuleStartup
		{
			InitialModels = [playerModel],
			InitialControlContext = new GameplayControlContext(),
		};

		return result;
	}
}
```

- **`GetServices`** creates the module's services and returns them as pairs of the contract type and the object. It can look up anything earlier layers registered with `GetRequiredService<T>()`, an extension in `Engine.Monogame` that fails at start-up naming the missing service. A service that derives from MonoGame's `GameComponent` is also added to the game's components, so it updates (and draws, for a `DrawableGameComponent`) every frame.
- **`GetRegistrations`** returns a `ModuleRegistrations`:
  - `DiskModelAssemblies`: assemblies whose disk models can be saved and loaded (see [Disk models](#disk-models-and-model-processing)).
  - `ModelProcessors`: one `ModelProcessor` per model type, turning a model into a live object.
  - `AssetRegistrations`: asset types and their providers (see [Assets](#assets)).
  - `Functions`: named functions in `FunctionGroup<T>` blocks (see [Named functions](#named-functions)).
  - `ContentKinds`: the content kinds the module reads beyond the engine's own (see [Content and loading instructions](#content-and-loading-instructions)).
- **`GetStartup`** returns a `ModuleStartup`:
  - `InitialModels`: models processed in order when the game starts, through the model processors. A model with no processor is skipped and logged.
  - `InitialControlContext`: the control context that receives input first, or `null`. When several modules give one, the last module's wins, and a warning naming both is logged.

Modules are **layers**. A module may use whatever the engine and the modules before it registered, never the modules after it.

## Start-up phases

The engine starts in phases, and each phase finishes for every service before the next begins:

1. **Create.** The engine creates its own services, then calls `GetServices` on each module in order.
2. **Configure.** Services that implement `IConfigure` have `Configure()` called. Every service exists, but nothing has loaded.
3. **Register.** The engine loads its own registrations, then calls `GetRegistrations` on each module in order.
4. **Initialize components.** MonoGame initializes the game components, which are the engine's managers. This is where the controls files are read and the managers take their update and draw orders.
5. **Load content.** Services that implement `ILoadContent` have `LoadContent()` called. Registrations are in, so assets and functions can be looked up.
6. **Prepare.** Services that implement `IPrepare` have `Prepare()` called. Every service has its content, so a service can use what others of its own layer loaded.
7. **Start modules.** `GetStartup` is called on each module in order, its initial models are processed, and the initial control context is set. Every service is ready by now, so this is where game code starts.

Within a phase the engine goes layer by layer: engine services first, then each module's services in the order the modules were added. So:

- A service may rely on **earlier phases** having finished for every service.
- A service may rely on **earlier layers** having finished the current phase.
- A service must **not** rely on another service of its own layer having finished the current phase. The order within a layer is not part of the contract.

The engine enforces the last rule. Within a layer, each phase runs a service *before* the services it takes in its constructor, so a service that relies on one of its dependencies having finished the phase fails on the first run instead of working by luck. Work that needs another service of the same layer to have loaded its content belongs in `IPrepare`. Dependencies the constructor doesn't show, such as a property set later, are not seen by this check.

A service implements only the phase interfaces it needs. A service contract can compose them, for example `public interface IPlayerService : ILoadContent`.

A service that implements `IDisposable` is disposed when the engine closes, before the graphics device goes: later layers first, and within a layer a service before the services it depends on, so nothing is disposed while another service still uses it. The game components and the content manager are left to MonoGame.

## The services the engine provides

Every engine service is registered under its contract and can be looked up by a module with `GetRequiredService<T>()`.

| Contract | Does |
|---|---|
| `ILoggingService` | Logs messages to the debugger and a file. See [Logging](#logging). |
| `IAssetService` | Loads assets on first use and unloads them once nothing holds them. See [Assets](#assets). |
| `ITextureService` | Checks textures out by name. |
| `IFontService` | Gets sprite fonts by name, and holds the debug font. |
| `ILoadingInstructionsService` | Reads the content managers and the content names of each kind. |
| `IJsonService` | Finds, lists and names JSON files in content folders. |
| `DiskModelTypeResolver` | Saves and loads disk models with their type. |
| `IModelProcessingService` | Turns models into live objects through the model processors. |
| `IFunctionService` | Holds the named functions. |
| `IRuntimeUpdateService` | Updates updateables by update order. |
| `IRuntimeWorldDrawService` | Draws drawables by draw layer, in the world, through the camera. |
| `IRuntimeOverlaidDrawService` | Draws drawables by draw layer, on the screen, above the world. |
| `IDrawingService` | Draws textures and rectangles with the sprite batch. |
| `IWritingService` | Draws text. |
| `DrawContext` | Holds the drawing, writing and graphics device services, and is passed to everything that draws. |
| `IControlService` | Reads input each frame and hands it to the active control context. |
| `IActionControlService` | Reads input actions from the controls files. |
| `ICameraService` | Holds the camera and runs its tasks. |
| `IGraphicService` | Builds graphics and texture regions from models. |
| `IImageService` | Builds simple and composite images from models. |
| `IAnimationService` | Builds animations from models. |
| `ISoundService` | Builds sounds from models. See [Audio](#audio). |
| `IAudioService` | Plays sounds on the project's tracks. See [Audio](#audio). |
| `IIndependentGraphicService` | Builds graphics that have their own position. |
| `IGraphicTextService` | Builds text from models and measures strings. |
| `IPositionService` | Builds positions from models. |
| `IAreaService` | Builds areas and sub areas from models. |
| `ICollisionService` | Builds collision areas from models and finds collisions. |
| `IDebugService` | Turns debug mode on and off, and holds the debug runtimes and the FPS and TPS counters. |
| `IRandomService` | Gives random numbers. |
| `ContentManager` | The game's own content manager (`engine.Content`). |

## The game loop

Each frame, the engine:

1. Quits if the quit key or quit button is held.
2. Updates the game components in update order:
   1. The control service reads the keyboard and mouse into a `ControlState` and hands it to the active control context.
   2. The runtime update service updates every updateable.
   3. The camera service runs the camera's tasks and applies any movement the control context asks for, so the camera sees where things moved to this frame.
   4. Game components a module added, in their own update order.
3. Toggles debug mode if the debug key was just pressed.
4. Clears the screen to the background color.
5. Draws the world through the camera, then the overlay on the screen above it.

The update and draw orders of the engine's own components are in `ManagerOrderConstants`.

## Updating and drawing

Anything that changes over time or is drawn opts in through a small interface and is added to a runtime service.

### Updateables

```csharp
public interface IAmUpdateable
{
	int UpdateOrder { get; set; }
	void Update(GameTime gameTime);
}
```

Add it with `IRuntimeUpdateService.AddUpdateable`, remove it with `RemoveUpdateable`, and move it with `ChangeUpdateableOrder`. Updateables run lowest update order first.

### Drawables

```csharp
public interface IAmDrawable
{
	int DrawLayer { get; set; }
	void Draw(GameTime gameTime, DrawContext drawContext);
}
```

There are two draw services, and a drawable goes in one of them:

- `IRuntimeWorldDrawService` draws the world through the camera, so its drawables move, zoom and turn with it.
- `IRuntimeOverlaidDrawService` draws on the screen after the world, without the camera, so its drawables stay put on the screen. This is the place for a user interface or a cursor.

Both have `AddDrawable`, `RemoveDrawable` and `ChangeDrawableLayer`, and draw lowest draw layer first.

Something made of several parts on different layers, such as a map with a floor and a roof, implements `IHaveDrawables` and is added with `AddDrawableGroup`. Each of its drawables is added on its own layer, so other drawables can be drawn between them. Adding the group again adds only the drawables not added yet and moves any whose layer changed. Before taking a drawable out of a group, remove it from the draw service.

Updating works the same way: something whose parts update at different orders implements `IHaveUpdateables` and is added to `IRuntimeUpdateService` with `AddUpdateableGroup`.

Drawables and updateables can be added, removed or moved at any time, including while the frame is running and by themselves. Changes to the layer being run take effect from the next frame, so a frame never sees its list change under it.

### Sub drawables

Parts that are drawn by their owner, rather than added to a draw service, implement `IAmSubDrawable` (or `IAmSubWritable` for text). The owner passes the coordinates to draw at, a color and an optional offset:

```csharp
void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default);
```

Graphics, images, animations and collision areas are sub drawables, so one image can be drawn by many owners.

### The draw context

`DrawContext` is passed to everything that draws, and holds:

- `DrawingService` (`IDrawingService`): draws a texture region at coordinates with a color, stretched to a size, flipped into a rectangle, or rotated and scaled around an origin, and draws a filled rectangle. It also exposes the `SpriteBatch`, a one-pixel white `Pixel` texture, and the `Transform` of the current draw. Code that ends the sprite batch and begins it again part way through, to change the rasterizer state for example, must pass that transform back to `BeginDraw`, or what it draws next is no longer seen through the camera.
- `WritingService` (`IWritingService`): draws a string with a font, given by name or as a `SpriteFont`.
- `GraphicsDeviceService`: MonoGame's graphics device service.
- `VisibleArea`: during the world draw, the part of the world on screen (the camera's `VisibleArea`); null during the overlay draw and outside the draw managers. `IsVisible(bounds)` says whether bounds overlap it, and is always true when it is null. Independent graphics, area outlines and drawable rectangles skip themselves when off screen, and a tiled texture region draws only the repeats on screen. A drawable made of many parts can use it to skip the parts that are off screen.

Drawing uses alpha blending and point sampling, so pixel art stays sharp.

### Resolution scaling

With `EngineSettings.GameResolution` set, the game is drawn at that resolution and scaled up to the window, as pixel-art games usually are:

- Each frame, the world and the overlay are both drawn into an image of exactly the game resolution, so everything sits on the game's pixel grid, rotated sprites included. The image is then stretched into the window with point sampling, centered, with black bars where the window's shape differs.
- `ResolutionScaling.WholeNumber` scales by 1x, 2x, 3x and so on, so every game pixel is the same size on screen; a window smaller than the game falls back to fitting. `ResolutionScaling.Fit` fills as much of the window as the shape allows, with the thinnest bars, though some game pixels are then drawn a screen pixel larger than others.
- The camera's viewport is the game resolution, whatever the window's size, so resizing the window only changes the scale.
- `ControlState.MousePosition` is in game pixels, so it lines up with what is drawn, and can be passed straight to `Camera.ScreenToWorld`. It is outside the game when the mouse is over a bar. `ControlState.MouseState`'s own position stays in window pixels.

`IScreenService` has `GameSize`, the size the game is drawn at, `GameArea`, where the game sits in the window, and `WindowToGame`, which turns any window point into game pixels. The engine calls its `BeginFrame` and `EndFrame` around each frame's draw passes. Without a game resolution, the game is drawn straight to the window, `GameSize` is the window's size and mouse positions are window pixels.

## Assets

Textures, fonts, sound effects and songs are **assets**. An asset type is a class that implements `IAmAAsset`, and that exact class is the key assets are looked up by, so the same name can be used by different asset types. The engine's types are in `Engine.Core.Assets.Models.BuiltIn`: `TextureAsset`, `SpriteFontAsset`, `SoundEffectAsset` and `SongAsset`.

Assets load the first time they are used and unload once nothing uses them:

- **Checkout.** `IAssetService.TryCheckout<TAsset>(name, holder, out asset)` loads the asset if needed and returns it. The holder is the object using it, and the asset stays loaded for as long as the holder is alive. Holders are tracked weakly, so nothing has to give an asset back.
- **Scopes.** `CreateScope(name)` makes a scope, such as for a level. `Persist<TAsset>(name, scope)` keeps an asset loaded for as long as the scope exists, whatever its other holders do. `DestroyScope(scope)` lets go of them.
- **Sweep.** `Sweep()` forgets holders that were collected and unloads every asset left with no holder and no scope. `CollectAndSweep()` runs a garbage collection first so dropped holders are noticed. It pauses the game, so call it at a transition, such as unloading a level, not every frame. Nothing unloads until the game sweeps.

`ITextureService.TryCheckoutTexture` and `IFontService.GetSpriteFont` are the usual way to get textures and fonts, and `ISoundService` checks sound effects out for the sounds it builds. Every font is loaded at start-up and kept for the life of the game.

### Loading in the background

A large load, such as a level's, can run in the background so it doesn't stall a frame, with a loading screen showing its progress:

```csharp
var scope = assetService.CreateScope("Forest");
_ = assetService.AddToScope<TextureAsset>("forest_tiles", scope);
_ = assetService.AddToScope<SoundEffectAsset>("forest_wind", scope);
var load = assetLoadingService.LoadScope(scope);

// Each frame, in the loading screen:
progressBar.Fill = load.Progress;

if (true == load.IsDone)
	StartLevel(load.FailedAssetNames);
```

`AddToScope` adds an asset to the scope without loading it, and `IAssetLoadingService.LoadScope` loads every asset in the scope that isn't loaded yet. The returned `AssetScopeLoad` counts loaded and failed assets, and the reason for each failure is logged. Loaded assets become usable at the start of a frame, and nothing on the main thread waits for the loads.

`EngineSettings.AssetLoadingMode` sets where the loads run:

- **`MainThread`** loads on the main thread for up to `AssetLoadingConstants.MAIN_THREAD_FRAME_BUDGET_MILLISECONDS` each frame, always at least one asset. It works on every platform, but one large asset still takes the whole frame it loads in.
- **`WorkerThread`** loads on one worker thread, so frames stay smooth. MonoGame hands graphics content to the main thread between frames, so each texture is usable a frame or so after it loads.

While a worker thread is loading (`IAssetLoadingService.IsLoadingOnWorkerThread`), an asset that isn't loaded yet can't be checked out or persisted, and `Sweep` does nothing; each is logged as a warning. Loading such an asset on the main thread could corrupt the content manager the worker is using, or deadlock, as the worker would be waiting for the main thread to take its texture. Load everything the loading screen itself needs before starting the load, and build the level's objects once it is done.

### Adding asset types and providers

A module adds an asset type in its registrations with `AssetRegistration.For<TAsset>(provider)`. The provider implements `IAssetProvider<TAsset>`: it lists the names it can load, loads an asset by name, unloads it, and can report names it found more than once. The registration keeps the asset type, so a provider can only be registered with its own type.

For content compiled by the content pipeline, `ContentAssetProvider<TAsset, TContent, TContentKind>` does the work: it reads the names of a content kind from the loading instructions and loads them through their content manager.

```csharp
var loadingInstructionsService = gameServices.GetRequiredService<ILoadingInstructionsService>();
var songProvider = new ContentAssetProvider<SongAsset, Song, SongContentKind>(
	loadingInstructionsService,
	song => new SongAsset { Song = song });
var registration = AssetRegistration.For(songProvider);
```

Assets no provider covers, such as generated textures, can be registered one at a time with `IAssetService.Register<TAsset>(name, load, unload)`.

## Disk models and model processing

Everything that can be saved has a **disk model**: a plain class, deriving from `BaseDiskModel`, that is written to and read from JSON. Live objects turn themselves back into their model through `ICanBeSerialized<T>.ToModel()`, and services turn a model into the live object.

### Saving and loading

`ModelSerializer<T>` reads and writes models with `System.Text.Json`. Saving writes to a temporary file next to the target and then moves it over the old one, so a failed save never corrupts an existing file.

Abstract disk model types are saved with a `"Type"` property naming the concrete type, so a property typed as an abstract model (such as `GraphicBaseModel`) can hold any of its derived models. `DiskModelTypeResolver` makes this work, and its `SerializerOptions` are the ready-made options for every disk model save and load: the resolver, and `RectangleJsonConverter` for MonoGame rectangles. To change a setting, such as indenting, copy them with `new JsonSerializerOptions(resolver.SerializerOptions)` and change the copy.

```csharp
var options = engine.DiskModelTypeResolver.SerializerOptions;
var serializer = new ModelSerializer<PlayerModel>();

serializer.Serialize(filePath, playerModel, options);

var loadedModel = serializer.Deserialize(filePath, options);
```

The engine registers its own disk models. A module lists the assemblies holding its disk models in `ModuleRegistrations.DiskModelAssemblies`, and every non-abstract `BaseDiskModel` in them is registered under its class name. Because the class name is what is saved, two disk models with the same name in different namespaces stop start-up with a message naming both.

### Model processors

A `ModelProcessor` turns models of one type into something else, usually the live object. It is created with a typed function, and called directly with no reflection:

```csharp
var processor = ModelProcessor.For<PlayerModel, Player>(model => playerService.GetPlayerFromModel(model));
```

`IModelProcessingService` holds one processor per model type, and adding a second for the same type stops start-up. It is used to:

- process the initial models of each module at start-up,
- build a live object when only the model's base type is known: `InvokeModel<TResult>(model)` throws, naming the model and the expected type, when there is no processor or its result has the wrong type, and `TryInvokeModel` returns `false` instead.

A model whose type has no processor of its own uses the processor of its nearest base type that has one, so a subclass of a model needs its own processor only when it builds something else.

The engine adds processors for all of its own models: positions, areas, sub areas, collision areas, texture regions, images, independent graphics, text lines, simple and writable text, animations, triggered animations, simple sounds, sound variants, cued sounds and action controls.

A model that can't be built, such as an image whose texture is missing, always throws, and the reason is logged as an error first, so it is in the log even when something catches the exception. Bad models fail when they are loaded, not part way through play.

## Named functions

Models can refer to code by name, for click handlers, behaviours or the collision rule. A module registers functions in `ModuleRegistrations.Functions`, one `FunctionGroup<T>` per delegate type:

```csharp
Functions =
[
	new FunctionGroup<Action<Player>>
	{
		["Jump"] = playerService.Jump,
		["Duck"] = playerService.Duck,
	},
	new FunctionGroup<Func<CollisionContext, bool>>
	{
		["GameCollisionRule"] = collisionRuleService.IsCollision,
	},
],
```

The compiler checks each function against its group's type. Functions are stored by delegate type and then by name, so a name only has to be unique among functions of the same type. Registering the same name twice for one type stops start-up.

Game code looks functions up through `IFunctionService`:

- `GetFunction<T>(name)` returns the function, or throws. When something else has the name, the message names its type, so a type mismatch is easy to spot.
- `TryGetFunction<T>(name, out function)` returns `false` instead of throwing.

## Named types

A named type is an identifier the game defines and the engine only compares, such as a collision type. Each kind is a sealed record deriving from `NamedType`, which has only a `Name`:

```csharp
public sealed record CollisionType : NamedType;
```

The game declares the values it uses once, as shared instances in a static holder class, and compares against them:

```csharp
public static class CollisionTypes
{
	public static CollisionType SOLID { get; } = new() { Name = "Solid" };
	public static CollisionType WATER { get; } = new() { Name = "Water" };
}

var isWater = CollisionTypes.WATER == collision.OtherArea.CollisionType;
```

Things to know:

- Equality is by value, so a value rebuilt from a saved name equals the shared instance, and named types work as dictionary keys.
- Equality also checks the kind, so a `CollisionType` never equals another kind of named type with the same name.
- Disk models save only the name, and the engine rebuilds the value when it loads. It does not check the name against the game's values, so a misspelled name in a file loads, and then matches nothing.
- Extra data for a value, such as friction for a collision type, goes in a lookup the game keeps, keyed by the value.

## Graphics

Graphics are sub drawables: they are drawn by an owner at the coordinates it gives. Every graphic implements `IAmAGraphic`, which has `Dimensions` (a `SubArea`), `SetDrawDimensions` to resize it, and `ToModel()`.

### Texture regions

A `TextureRegion` is a rectangle of a texture (`TextureBox`) drawn in a display area (`DisplayArea`), in one of three ways (`TextureRegionMode`):

| Type | Draws |
|---|---|
| `Simple` | The region once, at its own size. Its display area is always that size, so resizing it does nothing. |
| `Fill` | The region stretched to fill the display area. |
| `Tile` | The region repeated to fill the display area. |

A tiled region with no size is rejected when it is loaded. A simple region whose model gives another display area is loaded at its texture box size, with a warning, and a composite image with a simple region in a middle row or column, which would have to stretch, is rejected. A tiled region draws only the repeats that overlap `DrawContext.VisibleArea`, so a large tiled background costs only what is on screen.

### Images

Images are graphics drawn from a texture, and implement `IAmAImage`, which adds `TextureName` and `Texture`. They are built from their models by `IImageService`.

- `SimpleImage` draws one texture region.
- `CompositeImage` draws a grid of texture regions as a 9-slice: the corners keep their size and the middle rows and columns stretch to fill the rest. This is the usual way to draw panels and buttons of any size from one small texture. The grid is checked when it is loaded.

### Animations

Every animation derives from `AnimationBase` and steps through a list of images (its frames). Each frame is shown for `FrameDuration` milliseconds, or, when a minimum and maximum duration are given instead, for a random time between them, picked afresh for each frame. A `SimpleAnimation` loops for as long as it is drawn.

Animations follow the game clock rather than counting draws, so drawing one twice in a frame doesn't play it faster, and an animation that wasn't drawn for a while catches up when it is.

A `TriggeredAnimation` rests on its resting frame until `TriggerAnimation()` is called, then plays through its frames once and returns to rest. `ResetTriggeredAnimation()` returns it to rest at once.

Each animation has a model of the same name: `SimpleAnimationModel` and `TriggeredAnimationModel`, both deriving from the abstract `AnimationBaseModel`. `IAnimationService` builds both from their models, with `GetAnimationFromModel<T>` when the caller needs one kind, and rejects models with no frames, a frame index outside the frames, or no usable duration.

### Transformed drawing

Any graphic can be drawn rotated, scaled and flipped around an origin, and tinted, by passing a `DrawTransform`:

```csharp
var transform = DrawTransform.IDENTITY with
{
	Origin = new Vector2(0.5f, 1),
	FlipHorizontally = facingLeft,
	Tint = Color.White * opacity,
};
graphic.Draw(gameTime, drawContext, position, transform);
```

- **Origin** is the point the graphic turns and scales around, and it is drawn at the coordinates. It is a share of the graphic's size: (0, 0) is the top left, (0.5, 0.5) the center and (0.5, 1) the feet. It stays right when the graphic resizes.
- **Rotation** is in radians, clockwise on screen. **Scale** must be above 0 on both axes; the flips mirror.
- **Flips** mirror the graphic within its own bounds, before it is scaled and rotated.
- **Tint** colors the graphic; `Color.White * 0.5f` draws it half see-through.

A composite or tiled image transforms as a whole: each region or repeat is mirrored, scaled and rotated around the image's shared origin. A graphic that is not rotated is still drawn in whole pixels, so only rotation blurs edges, and a tiled image that is transformed draws all its repeats rather than only the visible ones. `Draw` with a color is the same as drawing with `DrawTransform.IDENTITY` and that tint. `DrawTransform.GetBounds` gives the transformed graphic's bounds, for culling.

### Independent graphics

An `IndependentGraphic` is a graphic with its own position and draw layer. It is a drawable, so it can be added straight to a draw service without an owner. Its `Transform` says how it is drawn, with the origin at its position, and it is culled by the transformed bounds. `IIndependentGraphicService` builds it from its model; a model saved without a transform draws with the identity.

## Text

Text is drawn with a sprite font, named by its content name.

Both kinds derive from `GraphicalTextBase`, and their models, `SimpleTextModel` and `WritableTextModel`, from the abstract `GraphicalTextBaseModel`.

- `SimpleText` draws lines of text in a color, with an optional limit on characters per line and on the number of lines. Every line is at least one font height high, so blank lines keep their space.
- `WritableText` is text that can be typed into. While `TextIsBeingEdited` is set and `UpdateText` is called each frame with the control state's keys and typed text, it supports typing, backspace and delete, new lines, moving the cursor with the arrow keys, selecting with shift, and a blinking cursor. Held keys repeat on a timer, at the same rate at any frame rate. The highlight and cursor colors come from the model, with defaults in `TextConstants`.

Typing follows the operating system's text input, so keyboard layouts, Caps Lock and key repeat work. Characters the font can't draw are dropped. When a line is full the text wraps onto the next line, or is refused when there is no room left.

`IGraphicTextService` builds both kinds of text from their models and measures strings and lines in a font. `IWritingService` draws a single string.

## Audio

Sounds play on **tracks** the game defines, such as music, the world and a narrator. The engine names none of them.

### Tracks

A track type is a [named type](#named-types), `AudioTrackType`. The game declares its track types and adds an `AudioTrack` for each one to `IAudioService` at start-up:

```csharp
public static class AudioTracks
{
	public static AudioTrackType MUSIC { get; } = new() { Name = "Music" };
	public static AudioTrackType WORLD { get; } = new() { Name = "World" };
}

audioService.AddTrack(new AudioTrack { Type = AudioTracks.MUSIC, Volume = 1, IsMuted = false, MaxVoices = 1 });
audioService.AddTrack(new AudioTrack { Type = AudioTracks.WORLD, Volume = 1, IsMuted = false, MaxVoices = null });
```

- `Volume` (0 to 1) multiplies the volume of every sound on the track. `SetMasterVolume` multiplies every track.
- `MaxVoices` is how many sounds can play on the track at once, or null for no limit. A sound played on a full track is skipped and logged as a debug message. The sounds already playing always carry on.
- Once a track is added, change it through `SetTrackVolume` and `SetTrackMuted`, which also update the sounds already playing on it. Muted sounds keep playing silently, so they are in step when the track is unmuted.

### Sounds

Sounds implement `IAmASound`, and something that makes a sound implements `IHaveASound`. They are built from their models by `ISoundService`.

| Sound | Is |
|---|---|
| `SimpleSound` | One sound effect, with its track, volume (0 to 1) and pitch (-1 to 1). The only kind with a track. |
| `SoundVariants` | Several simple sounds, one picked at random each time it plays, such as footsteps. Like an animation, it keeps its own `RandomState` as data, seeded by `ISoundService`. |
| `CuedSound` | A sound for each cue, such as jumping or getting hurt. |

`SimpleSound` and `SoundVariants` are sound clips (`IAmASoundClip`): they play without a cue. A cued sound holds only clips, so cued sounds never nest, and its clips can be on different tracks, such as a jump on the world track and a spoken line on the narrator track.

A cue is a named type, `SoundCueType`. A cued sound keeps no current cue, so the sounds for several cues can play at once.

Each kind of sound chooses what to play, and the audio service plays it. `IAmASound.TryGetSoundToPlay(cue, out simpleSound)` gives the simple sound to play for a cue: a simple sound gives itself, sound variants pick one, and a cued sound looks up the cue and lets its clip choose. Clips ignore the cue, and also have `TryGetSoundToPlay(out simpleSound)` with no cue. A game's own sound kind only has to implement these to be played.

Each simple sound checks out its sound effect, with itself as the holder, so the sound effect stays loaded while the sound is alive. A model that can't be built, such as one naming a sound effect that isn't registered, throws when it loads. Sound effects load from the `SoundEffects` folder of each content manager.

### Playing

```csharp
audioService.Play(coin.Sound);
audioService.Play(player.Sound, PlayerCues.JUMP);

var music = audioService.Play(levelMusic, isLooped: true);
audioService.Stop(music);
```

`Play` gives back a `SoundPlayback`, or null when nothing played. A one-shot sound can ignore it, but a looped sound needs it, as only `Stop` ends a loop. Only the engine creates playbacks, and their `Sound` and `Instance` can't be replaced, as the audio service owns the instance. Playing a sound clip with a cue ignores the cue, so any sound can be played with one.

Playing never throws for a sound that can't play. Nothing plays, and the reason is logged as a warning, when:

- the sound chooses nothing, such as a cued sound played without a cue or with a cue it has no sound for,
- the sound's track was never added.

Finished sounds are cleared out when their track next plays a sound, so nothing runs each frame. The engine stops and frees every sound when it is disposed.

## Input

### The control state

Each frame the control service reads the keyboard and mouse into a `ControlState`, and keeps the one before as `PriorControlState`. A control state holds:

- `MousePosition`, `MouseState` and `MouseVerticalScrollDelta`.
- `TypedText`: the text typed since the frame before, as the operating system delivered it.
- `FreshPressedKeys`: keys first pressed this frame.
- `PressedKeys`: keys held this frame, each with how long it has been held, in milliseconds.
- `FreshActionControls` and `ActiveActionControls`: the same for actions.

It has helpers for the common questions: `KeyIsFresh`, `KeyIsActive`, `KeyIsActiveForGivenTime`, `ActionIsFresh`, `ActionIsActive` and `ActionIsActiveForGivenTime`. They don't allocate, so they are safe to call every frame.

The control service fills two control states in turn, so reading input allocates nothing. A state object is refilled two frames after it was current, so keep the values you need later, not the state itself.

### Actions

An action is an `ActionType` triggered by any of a list of keys or mouse buttons, so game code asks "is *Jump* pressed?" rather than "is space pressed?", and controls can change without changing code. `ActionType` is a [named type](#named-types): controls files give the action's name, and game code keeps one shared instance of each action to ask about. Actions are read at start-up from every controls file in the loading instructions (the `ControlContentKind`). A controls file is a JSON array:

```json
[
	{
		"actionName": "Jump",
		"controlKeys": [ "Space" ],
		"controlMouseButtons": []
	},
	{
		"actionName": "Select",
		"controlKeys": [],
		"controlMouseButtons": [ "LeftButton" ]
	}
]
```

Keys are named by MonoGame's `Keys` names (`"Space"`, `"Escape"`, `"W"`), and mouse buttons by the `MouseButton` names (`"LeftButton"`, `"RightButton"`, `"MiddleButton"`, `"XButton1"`, `"XButton2"`). A file that isn't valid JSON, or names a key or button that doesn't exist, stops start-up with a message naming the file.

```csharp
public static class GameActions
{
	public static ActionType JUMP { get; } = new()
	{
		Name = "Jump",
	};
}
```

### Control contexts

A **control context** decides what input does while it is the active one, such as gameplay, a menu, or a text box. It derives from `ControlContext`:

```csharp
public sealed class GameplayControlContext : ControlContext
{
	protected override void Initialize()
	{
		// Runs once, the first time the context is made active.
	}

	public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
	{
		if (true == controlState.ActionIsFresh(GameActions.JUMP))
			this.Jump();

		foreach (var component in this.ControlContextComponents)
			component.ProcessControlState(gameTime, controlState, priorControlState);
	}
}
```

- `IControlService.SetControlContext(context)` makes a context the active one. Its `Initialize` runs the first time it is made active, while the context it replaces is still the active one, so it can remember where to go back to. Making it active again doesn't run `Initialize` a second time.
- A module gives the first context in `ModuleStartup.InitialControlContext`.
- `ControlContextComponents` holds reusable pieces that implement `IAmAControlContextComponent`. The context decides when to call them.

A control context can also move, zoom or rotate the camera. See [Camera](#camera).

## Camera

`ICameraService.Camera` decides which part of the world is drawn and how. Everything in the world draw service is drawn through it.

### The camera

- `Position`: the world coordinates at the **center** of the screen. The camera owns its position, so set `Position.Coordinates` rather than replacing it. It starts at the center of the window, so the world's origin is in the top left corner until the camera moves.
- `Zoom`: 1 draws one world unit as one pixel, 2 as two. It stays between `MinimumZoom` and `MaximumZoom` (0.1 and 10 by default). Setting one limit past the other pushes it along, so the limits never cross.
- `Rotation`: in radians, kept between -π and π. The world appears turned the opposite way.
- `WorldLimits`: an optional rectangle the camera stays inside. When the camera sees more than the limits hold, it centers on them.
- `Viewport`: the size of the screen area drawn to. The camera service keeps it at the window size.

It also has:

- `ScreenToWorld` and `WorldToScreen`, to turn a mouse position into a world position and back.
- `VisibleArea`: the smallest world rectangle holding everything on screen, even when rotated.
- `Transform`: the matrix that turns world coordinates into screen coordinates. Its offset is rounded to whole pixels so point-sampled sprites don't shimmer while the camera moves.
- `MoveByScreenDistance`, `ZoomBy` and `RotateBy`. Moving by a screen distance moves up the screen whatever the rotation and zoom.
- `GetView` and `SetView`, which read and write a `CameraView` (center, zoom and rotation), and `CameraView.Blend` to mix two views.

### Camera tasks

The camera service runs **tasks**. A task implements `IAmACameraTask`: it is started, updated each frame until it reports that it has finished, and stopped. The service has:

- a **base task**, `BaseTask`, which runs whenever nothing is queued, such as following the player, or `null` to leave the camera where it is;
- a **queue**: `Enqueue` adds a task to the end, `Interrupt` clears the queue and queues one task, and `ClearQueue` goes back to the base task. `IsIdle` is `true` when only the base task is running.

Queued tasks run one at a time, in order. Changes take effect on the next update, and a task that finishes hands over to the next in the same frame. A task holds its own progress, so queue a new task each time.

The engine's tasks, in `Engine.Cameras.Models.Tasks`:

| Task | Does |
|---|---|
| `FollowCameraTask` | Keeps a `Target` (anything with a position) at the center of the screen, with an optional `Offset`, such as half the target's size. Never finishes. Allows zooming. |
| `PanCameraTask` | Blends from wherever the camera is to a `Destination` view over `DurationMilliseconds`. |
| `HoldCameraTask` | Leaves the camera where it is for `DurationMilliseconds`, such as a pause between pans. |
| `ReturnCameraTask` | Blends back to where another task would put the camera, usually the base task, over `DurationMilliseconds`. The destination is asked for again every frame, so a moving target is met exactly. Queue it last. |
| `FreeMovementCameraTask` | Leaves the camera to the control context, which can move, zoom and rotate it. Never finishes. |

Pans and returns take an optional `Easing` function, which turns the share of the time passed (0 to 1) into the share of the way travelled (0 to 1). Without one they travel at a steady speed. When a follow task resumes after a cutscene it puts back the zoom and rotation it had, and a free movement task puts back its whole view.

A cutscene is a queue of tasks:

```csharp
var followTask = new FollowCameraTask { Target = player };

cameraService.BaseTask = followTask;
cameraService.Enqueue(new PanCameraTask { Destination = doorView, DurationMilliseconds = 1000, Easing = t => t * t * (3 - (2 * t)) });
cameraService.Enqueue(new HoldCameraTask { DurationMilliseconds = 2000 });
cameraService.Enqueue(new ReturnCameraTask { Destination = followTask, DurationMilliseconds = 1000 });
```

A task that knows where it would put the camera implements `IHaveACameraDestination`, so a return can aim for it. `FollowCameraTask` does.

### Moving the camera from input

Each task lists in `AllowedControls` which `CameraControl` changes (`Move`, `Zoom`, `Rotate`) the active control context may make while it runs. After the task updates, the camera service asks the control context for each allowed change, but only if the context implements the matching interface:

- `ICanMoveTheCamera.GetCameraMovement` returns a distance on the screen in pixels.
- `ICanZoomTheCamera.GetCameraZoomFactor` returns a factor to multiply the zoom by (1 changes nothing).
- `ICanRotateTheCamera.GetCameraRotationChange` returns an angle in radians.

Once the task and the control context have changed the camera, it is moved back inside its world limits, every frame.

## Positions, areas and collisions

### Positions

A `Position` holds world `Coordinates` (a `Vector2`), with `X`, `Y` and `Point` (cut to whole pixels). Anything with a position implements `IHavePosition`. Positions are objects, so several things can share one and move together.

### Areas

An area is a size at a position, and implements `IAmAArea`: `Width`, `Height`, `Size`, `Bounds` and `Contains(coordinate)`. Edges are half-open, like MonoGame's `Rectangle`: the left and top edges are inside and the right and bottom edges are not, so areas side by side never both contain a point.

| Area | Is |
|---|---|
| `SimpleArea` | A rectangle with its top left corner at its position. |
| `OffsetArea` | A rectangle at an offset from its position, so it can share a position with other areas. |
| `AreaCollection` | Several sub areas, each at its own offset from the collection's position. Its bounds are exactly the box around them. |

A **sub area** has a size but no position of its own, and is placed at coordinates its owner gives: `SubArea` sits exactly there, and `OffsetSubArea` sits at an offset from them. Graphics use a sub area for their dimensions.

`IAreaService` builds areas and sub areas from their models. An area can be given its owner's position when it is built, so the two stay tied together.

Areas are only geometry and are not drawn. To see one, wrap it in an `AreaOutline`, which has a draw layer and a color, and add it to a draw service, or to a debug runtime to show it only in debug mode.

### Collisions

A thing that collides implements `IHaveCollision`: it has a position and a `CollisionArea`. A collision area has **no position of its own** and is placed at its owner's position, so it always moves with its owner, and one collision area can be shared by many owners, such as every enemy of the same kind.

| Collision area | Is |
|---|---|
| `SimpleCollisionArea` | A rectangle at the owner's position. |
| `OffsetCollisionArea` | A rectangle at an offset from the owner's position, such as a box at the feet of a character. |
| `CollisionAreaCollection` | Several simple collision areas, each with its own shape and collision type. |

Each simple collision area has a **collision type**, a `CollisionType`, which is a [named type](#named-types). The game declares its collision types, such as "solid", "water" or "hurts the player", and its rule compares against them. The engine only saves and loads the name.

Collisions are found in two passes:

1. The engine checks whether two simple collision areas, each placed at its owner's position, overlap.
2. It asks the **collision rule** whether the overlap counts. The rule is a `Func<CollisionContext, bool>` that a module registers among its functions, under the name in `EngineSettings.CollisionRuleName`. Without a rule, every overlap counts. A named rule that isn't registered, or has the wrong type, stops start-up.

```csharp
var collisions = new List<CollisionContext>();

collisionService.GetCollisions(player, nearbyThings, collisions);

foreach (var collision in collisions)
	this.React(collision);
```

`GetCollisions` checks the subject against every other owner it is given and adds a `CollisionContext` to the results for each collision. Each context gives, for both sides, the owner, the simple collision area that overlapped (with its collision type and size), and where that area was in the world. It also describes the overlap, so a game can resolve it its own way:

- `IntersectionCoordinate`, `IntersectionWidth` and `IntersectionHeight` are the box where the two areas overlap; its width and height are how deep they overlap on each axis.
- `Separation` is the shortest move that takes the subject out of the other area: along whichever axis they overlap less, away from the other's center. A player 6 pixels into a wall on its right gets (-6, 0). It is only a suggestion, and the rule sees it too.

```csharp
foreach (var collision in collisions)
	if (collision.OtherArea.CollisionType == CollisionTypes.SOLID)
		player.Position.Coordinates += collision.Separation;
```

A top-down game usually moves on one axis at a time, resolving after each, so the player slides along walls; a platformer lands on floors and lets the player jump through one-way platforms. Those rules stay with the game.

Things to know:

- The engine does no searching: every owner passed is checked, so pass only those near the subject.
- An owner is never checked against itself, so the subject can be in the list of others.
- The results are not cleared, so collisions from several calls can be gathered in one list, and the list can be reused each frame. Checks allocate nothing.
- The engine only reports and describes collisions. It never moves anything: whether and how to push things apart is up to the game.

Collision areas are sub drawables and debug sub drawables, so an owner can draw their outlines every frame or only in debug mode.

## Debugging

The debug key turns **debug mode** on and off. While it is on, the engine shows a frames-per-second and an updates-per-second counter in the debug font, and runs the debug runtimes. `IDebugService.IsDebugMode` says whether it is on, and `SetDebugMode(isDebugMode)` turns it on or off from code. It starts as `EngineSettings.StartInDebugMode`.

`IDebugService` holds three debug runtimes:

- `DebugDrawRuntime` draws in the world, through the camera.
- `DebugOverlaidDrawRuntime` draws on the screen, above the world.
- `DebugUpdateRuntime` updates.

Anything can opt in through `IAmDebugDrawable` (`DrawDebug`) or `IAmDebugUpdateable` (`UpdateDebug`) and be added to a runtime. It then runs only in debug mode, without checking debug mode itself. Things can be added or removed at any time, and stay in the runtimes while debug mode is off. `IAmDebugSubDrawable` is the same for parts drawn by their owner, such as sub areas.

`SetPerformanceRateCounterEnabled(false)` hides the counters. `DrawableRectangle` is a ready-made drawable and debug drawable for marking a rectangle.

## Logging

`ILoggingService.Log(level, source, message)` records something worth knowing. The level is a `LogLevel` (`Trace`, `Debug`, `Info`, `Warn`, `Error`), messages below `EngineSettings.MinimumLogLevel` are skipped, and the source is the name of the class logging.

Every message goes to the debugger. When `EngineSettings.LogDirectory` is set, it also goes to a file for the run, named after the start time and process id (such as `game-20261215-104201-123-4567.log`), so two copies of the game never share a file. Only the newest five files are kept, and the open file can be read while the game runs.

`Log` never waits on the disk and never throws, so it is safe to call from game code. Lines go through a bounded queue to a background writer. If messages come faster than they can be written, the extra ones are dropped and the number dropped is logged. The engine writes out the queue when it is disposed, and when the game crashes it logs the exception first.

`LogAsError(source, exception)` logs an exception's message as an error and gives the exception back to throw, so the reason is in the log even when something catches it:

```csharp
throw this._loggingService.LogAsError(nameof(PlayerService), new ArgumentException("The player has no graphic."));
```

## Other services and helpers

- **`IRandomService.GetRandomInt(lower, upper)`** gives a random number between the bounds, both included, across the whole `int` range. **`GetRandomState()`** gives a starting state for something that keeps its own randomness as data, as animations and sound variants do.
- **`IJsonService`** finds JSON files in content folders, rooted at the program's folder: `GetJsonFilePath` (optionally creating the folder), `GetJsonFileStream`, `GetJsonFileNames` and `IsValidFileName`. The first two throw an `ArgumentException` for a file name `IsValidFileName` refuses, so a path never reaches outside its folder.
- **`GameServiceContainerExtensions.GetRequiredService<T>()`** looks up a service and throws, naming it, when it is missing.
- **`RectangleExtensions.GetEdgeRectangles(thickness)`** gives the four edges of a rectangle, for drawing outlines.
- **`RectangleJsonConverter`** saves MonoGame rectangles in JSON, and **`KeysArrayJsonConverter`** saves arrays of MonoGame keys by name.
- **`NamedEnumJsonConverter<TEnum>`** saves an enum by name and reads only exact names, for values written by hand, such as `MouseButton`. Unlike `JsonStringEnumConverter`, it refuses numbers and names joined by commas.

## Not yet supported

- **Songs and positional audio.** Songs have an asset type but no provider and nothing plays them; music is played as sound effects. Sounds don't pan or fade with their position on screen yet.
- **Gamepads.** Input is keyboard and mouse; a gamepad can only quit the game.
- **Other collision shapes.** Collision areas are axis-aligned rectangles.
- **Automatic culling.** Culling is opt-in: the world draw still visits every drawable added, and a drawable that doesn't check `DrawContext.IsVisible` is drawn every frame.
