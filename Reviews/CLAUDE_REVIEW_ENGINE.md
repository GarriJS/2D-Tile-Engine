# Claude Review: Engine

`Engine` is the core of the game: start-up and modules, assets, disk models, the update and draw loop, graphics and text, input and text editing, the camera, areas and collisions, audio, and debugging and logging. This review covers `src/Engine` and its tests in `src/Tests/Mocks/EngineTests` and `src/Tests/Integration/EngineIntegrationTests`.

**Basis:** a full read of every source file, folder by folder, with mechanical checks across all of them for the style guide's layout rules (blank lines around jumps, braces, returns, comparisons, encoding and line endings) and for missing XML docs, whose wording was checked by sampling; a full solution build; and the full test run with coverage. The unit tests were read only for structure and to check whether a finding is covered. The engine ran in a window only through the integration tests on the development machine. The game itself was not played, and the opt-in frame scenario was not run for this review.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings as errors and nullable reference types on |
| Tests | 1,082 unit tests passed; 37 integration tests passed and 1 skipped (the opt-in frame scenario); 0 failed |
| Coverage | 89.8% of lines and 89.4% of branches from the unit tests; the integration tests alone cover 43.7% of lines and 32.3% of branches |
| Size | 16,457 lines of C# in 256 files, plus 14,874 lines of unit tests in 143 files and 2,629 lines of integration tests in 28 files |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 10 / 10 |
| Code quality and consistency | 10 / 10 |
| Correctness and robustness | 10 / 10 |
| Testing | 10 / 10 |
| Documentation | 10 / 10 |
| Performance | 9.75 / 10 |
| Build, tooling and repository | 10 / 10 |
| Convention consistency | 10 / 10 |
| Features | 8.6 / 10 |
| **Overall (average)** | **9.82 / 10** |

---

## 1. Architecture and design: 10 / 10

**Positives**
- The engine depends on nothing else in the solution. A game plugs in one `IEngineModule` per layer, and container lookups happen only in composition roots (`ServiceInitializer`, `ModelMapper`, `AssetRegistrationMapper`).
- Start-up runs in clear phases: configure, register, initialize components, load content, prepare, start modules. `ServiceLifecycleOrder` reads each service's constructor and runs a service before the services it depends on, so the order of the registration list can't cause a phase bug. Disposables are collected from the same list, and later layers are disposed first.
- `RunTimeCollection` is the one place that keeps things by layer or order. It handles adds, removes and layer changes during a visit, and the update manager, both draw managers and the debug runtimes all use it.
- `RuntimeDrawManager` holds the shared drawing code, and `RuntimeWorldDrawManager` and `RuntimeOverlaidDrawManager` only supply their transform and visible area.
- Collision detection loops over `IAmACollisionArea.SimpleCollisionAreas`, so any collision area made of rectangles works. One project rule (a named `Func<CollisionContext, bool>`) decides which overlaps count.
- Model processors (`ModelProcessor.For<TModel, TResult>`), asset registrations (`AssetRegistration.For<TAsset>`) and module functions (`FunctionGroup<T>`) are typed, and duplicates fail at start-up.
- Asset types (`IAmAAsset`) and content kinds (`IAmAContentKind`) are interfaces with one class per type or kind, and each content kind names its folder once. An asset carries no name, so nothing can rename a loaded asset.
- Identifiers the game defines and the engine only compares (`CollisionType`, `AudioTrackType`, `SoundCueType`, `ActionType`) derive from one `NamedType` record, and disk models save only the name.
- Randomness that must not be shared is plain data: `AnimationBase.RandomState` and `SoundVariants.RandomState` are stepped by `XorShiftRandom`, so neither holds a service and neither changes another's timings.
- Audio separates choosing from playing. Each sound answers `IAmASound.TryGetSoundToPlay`, so `AudioService` has no type checks, and only the engine creates a `SoundPlayback`.
- Debug mode belongs to `IDebugService`. The debug runtimes are in the loops only while it is on, so anything added to them shows only in debug mode.
- `IScreenService` owns the game resolution: the camera takes its viewport size from it and the control manager turns the mouse into game pixels through it, so the rest of the engine works in game pixels without knowing whether the game is scaled.
- `DiskModelTypeResolver.SerializerOptions` are the one set of JSON options for disk models, with the resolver and the rectangle converter, so a caller can't put them together wrongly. A project that needs another setting copies them.
- Models and live objects match one to one: each engine disk model has a live class of the same name, and abstract model bases pair with abstract live bases (`AnimationBaseModel` and `AnimationBase`, `GraphicalTextBaseModel` and `GraphicalTextBase`). No concrete class doubles as a base.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 2. Code quality and consistency: 10 / 10

