# Claude Review: Engine

`Engine` is the core of the game: start-up and modules, assets, disk models, the update and draw loop, graphics and text, input and text editing, the camera, areas and collisions, and debugging and logging. This review covers `src/Engine` and its tests in `src/EngineTests`.

**Basis:** a full read of every source folder (code read in full, XML docs checked by search and sampling), a full solution build, the full test run with coverage, and one throwaway test that confirmed the text insertion bug below and was then deleted. The tests were read only for structure and duplication. Nothing was run in a window.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings as errors and nullable reference types on |
| Tests | 778 passed, 0 skipped, 0 failed |
| Coverage | 86.8% of lines, 85.9% of branches |
| Size | 13,382 lines of C# in 219 files, plus 11,051 lines of tests in 74 files |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 9 / 10 |
| Code quality and consistency | 8.5 / 10 |
| Correctness and robustness | 8.5 / 10 |
| Testing | 8.5 / 10 |
| Documentation | 7.5 / 10 |
| Performance | 6.5 / 10 |
| Build, tooling and repository | 7.5 / 10 |
| Features | 7.14 / 10 |
| **Overall (average)** | **7.89 / 10** |

---

## 1. Architecture and design: 9 / 10

**Positives**
- The engine depends on nothing else in the solution. A game plugs in one `IEngineModule` per layer, and container lookups happen only in composition roots (`ServiceInitializer`, `ModelMapper`, `AssetRegistrationMapper`).
- Start-up runs in clear phases (configure, register, load content, post-load, start modules). `ServiceLifecycleOrder` reads each service's constructor and runs a service before the services it depends on, so the order in the registration list can't cause a phase bug.
- `RunTimeCollection` is the one place that keeps things by layer or order. It handles adds, removes and layer changes during a visit, and the update manager, both draw managers and the debug runtimes all use it.
- `RuntimeDrawManager` holds the shared drawing code. `RuntimeWorldDrawManager` and `RuntimeOverlaidDrawManager` only supply their transform and pre-render list.
- Collision detection loops over `IAmACollisionArea.SimpleCollisionAreas`, so any collision area made of rectangles works. One project rule (a named `Func<CollisionContext, bool>`) decides which overlaps count, and collision types are opaque to the engine.
- Assets load on first use, holders are tracked weakly, scopes keep assets alive across a level, and a game can add asset types through providers.
- Model processors are typed (`ModelProcessor.For<TModel, TResult>`) and duplicates fail at start-up.

**Negatives**
- `LoadingInstructions.TilesetLinkages` and `ILoadingInstructionsService.GetTileSetNamesForContentManager` are part of the engine's start-up contract, but nothing in the engine reads them. Tile sets are a game concept, and every game must fill in a tile set list to start the engine.
- Several public types have no use in the engine and no tests: `IAmSubPreRenderable`, `IAmSubUpdateable`, `IHaveAnImage`, `IHaveAnAnimation`, `IHaveGraphicText`, `IHaveArea` and `ExitToNextControlContextComponent`. Nothing implements `IAmPreRenderable` or uses `ShaderAsset` either, so the pre-render pipeline has nothing to show it works.
- The debug runtimes in `DebugService` are always registered and always draw and update, whatever the debug flag says. The flag only shows and hides the FPS and TPS counters, so every caller that adds debug drawables has to check the flag itself.
- Areas carry draw state (`DrawLayer`, `OutlineColor`) on the same objects used for hit testing.
- `Animation` holds an `IRandomService` as a required property, so building an animation by hand needs a service.
- Some disk models hold logic that duplicates the live types: `CompositeImageModel.SetDrawDimensions` repeats `CompositeImage.SetDrawDimensions`, and `CompositeImageModel.GetDimensions` measures differently (largest row) from `CompositeImage.Dimensions` (first row and column).
- Module functions are registered as plain `Delegate`s and only checked when looked up.

**Improve**
- Take tile set linkages out of the engine's loading instructions.
- Remove the unused interfaces and `ExitToNextControlContextComponent`, or give each a use and a test. Decide the same for the pre-render pipeline and `ShaderAsset`.
- Gate the debug runtimes on the debug flag, so debug drawing is off when debug mode is off.

## 2. Code quality and consistency: 8.5 / 10

**Positives**
- Most of the code follows the style guide closely: injected field blocks, `this.` everywhere, constant-left comparisons, `<inheritdoc />` on implementations, and calls resolved into locals before returns.
- Shared geometry lives in `AreaGeometry`, and areas, sub areas and collision areas all use it.
- Classes are small and single-purpose. The text editor is split into movement, deletion, insertion and wrapping steps.

