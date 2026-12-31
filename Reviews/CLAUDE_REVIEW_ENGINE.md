# Claude Review: Engine

`Engine` is the core of the game: start-up and modules, assets, disk models, the update and draw loop, graphics and text, input and text editing, the camera, areas and collisions, and debugging and logging. This review covers `src/Engine` and its tests in `src/Tests/Mocks/EngineTests` and `src/Tests/Integration/EngineIntegrationTests`.

**Basis:** a full read of every source folder (code read in full; type summaries and every contract member's docs checked one by one, other XML docs by search and sampling), with the debugging, function registration, model-building, draw manager, asset, loading instruction and area code read again in its current form, a full solution build, and the full test run with coverage. The tests were read only for structure and duplication. The engine was run in a window by the integration tests and the frame scenario, on the development machine only; the game itself was not played.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings as errors and nullable reference types on |
| Tests | 824 unit tests passed; 20 integration tests passed and 1 skipped (the opt-in frame scenario); 0 failed |
| Coverage | 87.9% of lines and 87.8% of branches from the unit tests; the integration tests are measured on their own (see Testing) |
| Size | 13,435 lines of C# in 214 files, plus 11,784 lines of unit tests in 120 files and 1,677 lines of integration tests in 20 files |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 9.75 / 10 |
| Code quality and consistency | 10 / 10 |
| Correctness and robustness | 9.5 / 10 |
| Testing | 10 / 10 |
| Documentation | 10 / 10 |
| Performance | 8.75 / 10 |
| Build, tooling and repository | 10 / 10 |
| Features | 7.5 / 10 |
| **Overall (average)** | **9.44 / 10** |

---

## 1. Architecture and design: 9.75 / 10

**Positives**
- The engine depends on nothing else in the solution. A game plugs in one `IEngineModule` per layer, and container lookups happen only in composition roots (`ServiceInitializer`, `ModelMapper`, `AssetRegistrationMapper`).
- Start-up runs in clear phases (configure, register, load content, post-load, start modules). `ServiceLifecycleOrder` reads each service's constructor and runs a service before the services it depends on, so the order in the registration list can't cause a phase bug.
- `RunTimeCollection` is the one place that keeps things by layer or order. It handles adds, removes and layer changes during a visit, and the update manager, both draw managers and the debug runtimes all use it.
- `RuntimeDrawManager` holds the shared drawing code. `RuntimeWorldDrawManager` and `RuntimeOverlaidDrawManager` only supply their transform.
- Collision detection loops over `IAmACollisionArea.SimpleCollisionAreas`, so any collision area made of rectangles works. One project rule (a named `Func<CollisionContext, bool>`) decides which overlaps count, and collision types are opaque to the engine.
- Assets load on first use, holders are tracked weakly, scopes keep assets alive across a level, and a game can add asset types through providers.
- Model processors are typed (`ModelProcessor.For<TModel, TResult>`) and duplicates fail at start-up. Module functions are registered in typed `FunctionGroup<T>` blocks, so the compiler checks each function against its group's delegate type.
- Asset types (`IAmAAsset`) and content kinds (`IAmAContentKind`) are interfaces, and each type or kind is its own class. `AssetRegistration`, like `ModelProcessor`, is one sealed class built only through a typed `For<TAsset>`, so a provider can only be registered with its own asset type. Loading instructions hold plain linkages and are read through a typed `GetContentNamesForContentManager<TContentKind>`, so the engine's start-up contract names only the content it loads.
- Each content kind names its folder once (`IAmAContentKind.ContentFolder`), and content providers and the controls reader take the folder from the kind.
- Areas are only geometry. Drawing one goes through an `AreaOutline` that holds the draw layer and color, the way collision areas leave drawing to their owner.
- The debug runtimes are in the draw and update loops only while the debug flag is on, so anything added to them shows only in debug mode.

**Negatives**
- `Animation` holds an `IRandomService` as a required property, so building an animation by hand needs a service.
- Some disk models hold logic that duplicates the live types: `CompositeImageModel.SetDrawDimensions` repeats `CompositeImage.SetDrawDimensions`, and `CompositeImageModel.GetDimensions` measures differently (largest row) from `CompositeImage.Dimensions` (first row and column).

**Improve**
- Pass the random service to `Animation` where it is used, so an animation can be built from data alone.
- Keep disk models to data, and measure and size composite images in one place.

## 2. Code quality and consistency: 10 / 10

**Positives**
- The code follows the style guide closely: injected field blocks, `this.` everywhere, constant-left comparisons, `<inheritdoc />` on implementations, and calls resolved into locals before returns.
- Files are named after their types, folders follow the `Feature/Kind` rule, and public constants use `UPPER_SNAKE_CASE`.
- Shared geometry lives in `AreaGeometry`, and areas, sub areas and collision areas all use it.
- Classes are small and single-purpose. The text editor is split into movement, deletion, insertion and wrapping steps.
- Text defaults (highlight and cursor colors, cursor width, blink time) are in `TextConstants`, and models can override the colors.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 3. Correctness and robustness: 9.5 / 10

**Positives**
- Start-up fails early and clearly for missing loading instructions, a missing or mistyped collision rule, duplicate processors, colliding disk model names and bad controls files.
- Animations, composite images and tiled texture regions are checked when built from their models, so bad data fails at load, not during play.
- `RunTimeCollection` stays consistent when the visited action throws, and records each model's key so it can always be removed.
- The camera's zoom limits can't cross, and its task queue caps how many tasks finish in one frame.
- Logging never blocks the game: lines go through a bounded queue to a background writer, dropped lines are counted, and the log is flushed on crash and on exit.
- `ModelSerializer.Serialize` writes to a temporary file and moves it over the old one, so a failed save doesn't corrupt the old file.
- Text editing holds up at its limits: typing into a full line that ends in spaces wraps or is refused cleanly, and over-long soft-wrapped lines from a model are rewrapped instead of throwing.
- Area and collision services say which model was given and which type was asked for when they can't build an area.
- A model that can't be built always throws, including a missing texture or font, and the reason is logged as an error first through `ILoggingService.LogAsError`, so it is in the log even when something catches the exception.
- Every cut to whole pixels goes through `VectorExtensions.ToPixelPoint` and `ToPixelRectangle`, which round down, so negative coordinates land on the right pixel. `ToPixelRectangle` rounds each edge rather than the size, so areas that touch still touch once cut.
- The engine disposes the drawing service's sprite batch and pixel texture on exit, before the graphics device goes.

**Negatives**
- `IAmAAsset.Name` has a public setter, as an interface can't limit it to the engine, so any code can rename a loaded asset. Only its documentation says not to.

**Improve**
- Let only the engine set an asset's name, for example by having the asset service set it when the asset loads.

## 4. Testing: 10 / 10

**Positives**
- 824 unit tests, all passing, covering 87.9% of lines and 87.8% of branches.
- `EngineIntegrationTests` runs the real engine once, with a real window and graphics device, on a thread of its own. Its tests check the whole start-up sequence against a recording module, and check real drawing by rendering offscreen and reading the pixels back: filled rectangles, a stretched image staying sharp, the world draw going through the camera, composite images keeping their corners at several sizes, debug mode drawing and updating only while its flag is on, the FPS and TPS counters, and text: glyphs placed one after another, lines placed one under another, and the cursor of text being edited. A font built in code, with every glyph a solid block, makes text checkable pixel by pixel. Other tests steer the camera through the free movement task with a test control context. Each drawing test saves a screenshot. On their own they cover `ServiceInitializer` at 97%, `DebugService` at 97%, `WritingService` and the counters at 100%, `Engine` at 87%, `DrawingService` at 90%, `CompositeImage` at 85%, `FreeMovementCameraTask` at 75% and the debug runtimes at 74%.
- They run in CI on Mesa's llvmpipe, a software OpenGL driver the workflow installs, as the runner has no graphics card. CI sets `ENGINE_REQUIRE_GRAPHICS_DEVICE`, so if that ever breaks they fail there rather than quietly skipping; on other machines with no graphics device they skip.
- `RunTimeCollection`, collisions, the camera and its tasks, input state, text editing (including full lines, trailing spaces and over-long loaded lines), assets, functions, start-up order and logging have focused tests, including changes during a visit and failure paths.
- The shared draw manager code is tested once through a small test subclass, and each draw manager's tests cover only its transform.
- Tests that need a `Game` share one through a fixture, so they stay fast.
- Test helper types each have their own file, and shared ones (`FakeAsset`, `FakeProvider`, `TestTarget`) are written once.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 5. Documentation: 10 / 10

**Positives**
- Every member has XML docs, checked by the compiler.
- Every type summary says what the type is for, not just its name. Services that overlap say how they differ (`IGraphicService` builds any graphic through its processor, `IImageService` only images, each holding its own texture), and models say what they stand for and how they're used (`Position` is an object so owners and areas can share it, `TextLine` records whether it ended at enter or a wrap).
- The important types explain why: `RunTimeCollection`, `ServiceLifecycleOrder`, `ICollisionService`, `IHaveDrawables`, `IDebugService`, `CameraManager` and `LoggingService`.
- Every contract member says what its result means and when it fails, where the name doesn't already say it. For example, `IGameStateService` says when a flag change returns false and calls no subscriber; `IRuntimeDrawService` says adding twice does nothing and changes during a draw are safe; `IAmDrawable.DrawLayer` warns that setting it doesn't move an added drawable; and `IModelProcessingService.TryInvokeModel<TResult>` says a processor that builds the wrong type still ran.
- Inline comments explain non-obvious choices, such as the forward-slash content paths, the whole-pixel camera offset and indexed loops that avoid allocations.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 6. Performance: 8.75 / 10

**Positives**
- Frames are measured. The frame scenario in `EngineIntegrationTests` runs real frames in a Release build and writes a report. On the development machine, with a 320×180 window and vsync off, an empty scene takes about 0.23 ms a frame and allocates about 820 bytes, and neither it nor a 10,000 tile scene ran the garbage collector once in 600 frames.
- World drawing is culled. The world draw manager puts the camera's visible area on `DrawContext` once per draw, and independent graphics, area outlines and drawable rectangles skip themselves when off screen. With 10,000 tiles and 60 on screen, the world draw fell from about 0.37 ms to about 0.12–0.24 ms; what is left is visiting the drawables.
- Collision checks, key reads and control state queries allocate nothing per frame (indexed loops, a reused key buffer).
- `CompositeImage.Dimensions` is worked out when the image's regions are set or resized, so culling reads it for free.
- Assets unload once nothing uses them, and holder lists prune themselves.

**Negatives**
- Culling still visits every drawable to check it, so a level with far more drawables than 10,000 would pay for that. A spatial index would fix it, but isn't worth it at the sizes measured.
- Each frame builds a new `ControlState` and four lists, and every `ForEachActive` call in the runtime managers and debug runtimes allocates a closure. Measured, this is under 1 KB a frame, too little to trigger garbage collection in 600 frames.
- `AreaCollection.Width`, `Height`, `TopLeft` and `Bounds` each loop over the sub areas on every read.
- `Camera.Transform` and `Camera.VisibleArea` recompute the matrix on every read; the draw manager reads each once per draw.
- `CameraManager.ApplyControls` calls LINQ `Contains` on an `IReadOnlyList` every frame, and `RectangleExtensions.GetEdgeRectangles` is an iterator that allocates for every outline drawn.
- Collisions have no broad phase (by design, as callers pass only nearby owners).

**Improve**
- The per-frame allocations and the uncached reads are small by measurement, so they can wait until a scenario shows them.

## 7. Build, tooling and repository: 10 / 10

**Positives**
- Builds with no warnings, with warnings as errors and nullable reference types on, and `.editorconfig` enforces much of the style guide in the build.
- GitHub Actions builds, checks formatting with `dotnet format --verify-no-changes`, and tests every push and pull request. The suite runs once: the tests that need a game share one through `GameFixture`, and it passed 20 runs in a row.
- Package versions are pinned in one place, with one shared tool manifest.
- The code is under the MIT License, in `LICENSE` at the repository root.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 8. Features: 7.5 / 10

**Positives**
- Broad for its size: modules, assets, saving, layered drawing, images, animations, text editing, input actions, a camera with tasks, collision detection, and debugging and logging all work together.
- The features share one design: everything saveable has a disk model, everything drawn goes through the draw services by layer, and everything updated goes through the update service.
- What a game needs first (start-up, assets, the loop, the camera) is the strongest part.

**Negatives**
- Audio can't play at all, though its assets load.
- Drawing can't rotate, scale or flip, which a top-down game needs for characters that face different ways.
- Input is keyboard and mouse only, and collisions are found but nothing helps resolve them.

**Improve**
- Add audio playback and transformed drawing, as those are the gaps a game would hit soonest. Gamepad actions and collision overlap depth come next.

### Start-up and modules: 9.5 / 10

A game adds one module per layer. Each supplies its services, its registrations (processors, asset types, functions, disk model assemblies), its start-up models and a control context, and the engine runs the phases in layer order.

**Positives**
- Program set-up is a short list of modules, and the order rules are enforced, not just documented.
- Settings (window, quit and debug keys, background color, log folder and level, collision rule) are in one `EngineSettings`.
- Loading instructions are a set of content managers and plain linkages (content manager, folder, name). A game adds a kind of content by adding a class that implements `IAmAContentKind`.

**Negatives**
- When more than one module supplies a start-up control context, the last one silently wins.
- A linkage's `ContentFolder` is a plain string, so a linkage written by hand with a mistyped folder is silently never read.

**Improve**
- Log a warning when a later module replaces an earlier module's control context.

### Assets: 8.5 / 10

Textures, fonts, sounds and songs are registered by name and loaded on first use. They unload on a sweep once no holder or scope keeps them.

**Positives**
- Weak holders mean nothing has to remember to release an asset, and scopes keep assets alive across a level.
- A game can add its own asset types and providers, and conflicting names are reported.
- Asset types implement `IAmAAsset`, and a registration keeps its asset type, so a provider can't be registered under the wrong type.

**Negatives**
- Sound and song assets have no content provider and nothing that uses them.
- Loading is synchronous, so a large first use stalls the frame. Sweeping is manual (`Sweep`, `CollectAndSweep`), so nothing unloads unless the game asks.
- `FontService` checks out every font at load and never lets go, so fonts never unload.

**Improve**
- Add providers for sounds and songs alongside audio playback.

### Disk models and serialization: 8 / 10

Everything saveable has a disk model, and typed processors turn models into live objects. Disk model types are found by assembly and saved with a type name, and name clashes fail at start-up.

**Positives**
- Processors are typed and unique, and a mismatch names the model and the expected type.
- Live objects save themselves through `ToModel()`, and saves are written safely through a temporary file.

**Negatives**
- Processors match the exact model type only, so a subclass of a model needs its own processor.
- Controls files store keys and mouse buttons as numbers, so they are hard to read and edit by hand.

**Improve**
- Fall back to the nearest base type's processor when there is no exact match.
- Save keys and mouse buttons by name.

### Updating and drawing: 9 / 10

Updateables run by update order and drawables by draw layer, in a world pass through the camera and an overlay pass on the screen above it. Drawable groups let each part of something sit on its own layer.

**Positives**
- Adds, removes and layer changes are safe at any time, including during an update or draw.
- Drawable groups let multi-layer things interleave with other drawables.
- The world draw gives drawables the camera's visible area through `DrawContext`, and the engine's drawables skip themselves when off screen. A drawable made of many parts, such as a tile map layer, can skip just the parts that are off screen.

**Negatives**
- Culling is opt-in: a drawable that doesn't check `DrawContext.IsVisible` is still drawn every frame.

**Improve**
- Nothing needed now; add the check to new drawables that can be off screen.

### Images and animations: 7 / 10

Images draw a texture region simply, tiled, stretched, or as a 9-slice composite that stretches only its middle. Animations step through images by the game clock, with fixed or random frame durations, and triggered animations play on demand.

**Positives**
- Animations follow the game clock, so drawing twice doesn't play them faster and a hidden animation catches up.
- Composite images resize cleanly, and bad image and animation models fail at load.

**Negatives**
- Nothing can be drawn rotated, scaled or flipped: `IDrawingService.Draw` takes only a position, source rectangle and color.
- Animations have no events (such as "finished") for game code to react to.
- `IndependentGraphic` always draws in white, so it can't be tinted or faded.

**Improve**
- Add rotation, scale, origin and flip to drawing, then to images.

### Text: 7.5 / 10

Simple text and writable text draw with a named font. Writable text supports typing, a blinking cursor, selection, line limits and wrapping.

**Positives**
- Typing follows the operating system's text input, so keyboard layouts and key repeat work, and characters the font lacks are dropped.
- The editor is split into small steps that are tested one by one, including at the line limits.
- Blank lines keep their height, the cursor is as tall as a line of the font, the highlight sits under the text, and the highlight and cursor colors come from the model.

**Negatives**
- Line limits count characters, not width, so wide characters in a proportional font can overflow their space.
- There is no word wrapping; a line breaks at the character limit, even mid-word.

**Improve**
- Measure line limits by width, and wrap at word boundaries.

### Input: 6.5 / 10

Keyboard and mouse state is read once per frame into a `ControlState`, with how long each key and action has been held. Named actions map keys and mouse buttons and are loaded from JSON. Control contexts receive the state each frame.

**Positives**
- Fresh and held keys and actions, held times, scroll and typed text are all in one place each frame.
- Actions are data, so controls can change without code.

**Negatives**
- Gamepads can only quit the game; actions can't use gamepad buttons or sticks.
- Actions can't be rebound while the game runs.

**Improve**
- Add gamepad buttons and sticks to actions.

### Camera: 9 / 10

The camera moves, zooms and rotates, stays inside optional world limits, and runs tasks: follow, pan, hold, return and free movement. Control contexts can move, zoom or turn it when the running task allows.

**Positives**
- Screen and world coordinates convert both ways, and `VisibleArea` gives what is on screen, even when rotated.
- Tasks queue, interrupt and hand over in the same frame, and pans and returns take an easing function.
- The zoom always stays within its limits, including when a limit changes.

**Negatives**
- No camera shake, and no smoothing beyond what the tasks do.

**Improve**
- Add a shake task.

### Areas and collisions: 7.5 / 10

Areas, sub areas and collision areas are rectangles, alone or in collections, with half-open edges. Collision detection finds overlaps between owners' collision areas and asks one project rule which ones count.

**Positives**
- Collision areas have no position of their own, so they move with their owner and can be shared.
- Collision checks allocate nothing, and results go into a list the caller reuses.
- Area collection bounds are exactly the box around their sub areas, so they agree with `Contains`.
- Areas are drawn through an `AreaOutline`, so areas that are never drawn carry no draw state.

**Negatives**
- Only axis-aligned rectangles; no circles or other shapes.
- Collisions are found but not resolved; pushing things apart is left to the game.

**Improve**
- Add a helper that gives the overlap depth of a collision, which resolution needs.

### Debugging and logging: 8 / 10

A debug key toggles a debug flag, which shows FPS and TPS counters. While the flag is on, debug runtimes in the world and the overlay draw and update anything that opts in. Logging writes to the debugger and to a file per run, keeping the last five.

**Positives**
- Logging never stalls the game and survives a crash.
- Anything can opt into debug drawing or updating through small interfaces, and it shows only in debug mode without checking the flag itself.

**Negatives**
- There is no on-screen log or console.

**Improve**
- Show recent warnings and errors on screen in debug mode.

### Audio: 2 / 10

Sound effect and song asset types can be registered, but no content provider loads them by default and nothing can play them.

**Positives**
- The asset types fit the same load and unload system as everything else.

**Negatives**
- No way to play, stop or set the volume of a sound or song.

**Improve**
- Add a small audio service that plays sound effects and songs by name, with content providers for both.

---

## Work list

**Features**
- Audio playback for sound effects and songs
- Rotation, scale, origin and flip when drawing
- Gamepad buttons and sticks for actions
- Overlap depth for collisions
- Animation events
- Text line limits by width, and word wrapping

Only features are left. Audio and transformed drawing would add the most to Features.

## History

- 2026-12-30: The integration tests got a font built in code, which is also the debug font, and now cover the FPS and TPS counters, writing text, text measuring, multi-line text and the editing cursor. 9.44 / 10.
- 2026-12-30: `CompositeImage.Dimensions` cached; integration tests added for debug mode, composite images at several sizes and the free movement camera task; CI now fails, rather than skips, the integration tests when no graphics device can be created. 9.41 / 10.
- 2026-12-30: The integration tests run in CI on Mesa's llvmpipe software OpenGL (5 passed, the opt-in frame scenario skipped). 9.34 / 10.
- 2026-12-30: World drawing culled against the camera's visible area through `DrawContext`, which halved the world draw for 10,000 tiles in a Release build. The frame scenario is now run in Release, as Debug times pointed the wrong way, and the earlier Debug numbers were replaced. Test projects moved to `src/Tests/Mocks` and `src/Tests/Integration`. 9.34 / 10.
- 2026-12-30: Added `EngineIntegrationTests`, which runs the real engine with a graphics device: start-up and drawing tests with screenshots, and an opt-in frame scenario whose first report measured frame times and allocations. 9.21 / 10.
- 2026-12-30: Every contract member checked one by one; the ones that only restated their names now say what they return, when they fail and what they change, and wrong docs on `IAmAImage`, `IIndependentGraphicService` and `IHaveATextHighlightingState` were fixed. 9.02 / 10.
- 2026-12-30: Added the MIT License. 8.96 / 10.
- 2026-12-30: `IGameStateService` and `IJsonService` members say what they return and when they fail, which corrected a wrong return doc on `CreateGameStateFlag`; removed the unused `IAmDebugSubUpdateable`. 8.83 / 10.
- 2026-12-30: CI checks formatting and runs the suite once; the test host crash was already fixed by the shared `GameFixture`, and the suite passed 20 runs in a row. `.editorconfig` now asks for final newlines, as the code has them. 8.77 / 10.
- 2026-12-30: Type summaries that restated the name rewritten to say what the type is for; found `IAmDebugSubUpdateable` unused. 8.58 / 10.
- 2026-12-30: Pixel cuts round down through `VectorExtensions`, and the drawing service's sprite batch and pixel are disposed on exit. 8.46 / 10.
- 2026-12-30: Removed the unused `ExitToNextControlContextComponent`; corrected the Features heading and overall average to match their parts. 8.4 / 10.
- 2026-12-30: Partial review of typed content kinds and asset types through interfaces, single-class asset registrations, the unused interfaces removed, and areas made pure geometry with tight collection bounds and `AreaOutline`. 8.33 / 10.
- 2026-12-30: Partial review of the removal of the unused pre-render pipeline and `ShaderAsset`, with the screen clear moved into `Engine.Draw`. 8.29 / 10.
- 2026-12-30: Partial review of the debug runtimes following the debug flag, one throw-and-log policy for models that can't be built, and typed function groups for module registrations. 8.29 / 10.
- 2026-12-30: Small fixes: `GetRandomInt` overflow, style fixes in `RectangleJsonConverter`, `CompositeImageModel` and `WritingService`, and nested test helper types moved to their own files. 8.22 / 10.
- 2026-12-30: Small fixes: text insertion at full lines, blank-line height, over-long soft lines, pre-render list changes while drawing, debug toggle timing, zoom re-clamping, file and constant naming, text cursor and highlight, area build errors, and shared draw manager tests. 8.1 / 10.
- 2026-12-30: Fresh review. 7.89 / 10.
- 2026-12-30: Fresh review under the new review rules. 8.28 / 10.
- 2026-12-30: Collision areas expose their simple parts and the service loops over them; area geometry shared through `AreaGeometry`. 8.3 / 10.
- 2026-12-30: The two draw managers and the two debug draw runtimes share one implementation. 8.25 / 10.
- 2026-12-29: Small fixes: moved-during-visit bug in `RunTimeCollection`, zero-size tiled regions rejected at load, crossed zoom limits, `IAmAArea.Bounds` made abstract, and doc and naming fixes. 8.2 / 10.
- 2026-12-14 to 2026-12-21: First review (6.6 / 10) and several passes, which added the camera, collisions, logging, typed model processors, asset holders, CI and the README, and fixed every bug they found. 8.1 / 10 at the end.