**Positives**
- The mechanical rules hold across every file: injected field blocks, `this.` everywhere, constant-left comparisons, no `!` negation, no braced single statements, a blank line before every `return`, `continue` and `break` that isn't alone in its block, block-scoped namespaces, tabs, and UTF-8 with BOM and CRLF.
- Files are named after their types, folders follow the `Feature/Kind` rule, and public constants use `UPPER_SNAKE_CASE` get-only properties.
- Shared geometry lives in `AreaGeometry`, and areas, sub areas and collision areas all use it.
- Classes are small and single-purpose. The text editor is split into movement, deletion, insertion and wrapping steps.
- Returns hand back locals, names say what they hold, object state lives in fields, every member has an XML doc, and test classes are sealed unless a test derives from them (`FakeAsset`).

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 3. Correctness and robustness: 10 / 10

**Positives**
- Start-up fails early and clearly for missing loading instructions, a missing or mistyped collision rule, duplicate processors, colliding disk model names and bad controls files, including a key or mouse button named in the wrong case, given as a number, or joined to another by a comma.
- Animations, composite images, tiled texture regions, collision areas with no type, images with no texture name, collections with missing entries and sound models are checked when built from their models, so bad data fails at load, and the reason is logged first through `ILoggingService.LogAsError`. A text model with no lines loads as text with no lines.
- `RunTimeCollection` stays consistent when the visited action throws, and records each model's key so it can always be removed.
- The camera's zoom limits can't cross or drop to zero, its zoom ignores NaN, its rotation ignores NaN and infinity, and its task queue caps how many tasks finish in one frame.
- The text cursor blinks by the game clock, so drawing it twice in a frame doesn't speed it up.
- Logging never blocks the game. Lines go through a bounded queue to a background writer, dropped lines are counted, the log is flushed on crash and on exit, and disposing twice is safe.
- `ModelSerializer.Serialize` writes to a temporary file and moves it over the old one, and `IJsonService` refuses a file name that could reach outside its content folder.
- A `Simple` texture region's display area is always its texture box size, so culling uses the right bounds. Every cut to whole pixels goes through `VectorExtensions.ToPixelPoint` and `ToPixelRectangle`.
- The engine disposes the sprite batch and pixel texture before the graphics device goes, and stops and frees every playing sound. Playing a sound never throws.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 4. Testing: 10 / 10

**Positives**
- 1,082 unit tests, all passing, covering 89.8% of lines and 89.4% of branches.
- `EngineIntegrationTests` runs the real engine once, with a real window and graphics device. It checks the whole start-up sequence against a recording module, and checks drawing by rendering offscreen and reading the pixels back: rectangles, stretched images, the camera transform, composite images, debug mode, the FPS and TPS counters, and text with its editing cursor. A font built in code, with every glyph a solid block, makes text checkable pixel by pixel.
- Together the two suites close the unit tests' gaps. `DrawingService` and `WritingService` (0% from unit tests) are covered by the integration tests, as are most of `ServiceInitializer` (24%), `Engine` (29%) and `DebugService` (47%).
- The integration host hands graphics work other threads queued to the main thread after every frame, as `Game.Run` does, so a worker thread loads a real texture through the engine's own loading service and the test draws it. Without that step the test fails.
- The classes the unit tests cover least are covered where they can be tested: `AudioService` (61%) by the audio integration tests and `CompositeImage` (74%) by the composite drawing tests, as both need a device. Controls files' key and mouse button names are tested for every kind of bad input, and composite images for every shape down to one region.
- CI runs the integration tests on Mesa's llvmpipe software OpenGL and sets `ENGINE_REQUIRE_GRAPHICS_DEVICE`, so a broken graphics device fails the run instead of skipping it.
- Audio is split so most of it needs no audio device, and the integration tests play real sounds to check the voice limit, track volume and mute, `Stop`, finished sounds and disposal.
- `RunTimeCollection` (including a check that a visit allocates nothing), the control state buffers, collisions, the camera and every camera task, text editing, animation timing, assets, functions, start-up order and logging have focused tests, including failure paths.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 5. Documentation: 10 / 10