**Negatives**
- Four files are not named after their type: `TextLines.cs` holds `TextLine`, `FPSCounter.cs` holds `FpsCounter`, `TPSCounter.cs` holds `TpsCounter`, and `RectangleConverter.cs` holds `RectangleJsonConverter`.
- `Graphics/Enum` breaks the `Feature/Enums` folder rule, so its namespace is `Engine.Graphics.Enum`.
- `ManagerOrderConstants` exposes public static properties in PascalCase (`ControlManagerUpdateOrder`), while the guide and `DebugConstants` use `UPPER_SNAKE_CASE`.
- `WritableText` nests a private enum, `TextHighlightResultType`.
- `ExitToNextControlContextComponent` has `ExistFunction` and `ExistCondition` (for "exit"), and its `NextControlContext` is never used.
- `GraphicTextService.GetWritableTextFromModel` hard-codes the highlight color, the cursor color and a 2 by 15 pixel cursor, and `TextCursor` hard-codes a 500 millisecond blink.
- Models that can't be built are handled three ways: `GraphicService` logs and returns null, `ImageService` warns and draws the debug texture, and a missing font throws.
- `AreaService` and `CollisionService` throw `InvalidCastException` "Cannot cast..." both for a wrong `T` and for a model type they don't know.
- `RectangleJsonConverter` and `CompositeImageModel` don't follow the style guide (several statements per line, braced single-statement `if`s, `== null`). `WritingService` has its doc comment on the namespace brace line.

**Improve**
- Rename the four files and the `Enum` folder, and use `UPPER_SNAKE_CASE` in `ManagerOrderConstants`.
- Move `TextHighlightResultType` to its own file, and fix the "Exist" names.
- Pick one policy for models that can't be built, with a message that names the model and the expected type.

## 3. Correctness and robustness: 8.5 / 10

**Positives**
- Start-up fails early and clearly for missing loading instructions, a missing or mistyped collision rule, duplicate processors, colliding disk model names and bad controls files.
- Animations, composite images and tiled texture regions are checked when built from their models, so bad data fails at load, not during play.
- `RunTimeCollection` stays consistent when the visited action throws, and records each model's key so it can always be removed.
- The camera's zoom limits can't cross, and its task queue caps how many tasks finish in one frame.
- Logging never blocks the game: lines go through a bounded queue to a background writer, dropped lines are counted, and the log is flushed on crash and on exit.
- `ModelSerializer.Serialize` writes to a temporary file and moves it over the old one, so a failed save doesn't corrupt the old file.

**Negatives**
- `TextInsertion.AddTextToLine` loses typed text and breaks the cursor when a line with a character limit is full and ends in spaces. Typing "c" at the end of `"ab  "` with a limit of 4 leaves the text unchanged and puts the cursor at index 5. The next typed character then throws `ArgumentOutOfRangeException`. This was confirmed with a test.
- `SimpleText.Write` and `SimpleText.GetTextDimensions()` measure each line with `SpriteFont.MeasureString`, which gives zero height for an empty line. A blank line between two lines of simple text is drawn with no height, so the lines after it move up. `WritableText` handles this with `includeFontHeightWhenEmpty`.
- `TextWrapping.RewrapSoftBreaks` throws if a soft-wrapped line is longer than the limit, which happens if text loaded from a model breaks the limit.
- `AreaCollection.Width`, `Height`, `TopLeft` and `Bounds` always include the collection's own position, so sub areas offset away from it give bounds larger than the sub areas.
- `PreRenderManager.Draw` loops over its lists with `foreach`, so a pre-render that adds or removes a pre-render while drawing throws.
- `Engine.Update` reads the debug key before the control manager updates, so the toggle reacts one frame late.
- Positions are cut to whole pixels with `(int)`, which rounds towards zero, so negative coordinates draw one pixel off.
- `DrawingService` never disposes its `SpriteBatch` and pixel texture, and `TextureService` never disposes its debug texture.
- Changing `Camera.MinimumZoom` or `MaximumZoom` doesn't re-clamp the current zoom.
- `RandomService.GetRandomInt` overflows when `upperBound` is `int.MaxValue`.

**Improve**
- Fix the full-line insertion and the empty-line height, each with a test.
- Loop over copies in `PreRenderManager.Draw`, and read the debug key after the control manager updates.
- Round positions down (floor) through one helper when cutting to pixels.