**Positives**
- Every member has an XML doc, apart from the injected dependency fields and disk models the style guide exempts.
- Type summaries say what the type is for, and the important types explain why: `RunTimeCollection`, `ServiceLifecycleOrder`, `ICollisionService`, `IDebugService`, `CameraManager` and `LoggingService`.
- Implementations use `<inheritdoc />`, with a `<remarks>` only for what is true of one implementation (`CollisionService.Prepare`).
- Contract members say what their results mean and when they fail, such as `IControlService.ControlState` saying a state object is refilled two frames later.
- Inline comments explain non-obvious choices, such as the forward-slash content paths, the whole-pixel camera offset and the indexed loops that avoid allocations.
- The README walks through connecting a game, settings, content, modules, the start-up phases, services, the loop, assets, disk models, named functions and named types, graphics, areas and debugging.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 6. Performance: 9.75 / 10

**Positives**
- Frames are measured. The frame scenario in `EngineIntegrationTests` runs real frames in a Release build and writes a report; its last report put an empty scene at about 0.20 ms a frame and a 10,000 tile scene at about 0.72 ms, with 0 bytes allocated per frame.
- World drawing is culled. The world draw manager puts the camera's visible area on `DrawContext` once per draw, drawables skip themselves when off screen, and a tiled texture region draws only the repeats on screen.
- `CameraView` is a value type, so running pans and returns allocate nothing, which a test checks.
- Collision checks, key reads, control state queries and the camera's allowed-control check allocate nothing, using indexed loops and reused buffers. The control service fills two control states in turn.
- `RunTimeCollection` walks sorted keys by index, and the runtime managers visit with static actions and value-tuple state, so they allocate no closure. Outlines are drawn as four rectangles without an iterator.
- `CompositeImage.Dimensions` is worked out when the regions change, `WritableText` keeps one `TextEditor`, and assets unload once nothing uses them.

**Negatives**
- `AreaCollection.Width`, `Height`, `TopLeft` and `Bounds` each loop over the sub areas on every read, and `Camera.Transform` and `VisibleArea` rebuild the matrix on every read.
- Culling still visits every drawable, and collisions have no broad phase; callers pass only nearby owners by design.
- Each sound played creates a new `SoundEffectInstance` and `SoundPlayback`, and walks every track to clear finished sounds.

**Improve**
- Nothing until a scenario shows one of these costs; the changes that would fix them are under Speculative.

## 7. Build, tooling and repository: 10 / 10

**Positives**
- Builds with no warnings, with warnings as errors, nullable reference types and documentation generation on, and `.editorconfig` enforces much of the style guide in the build.
- GitHub Actions builds, checks formatting with `dotnet format --verify-no-changes`, runs the unit tests, and runs the integration tests on software OpenGL on every push and pull request.
- Package versions are pinned in one place, with one shared tool manifest. Test output folders are ignored.
- CI checks the Mesa archive's SHA-256 against a value in the workflow before using it, so a replaced archive fails the run.
- The code is under the MIT License.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 8. Convention consistency: 10 / 10

**Positives**
- `CollisionType`, `AudioTrackType`, `SoundCueType` and `ActionType` all follow the `NamedType` pattern the same way.
- Every engine service with per-frame work is a game component named `...Manager`, in a `Managers/` folder, behind an `I...Service` contract, with its order in `ManagerOrderConstants`. `ScreenService` is the one exception, and that is right: it has to wrap every draw pass of a frame, which a component drawing at one point in the frame can't, so the engine calls its `BeginFrame` and `EndFrame` around them. Background loading follows the rule: `AssetLoadingManager` does the per-frame work, and `AssetService` stays an immediate service that asks it whether a worker is loading.
- The update manager, both draw managers and both debug runtimes keep their members in a `RunTimeCollection` and share the same add, remove and change-order methods.
- Audio has no `Update`, and that is right: a sound played is a one-off event, so `AudioService` is an immediate service like `DrawingService`, and it clears finished sounds whenever any sound plays. It should become a manager when positional audio needs per-frame panning.
- Every `GetXFromModel` over a closed set of model types picks its builder in a `switch` expression whose last arm throws a logged exception, and checks the built type, with a generic `GetXFromModel<T>` beside it. They all fail the same way: `ArgumentException` when no builder handles the model, and `InvalidCastException` when the built object isn't the type asked for. `IModelProcessingService.InvokeModel` follows the same rule. Only `GraphicService` goes through `IModelProcessingService`, because modules add their own graphic models.
- Disk models and live classes share names and hierarchy shape, and every model base is abstract and in `Abstract/`, so `DiskModelTypeResolver` saves the concrete type of every model held through a base.
- Time-based drawing follows the game clock: `AnimationBase` and `TextCursor` both advance from `TotalGameTime`, so drawing twice in a frame doesn't speed them up.
- Every service logs a failure through `LogAsError` before throwing it, and model builders check for missing array entries and log them. Missing text lines are skipped rather than rejected, as a text with a blank line is still valid.
- Saved enums are saved by name. Values people write by hand are read strictly: `MouseButton` carries `NamedEnumJsonConverter` and `Keys` goes through `KeysArrayJsonConverter`, which both accept only exact names, so a number or names joined by commas fail rather than quietly becoming another value. `TextureRegionMode` keeps `JsonStringEnumConverter`, and that is right, as it is written by the engine and must still load the numbers older saves used. MonoGame types are converted the same way, with the converter attached to the property: `KeysArrayJsonConverter` on `ActionControlModel.ControlKeys` and `RectangleJsonConverter` on `TextureRegionModel.TextureBox`.
- The debug runtimes have no group methods, unlike the managers, and that is deliberate: nothing adds groups of debug drawables or updateables, and groups would need debug versions of `IHaveDrawables` and `IHaveUpdateables` (see Speculative).
- `SoundPlayback` is the one model built without `required` members, because only the engine may create one, and C# doesn't allow `required` members less visible than their type.
- Asset names, function names and content kinds look like named types but aren't, for good reasons: they are open-ended keys or generic tags.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 9. Features: 8.6 / 10

**Positives**
- Broad for its size: modules, assets, saving, layered drawing, images, animations, text editing, input actions, a camera with tasks, collision detection, audio, and debugging and logging all work together.
- The features share one design. Everything saveable has a disk model, everything drawn goes through the draw services by layer, and everything updated goes through the update service.
- What a game needs first (start-up, assets, the loop, the camera) is the strongest part.

**Negatives**
- The game clock can't be paused, so a pause menu can't stop the world while it runs.
- Input is keyboard and mouse only.

**Improve**
- Work through the engine roadmap: pausing, Z sorting and positional audio.

### Start-up and modules: 10 / 10

A game adds one module per layer. Each supplies its services, its registrations (processors, asset types, functions, disk model assemblies), its start-up models and a control context, and the engine runs the phases in layer order.

**Positives**
- Program set-up is a short list of modules, and the order rules are enforced, not just documented. When several modules supply a start-up control context, the last wins and a warning names the modules and contexts.
- Settings (window, quit key and button, debug key, background color, log folder and level, collision rule) are in one `EngineSettings`.
- Loading instructions are a set of content managers and plain linkages, and a game adds a kind of content with one class that implements `IAmAContentKind`.
- Modules register the content kinds they read (`ContentKindRegistration.For<T>()`), and start-up warns about each linkage whose folder no kind reads, so a mistyped folder doesn't go unnoticed.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

### Assets: 9.5 / 10