## 4. Testing: 8.5 / 10

**Positives**
- 778 tests, all passing, covering 86.8% of lines and 85.9% of branches.
- `RunTimeCollection`, collisions, the camera and its tasks, input state, text editing, assets, functions, start-up order and logging have focused tests, including changes during a visit and failure paths.
- Tests that need a `Game` share one through a fixture, so they stay fast.

**Negatives**
- `DrawingService`, `WritingService` and `DrawableRectangle` have no coverage. `ServiceInitializer` is at 19%, `Engine` at 28%, the debug runtimes at 21% and `DebugService` at 48%.
- `FreeMovementCameraTask` is at 56%, `PreRenderManager` at 62%, and `CompositeImage` and `SimpleImage` at about 63%.
- The text editing tests miss a full line that ends in spaces, which is where the insertion bug is.
- `RuntimeWorldDrawManagerTests` and `RuntimeOverlaidDrawManagerTests` (624 lines together) mostly test the same shared base code twice.
- Many test files nest their helper types (for example `AssetServiceTests` with 7 types, `CollisionTestHelpers` and both draw manager test files).

**Improve**
- Add tests for text editing at the limits: full lines, trailing spaces and over-long loaded lines.
- Test `RuntimeDrawManager` once and keep only the transform and pre-render tests per manager.
- Add start-up and drawing tests through a mocked drawing service.

## 5. Documentation: 7.5 / 10

**Positives**
- Every member has XML docs, checked by the compiler (861 summaries).
- The important types explain why: `RunTimeCollection`, `ServiceLifecycleOrder`, `ICollisionService`, `IHaveDrawables`, `CameraManager`, `LoggingService` and `PreRenderManager`.
- Inline comments explain non-obvious choices, such as the forward-slash content paths, the whole-pixel camera offset and indexed loops that avoid allocations.

**Negatives**
- About 30 type summaries only restate the name ("Represents a texture service.", "Represents a control state.", "Represents a debug draw runtime."). Several are services whose purpose isn't obvious (`GraphicService`, `TextureService`, `DebugService`).
- Some docs are wrong: `IDebugService.DebugUpdateRuntime` says "Gets or sets" but has no setter, and `ExitToNextControlContextComponent` says "existing to the next control context".
- `IDebugService` doesn't say that its runtimes draw whether or not debug mode is on.

**Improve**
- Replace restating summaries with what the type is for, starting with the services, and fix the wrong ones.

## 6. Performance: 6.5 / 10

**Positives**
- Collision checks, key reads and control state queries allocate nothing per frame (indexed loops, a reused key buffer).
- Assets unload once nothing uses them, and holder lists prune themselves.

**Negatives**
- Nothing has been measured.
- Each frame builds a new `ControlState` and four lists, and every `ForEachActive` call in the runtime managers and debug runtimes allocates a closure.
- `CompositeImage.Dimensions` builds a new `SubArea` and runs two LINQ sums on every read. `AreaCollection.Width` and `Height` each loop over the sub areas twice.
- `Camera.Transform` and `Camera.VisibleArea` recompute the matrix on every read, and `VisibleArea` also inverts it and allocates an array.
- `CameraManager.ApplyControls` calls LINQ `Contains` on an `IReadOnlyList` every frame, and `RectangleExtensions.GetEdgeRectangles` is an iterator that allocates for every outline drawn.
- Nothing is culled against `Camera.VisibleArea`, and collisions have no broad phase (by design, as callers pass only nearby owners).

**Improve**
- Measure a frame first, then cull with `Camera.VisibleArea` if drawing is the cost.
- Cache `CompositeImage.Dimensions` and the camera transform, and replace the per-frame closures and LINQ where measurement shows they matter.

## 7. Build, tooling and repository: 7.5 / 10

**Positives**
- Builds with no warnings, with warnings as errors and nullable reference types on, and `.editorconfig` enforces much of the style guide in the build.
- GitHub Actions builds and tests every push and pull request.
- Package versions are pinned in one place, with one shared tool manifest.

**Negatives**
- The CI workflow runs the test suite three times because the test host has crashed in some runs. The crash hasn't been found, and running three times hides how often it happens.
- Formatting is checked only by reading, not in CI.
- There is no license file, and the fonts have no license text.

**Improve**
- Find the test host crash, then run the suite once.
- Add `dotnet format --verify-no-changes` to the workflow.

## 8. Features: 7.14 / 10

**Positives**
- Broad for its size: modules, assets, saving, layered drawing, images, animations, text editing, input actions, a camera with tasks, collision detection, and debugging and logging all work together.
- The features share one design: everything saveable has a disk model, everything drawn goes through the draw services by layer, and everything updated goes through the update service.
- What a game needs first (start-up, assets, the loop, the camera) is the strongest part.

**Negatives**
- Audio can't play at all, though its assets load.
- Drawing can't rotate, scale or flip, which a top-down game needs for characters that face different ways.
- Input is keyboard and mouse only, and collisions are found but nothing helps resolve them.
- Text editing has a crash at line limits, and simple text loses blank lines.

**Improve**
- Fix the text bugs, then add audio playback and transformed drawing, as those are the gaps a game would hit soonest. Gamepad actions and collision overlap depth come next.

### Start-up and modules: 9 / 10

A game adds one module per layer. Each supplies its services, its registrations (processors, asset types, functions, disk model assemblies), its start-up models and a control context, and the engine runs the phases in layer order.

**Positives**
- Program set-up is a short list of modules, and the order rules are enforced, not just documented.
- Settings (window, quit and debug keys, background color, log folder and level, collision rule) are in one `EngineSettings`.

**Negatives**
- When more than one module supplies a start-up control context, the last one silently wins.
- The loading instructions ask for tile set linkages that the engine never uses.

**Improve**
- Log a warning when a later module replaces an earlier module's control context.

### Assets: 8.5 / 10

Textures, fonts, sounds, songs and shaders are registered by name and loaded on first use. They unload on a sweep once no holder or scope keeps them.

**Positives**
- Weak holders mean nothing has to remember to release an asset, and scopes keep assets alive across a level.
- A game can add its own asset types and providers, and conflicting names are reported.

**Negatives**
- Sound, song and shader assets have no content provider and nothing that uses them.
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

### Updating and drawing: 8 / 10

Updateables run by update order and drawables by draw layer, in a world pass through the camera and an overlay pass on the screen above it. Drawable groups let each part of something sit on its own layer.

**Positives**
- Adds, removes and layer changes are safe at any time, including during an update or draw.
- Drawable groups let multi-layer things interleave with other drawables.

**Negatives**
- No culling, so everything added is drawn every frame.
- The pre-render pipeline has no use, and it throws if a pre-render changes the list while drawing.

**Improve**
- Cull world drawables against `Camera.VisibleArea`.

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

### Text: 6.5 / 10

Simple text and writable text draw with a named font. Writable text supports typing, a blinking cursor, selection, line limits and wrapping.

**Positives**
- Typing follows the operating system's text input, so keyboard layouts and key repeat work, and characters the font lacks are dropped.
- The editor is split into small steps that are tested one by one.

**Negatives**
- Typing into a full line that ends in spaces breaks the cursor and then crashes (see Correctness).
- Simple text draws blank lines with no height.
- The cursor size, its colors and the highlight color are fixed in code, and the highlight is drawn over the text instead of under it.
- Line limits count characters, not width, so wide characters in a proportional font can overflow their space.

**Improve**
- Fix the insertion and blank-line bugs. Take the cursor height from the font and the colors from the model.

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

### Camera: 8.5 / 10

The camera moves, zooms and rotates, stays inside optional world limits, and runs tasks: follow, pan, hold, return and free movement. Control contexts can move, zoom or turn it when the running task allows.

**Positives**
- Screen and world coordinates convert both ways, and `VisibleArea` gives what is on screen, even when rotated.
- Tasks queue, interrupt and hand over in the same frame, and pans and returns take an easing function.

**Negatives**
- No camera shake, and no smoothing beyond what the tasks do.
- Changing a zoom limit doesn't re-clamp the zoom.

**Improve**
- Add a shake task, and re-clamp the zoom when a limit changes.

### Areas and collisions: 7 / 10

Areas, sub areas and collision areas are rectangles, alone or in collections, with half-open edges. Collision detection finds overlaps between owners' collision areas and asks one project rule which ones count.

**Positives**
- Collision areas have no position of their own, so they move with their owner and can be shared.
- Collision checks allocate nothing, and results go into a list the caller reuses.

**Negatives**
- Only axis-aligned rectangles; no circles or other shapes.
- Collisions are found but not resolved; pushing things apart is left to the game.
- `AreaCollection` bounds include its own position even when no sub area covers it.