Textures, fonts, sounds and songs are registered by name and loaded on first use, or ahead of time in the background for a whole scope. They unload on a sweep once no holder or scope keeps them.

**Positives**
- Weak holders mean nothing has to remember to release an asset, and scopes keep assets alive across a level.
- A game can add its own asset types and providers, and conflicting names are reported.
- A scope's assets load in the background through `IAssetLoadingService.LoadScope`, on the main thread within a per-frame budget or on one worker thread, as `EngineSettings.AssetLoadingMode` says. The returned `AssetScopeLoad` reports progress and failures for a loading screen. The worker only runs load functions, everything else happens on the main thread, and the main thread never waits for the worker, which MonoGame's hand-off of graphics content to the main thread would turn into a deadlock.
- `FontService` holds every font for the whole run on purpose: fonts are small, and text is drawn and measured by font name every frame, so checking fonts out where they are used would cost every caller for little memory (see Speculative).

**Negatives**
- Song assets have no content provider and nothing that uses them.
- Sweeping is manual (`Sweep`, `CollectAndSweep`), so nothing unloads unless the game asks.
- While a worker thread is loading, an asset that isn't loaded yet can't be checked out or persisted, and sweeping is skipped. Both are logged, but code that builds objects during a load has to wait for it.
- A holder can't release an asset early; it is held until the holder is collected.

**Improve**
- Add a song provider when music needs streaming.

### Disk models and serialization: 9.5 / 10

Everything saveable has a disk model, and typed processors turn models into live objects. Disk model types are found by assembly and saved with a type name, and name clashes fail at start-up.

**Positives**
- Processors are typed and unique, and a mismatch names the model and the expected type.
- Live objects save themselves through `ToModel()`, and saves are written safely through a temporary file.
- Controls files name their keys and mouse buttons, so they can be read and edited by hand, and a name that doesn't exist stops start-up naming the file.
- The engine offers its JSON options from one place, and every model base is abstract, so a model held through a base always saves its concrete type.
- A model whose type has no processor uses its nearest base type's, so a subclass of a model needs no processor of its own.

**Negatives**
- `AreaCollectionModel` saves a width and height that loading ignores.

**Improve**
- Drop the width and height from `AreaCollectionModel`, or check them against the sub areas on load.

### Updating and drawing: 9 / 10

Updateables run by update order and drawables by draw layer, in a world pass through the camera and an overlay pass on the screen above it. Drawable and updateable groups let each part of something sit on its own layer or order.

**Positives**
- Adds, removes and layer changes are safe at any time, including during an update or draw.
- The world draw gives drawables the camera's visible area through `DrawContext`, and the engine's drawables skip themselves when off screen.

**Negatives**
- Culling is opt-in: a drawable that doesn't check `DrawContext.IsVisible` is still drawn every frame.

**Improve**
- Nothing needed now; add the check to new drawables that can be off screen.

### Images and animations: 9 / 10

Images draw a texture region simply, tiled, stretched, or as a 9-slice composite that stretches only its middle. Any graphic can be drawn rotated, scaled and flipped around an origin, and tinted. Animations step through images by the game clock, with fixed or random frame durations, and triggered animations play on demand.

**Positives**
- Animations follow the game clock, so drawing twice doesn't play them faster and a hidden animation catches up.
- Composite images resize cleanly, and bad image and animation models fail at load.
- `DrawTransform` rotates, scales and flips any graphic around an origin given as a share of its size, so it stays right when the graphic resizes, and tints it. Composite and tiled images transform as a whole around their shared origin. Graphics that aren't rotated still draw in whole pixels, so only rotation softens edges, and drawing with a color is the identity transform, so existing callers draw exactly as before.
- `IndependentGraphic` keeps a transform, saves it in its model, and culls by the transformed bounds.

**Negatives**
- Animations have no events (such as "finished") for game code to react to.
- A transformed tiled image draws every repeat, as culling by repeat assumes an untransformed image.

**Improve**
- Add a "finished" signal to animations when a game needs one.

### Text: 7.5 / 10

Simple text and writable text draw with a named font. Writable text supports typing, a blinking cursor, selection, line limits and wrapping.

**Positives**
- Typing follows the operating system's text input, so keyboard layouts and key repeat work, and characters the font lacks are dropped.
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
- Actions are data, so controls can change without code, and game code asks about an `ActionType` it declares once.

**Negatives**
- Gamepads can only quit the game; actions can't use gamepad buttons or sticks.
- Actions can't be rebound while the game runs.

**Improve**
- Add gamepad buttons and sticks to actions.

### Screen and resolution: 9 / 10

With a game resolution set, each frame is drawn at that resolution and scaled into the window, by a whole number or to fit, with black bars. Without one, the game draws straight to the window.

**Positives**
- The world and the overlay are drawn into one image of exactly the game resolution, so everything, rotated sprites included, sits on the game's pixel grid, and the image is stretched with point sampling.
- The camera's viewport is the game resolution, so resizing the window only changes the scale, and `ControlState.MousePosition` is in game pixels, so clicks line up with what is drawn.
- The scaling math is a small pure helper, tested for every shape of window, and the screen service is tested against the real device by reading the window back.
- It is off unless a game resolution is set, so a tool that wants the full window draws exactly as before.

**Negatives**
- The engine's own frame with a game resolution hasn't run end to end: the integration host's engine draws straight to the window, so the screen service was tested on its own with the real device.
- The overlay can only be drawn at the game resolution, so text can't be drawn at the window's full sharpness while the world is scaled.

**Improve**
- Run a second integration host with a game resolution, to check a whole engine frame and the camera through it.

### Camera: 9.25 / 10

The camera moves, zooms and rotates, stays inside optional world limits, and runs tasks: follow, pan, hold, return and free movement. Control contexts can move, zoom or turn it when the running task allows.

**Positives**
- Screen and world coordinates convert both ways, and `VisibleArea` gives what is on screen, even when rotated.
- Tasks queue, interrupt and hand over in the same frame, and pans and returns take an easing function.
- The viewport follows the window each frame, so a resized window keeps the camera centred.

**Negatives**
- No camera shake, and no smoothing beyond what the tasks do.

**Improve**
- Add a shake task.

### Areas and collisions: 9 / 10

Areas, sub areas and collision areas are rectangles, alone or in collections, with half-open edges. Collision detection finds overlaps between owners' collision areas, describes each overlap, and asks one project rule which ones count.

**Positives**
- Collision areas have no position of their own, so they move with their owner and can be shared.
- Collision checks allocate nothing, which a test checks, and results go into a list the caller reuses.
- Each collision describes its overlap: the box where the areas overlap, and the shortest move out of it along the shallower axis. The engine never applies it, so resolution stays with the game, which can slide along walls, land on floors or ignore triggers as it likes.
- Area collection bounds are exactly the box around their sub areas, so they agree with `Contains`.

**Negatives**
- Only axis-aligned rectangles; no circles or other shapes.

**Improve**
- Add other shapes when a game design needs them.

### Debugging and logging: 8 / 10

A debug key toggles debug mode, which code can also read and set through `IDebugService`, and which shows FPS and TPS counters, one line of the debug font apart. While it is on, debug runtimes in the world and the overlay draw and update anything that opts in. Logging writes to the debugger and to a file per run, keeping the last five.

**Positives**
- Logging never stalls the game and survives a crash.
- Anything can opt into debug drawing or updating through small interfaces, and it shows only in debug mode without checking debug mode itself.

**Negatives**
- There is no on-screen log or console.
- `LogAsError` writes only the exception's message, not its type or stack trace.

**Improve**
- Show recent warnings and errors on screen in debug mode.

### Audio: 7 / 10

Sounds play on tracks the game defines, each with a volume, a mute and an optional voice limit. A simple sound plays one sound effect, sound variants pick one at random, and a cued sound holds a clip for each cue the game defines. Sounds can loop and be stopped.

**Positives**
- Track volume and mute apply to sounds already playing, and a full track skips the new sound while the older ones carry on.
- Cued sounds keep no current cue, so sounds for several cues play at once, and their clips can be on different tracks.
- Sounds are built from disk models, and each simple sound keeps its sound effect loaded while it lives.