**Improve**
- Add a helper that gives the overlap depth of a collision, which resolution needs.

### Debugging and logging: 7.5 / 10

A debug key toggles a debug flag, which shows FPS and TPS counters. Debug runtimes in the world and the overlay draw and update anything that opts in. Logging writes to the debugger and to a file per run, keeping the last five.

**Positives**
- Logging never stalls the game and survives a crash.
- Anything can opt into debug drawing or updating through small interfaces.

**Negatives**
- The debug flag doesn't switch the debug runtimes off, so debug drawing shows outside debug mode unless each caller checks the flag.
- The debug toggle is a frame late.
- There is no on-screen log or console.

**Improve**
- Gate the debug runtimes on the flag, and show recent warnings and errors on screen in debug mode.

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

**Small**
- Fix `TextInsertion.AddTextToLine` for a full line that ends in spaces, with a test (Correctness)
- Give empty lines the font's height in `SimpleText`, with a test (Correctness)
- Clamp or rewrap over-long lines in `TextWrapping.RewrapSoftBreaks` instead of throwing (Correctness)
- Loop over copies in `PreRenderManager.Draw`, with a test (Correctness)
- Read the debug key after the control manager updates (Correctness)
- Re-clamp the zoom when a zoom limit changes (Correctness)
- Rename `TextLines.cs`, `FPSCounter.cs`, `TPSCounter.cs`, `RectangleConverter.cs` and the `Graphics/Enum` folder to match their types and the folder rule (Code quality)
- Use `UPPER_SNAKE_CASE` in `ManagerOrderConstants` (Code quality)
- Move `TextHighlightResultType` out of `WritableText` into its own file (Code quality)
- Fix the "Exist" names in `ExitToNextControlContextComponent` and the wrong docs in `IDebugService` (Code quality, Documentation)
- Size the text cursor from the font, draw the highlight under the text, and take the colors from the model or constants (Correctness, Code quality)
- Replace the "Cannot cast" messages in `AreaService` and `CollisionService` with ones that name the model and the expected type (Code quality)
- Test `RuntimeDrawManager` once and keep only the per-manager tests (Testing)

**Needs the user**
- Remove tile set linkages from the engine's loading instructions (Architecture)
- Remove or use the unused interfaces, `ExitToNextControlContextComponent`, the pre-render pipeline and `ShaderAsset` (Architecture)
- Gate the debug runtimes on the debug flag (Architecture, Correctness)
- Decide whether `AreaCollection` bounds should include its position (Correctness)
- Pick one policy for unbuildable models: log and return null, or throw (Code quality)
- Register module functions with their types (Architecture; must stay lean)
- Decide whether draw state stays on areas (Architecture)

**Longer work**
- Find the intermittent test host crash, then run the CI suite once (Build)
- Round positions down (floor) when cutting to pixels, through one helper (Correctness)
- Dispose the sprite batch and engine-made textures on exit (Correctness)
- Measure a frame, then cull with `Camera.VisibleArea` and cut per-frame allocations where it matters (Performance)
- Check formatting in CI with `dotnet format --verify-no-changes` (Build)
- Start-up and drawing tests against a test game (Testing)
- Replace restating summaries with what each type is for (Documentation)

**Features**
- Audio playback for sound effects and songs
- Rotation, scale, origin and flip when drawing
- Gamepad buttons and sticks for actions
- Overlap depth for collisions
- Animation events

The small items would take Correctness and Code quality to about 9.5 and Text to about 7.5, for about 8.2. Audio and transformed drawing would add the most to Features.

## History

- 2026-12-30: Fresh review. 7.89 / 10.
- 2026-12-30: Fresh review under the new review rules. 8.28 / 10.
- 2026-12-30: Collision areas expose their simple parts and the service loops over them; area geometry shared through `AreaGeometry`. 8.3 / 10.
- 2026-12-30: The two draw managers and the two debug draw runtimes share one implementation. 8.25 / 10.
- 2026-12-29: Small fixes: moved-during-visit bug in `RunTimeCollection`, zero-size tiled regions rejected at load, crossed zoom limits, `IAmAArea.Bounds` made abstract, and doc and naming fixes. 8.2 / 10.
- 2026-12-14 to 2026-12-21: First review (6.6 / 10) and several passes, which added the camera, collisions, logging, typed model processors, asset holders, CI and the README, and fixed every bug they found. 8.1 / 10 at the end.