**Negatives**
- Music plays as a sound effect, fully loaded into memory; songs can't be streamed.
- Sounds don't pan or fade with their position on screen.
- There is no pause and resume, for one sound or for everything when the game pauses.

**Improve**
- Pan and fade sounds by their position relative to the camera.
- Add pause and resume, for one playback and for every track.

---

## Work list

**Features**
- Positional audio, panned and faded from the camera
- Pausing and resuming sounds, one at a time and when the game pauses
- Streamed songs for music
- Gamepad buttons and sticks for actions
- Rebinding actions while the game runs
- Circles and other collision shapes
- Animation events
- Text line limits by width, and word wrapping
- Camera shake
- Recent warnings and errors shown on screen in debug mode

Every category but Performance and Features is at 10, and Performance waits on a scenario that shows a cost. Pausing and positional audio would add the most to Features.

## Speculative

- Cache `AreaCollection`'s bounds and the camera's transform and visible area (Performance). When a scenario shows the repeated reads costing frame time.
- Add a spatial index for culling (Performance). When scenes grow well past the 10,000 tiles measured.
- Pool sound instances and playbacks (Performance). When a sound-heavy scene shows the allocations.
- Add group methods to the debug runtimes, with debug versions of `IHaveDrawables` and `IHaveUpdateables` (Consistency). When something needs to add a group of debug drawables or updateables.
- Let fonts unload by checking each font out where it is used (Features). When fonts grow large or many enough for holding them all to matter.

## History

- 2027-01-02: Collision overlap depth: each `CollisionContext` gives the intersection box and the shortest separation, which the engine never applies. 9.82 / 10.
- 2027-01-02: Resolution scaling: `EngineSettings.GameResolution` draws each frame at a fixed resolution into an image scaled into the window by a whole number or to fit, with the camera and mouse in game pixels, through the new `IScreenService`. 9.8 / 10.
- 2027-01-02: Transformed drawing: `DrawTransform` rotates, scales, flips and tints any graphic around an origin, composite and tiled images transform as a whole, and `IndependentGraphic` saves its transform. Resolution scaling and pausing noted as gaps. 9.8 / 10.
- 2027-01-01: Finished the testing work: full tests for the key and mouse button converters, which found comma-joined names quietly becoming other values (now rejected, with a strict `NamedEnumJsonConverter` for mouse buttons), composite images with one or two rows or columns, and a real texture loaded on the worker in the integration host. 9.78 / 10.
- 2027-01-01: Background asset loading: `IAssetService.AddToScope`, `IAssetLoadingService.LoadScope` with `AssetScopeLoad` progress, and `EngineSettings.AssetLoadingMode` for a main-thread budget or one worker thread. 9.75 / 10.
- 2027-01-01: Moved the changes that wait on a need into a new Speculative section. 9.74 / 10.
- 2027-01-01: Finished the work list that needed the user: one set of JSON options on `DiskModelTypeResolver` and the rectangle converter on the property, one exception type for each model-builder failure, models and live classes one to one (`AnimationBase`, `SimpleAnimation`, `GraphicalTextBase`, `ActionControl`) with `GetAnimationFromModel<T>`, `CameraView` as a value type, registered content kinds with a start-up warning, and the nearest base type's processor as a fallback. Debug runtime groups and font unloading were dropped as not needed. 9.74 / 10.
- 2027-01-01: Finished the small work list: locals for returned collections, clearer names, state in fields, sealed test classes, logged checks for missing text lines, collection entries and texture names, NaN-safe camera rotation, a game-clock cursor blink, logged failures in the last four services, one text editor per writable text, and a Mesa hash check in CI. 9.59 / 10.
- 2027-01-01: Fresh review. 9.3 / 10.
- 2027-01-01: Partial review of the camera manager's allowed-control check as an indexed loop, and `TextureRegionType` and `TextHighlightResultType` renamed to `TextureRegionMode` and `TextLineHighlight`, with `TextureRegionMode` saved by name. Debug runtime groups, a spatial index, sound pooling and cached reads stay deferred until a need shows. 9.7 / 10.
