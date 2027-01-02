# Claude Review: Engine

`Engine` is the core of the game: start-up and modules, assets, disk models, the update and draw loop, graphics and text, input and text editing, the camera, areas and collisions, audio, and debugging and logging. This review covers `src/Engine` and its tests in `src/Tests/Mocks/EngineTests` and `src/Tests/Integration/EngineIntegrationTests`.

**Basis:** a full read of every source file, folder by folder, with mechanical checks across all of them for the style guide's layout rules (blank lines around jumps, braces, returns, comparisons, encoding and line endings) and for missing XML docs, whose wording was checked by sampling; a full solution build; and the full test run with coverage. The unit tests were read only for structure and to check whether a finding is covered. The engine ran in a window only through the integration tests on the development machine. The game itself was not played, and the opt-in frame scenario was not run for this review.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings as errors and nullable reference types on |
| Tests | 957 unit tests passed; 30 integration tests passed and 1 skipped (the opt-in frame scenario); 0 failed |
| Coverage | 89.4% of lines and 89.5% of branches from the unit tests; the integration tests alone cover 42.0% of lines and 30.0% of branches |
| Size | 14,710 lines of C# in 238 files, plus 13,484 lines of unit tests in 132 files and 2,327 lines of integration tests in 25 files |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 9.75 / 10 |
| Code quality and consistency | 10 / 10 |
| Correctness and robustness | 10 / 10 |
| Testing | 9.75 / 10 |
| Documentation | 10 / 10 |
| Performance | 9.5 / 10 |
| Build, tooling and repository | 10 / 10 |
| Convention consistency | 9.25 / 10 |
| Features | 8.02 / 10 |
| **Overall (average)** | **9.59 / 10** |

---

## 1. Architecture and design: 9.75 / 10

**Positives**
- The engine depends on nothing else in the solution. A game plugs in one `IEngineModule` per layer, and container lookups happen only in composition roots (`ServiceInitializer`, `ModelMapper`, `AssetRegistrationMapper`).
- Start-up runs in clear phases: configure, register, initialize components, load content, prepare, start modules. `ServiceLifecycleOrder` reads each service's constructor and runs a service before the services it depends on, so the order of the registration list can't cause a phase bug. Disposables are collected from the same list, and later layers are disposed first.
- `RunTimeCollection` is the one place that keeps things by layer or order. It handles adds, removes and layer changes during a visit, and the update manager, both draw managers and the debug runtimes all use it.
- `RuntimeDrawManager` holds the shared drawing code, and `RuntimeWorldDrawManager` and `RuntimeOverlaidDrawManager` only supply their transform and visible area.
- Collision detection loops over `IAmACollisionArea.SimpleCollisionAreas`, so any collision area made of rectangles works. One project rule (a named `Func<CollisionContext, bool>`) decides which overlaps count.
- Model processors (`ModelProcessor.For<TModel, TResult>`), asset registrations (`AssetRegistration.For<TAsset>`) and module functions (`FunctionGroup<T>`) are typed, and duplicates fail at start-up.
- Asset types (`IAmAAsset`) and content kinds (`IAmAContentKind`) are interfaces with one class per type or kind, and each content kind names its folder once. An asset carries no name, so nothing can rename a loaded asset.
- Identifiers the game defines and the engine only compares (`CollisionType`, `AudioTrackType`, `SoundCueType`, `ActionType`) derive from one `NamedType` record, and disk models save only the name.
- Randomness that must not be shared is plain data: `Animation.RandomState` and `SoundVariants.RandomState` are stepped by `XorShiftRandom`, so neither holds a service and neither changes another's timings.
- Audio separates choosing from playing. Each sound answers `IAmASound.TryGetSoundToPlay`, so `AudioService` has no type checks, and only the engine creates a `SoundPlayback`.
- Debug mode belongs to `IDebugService`. The debug runtimes are in the loops only while it is on, so anything added to them shows only in debug mode.

**Negatives**
- The engine has no one place that builds its JSON options. A caller that saves or loads disk models must put `DiskModelTypeResolver` and `RectangleJsonConverter` together itself, as the README shows. A caller that leaves out the converter saves every `Rectangle` (such as `TextureRegionModel.TextureBox`) without its position and size, and nothing warns.

**Improve**
- Offer the options from the engine, for example a `JsonSerializerOptions` property on `Engine` or an overload of `ModelSerializer` that uses it, so callers can't put them together wrongly.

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
- Start-up fails early and clearly for missing loading instructions, a missing or mistyped collision rule, duplicate processors, colliding disk model names and bad controls files.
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

## 4. Testing: 9.75 / 10

**Positives**
- 957 unit tests, all passing, covering 89.4% of lines and 89.5% of branches.
- `EngineIntegrationTests` runs the real engine once, with a real window and graphics device. It checks the whole start-up sequence against a recording module, and checks drawing by rendering offscreen and reading the pixels back: rectangles, stretched images, the camera transform, composite images, debug mode, the FPS and TPS counters, and text with its editing cursor. A font built in code, with every glyph a solid block, makes text checkable pixel by pixel.
- Together the two suites close the unit tests' gaps. `DrawingService` and `WritingService` (0% from unit tests) are covered by the integration tests, as are most of `ServiceInitializer` (24%), `Engine` (29%) and `DebugService` (47%).
- CI runs the integration tests on Mesa's llvmpipe software OpenGL and sets `ENGINE_REQUIRE_GRAPHICS_DEVICE`, so a broken graphics device fails the run instead of skipping it.
- Audio is split so most of it needs no audio device, and the integration tests play real sounds to check the voice limit, track volume and mute, `Stop`, finished sounds and disposal.
- `RunTimeCollection` (including a check that a visit allocates nothing), the control state buffers, collisions, the camera and every camera task, text editing, animation timing, assets, functions, start-up order and logging have focused tests, including failure paths.

**Negatives**
- The least covered classes from the unit tests, apart from those the integration tests cover, are `AudioService` (61%), `KeysArrayJsonConverter` (72%), `CompositeImage` (74%), `RateMeter` (77%) and `ControlManager` (78%).

**Improve**
- Cover `KeysArrayJsonConverter`'s rejected inputs and `CompositeImage.SetDrawDimensions` with one or two rows or columns.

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

## 6. Performance: 9.5 / 10

**Positives**
- Frames are measured. The frame scenario in `EngineIntegrationTests` runs real frames in a Release build and writes a report; its last report put an empty scene at about 0.20 ms a frame and a 10,000 tile scene at about 0.72 ms, with 0 bytes allocated per frame.
- World drawing is culled. The world draw manager puts the camera's visible area on `DrawContext` once per draw, drawables skip themselves when off screen, and a tiled texture region draws only the repeats on screen.
- Collision checks, key reads, control state queries and the camera's allowed-control check allocate nothing, using indexed loops and reused buffers. The control service fills two control states in turn.
- `RunTimeCollection` walks sorted keys by index, and the runtime managers visit with static actions and value-tuple state, so they allocate no closure. Outlines are drawn as four rectangles without an iterator.
- `CompositeImage.Dimensions` is worked out when the regions change, `WritableText` keeps one `TextEditor`, and assets unload once nothing uses them.

**Negatives**
- A running `PanCameraTask` or `ReturnCameraTask` allocates every frame: `CameraView.Blend` returns a new `CameraView`, and `FollowCameraTask.GetDestination` builds another for a return.
- `AreaCollection.Width`, `Height`, `TopLeft` and `Bounds` each loop over the sub areas on every read, and `Camera.Transform` and `VisibleArea` rebuild the matrix on every read.
- Culling still visits every drawable, and collisions have no broad phase; callers pass only nearby owners by design.
- Each sound played creates a new `SoundEffectInstance` and `SoundPlayback`, and walks every track to clear finished sounds.

**Improve**
- Make `CameraView` a value type, or have the pan tasks reuse one view.
- Leave the uncached reads, the spatial index and sound pooling until a scenario shows them.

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

## 8. Convention consistency: 9.25 / 10

**Positives**
- `CollisionType`, `AudioTrackType`, `SoundCueType` and `ActionType` all follow the `NamedType` pattern the same way.
- Every engine service with per-frame work is a game component named `...Manager`, in a `Managers/` folder, behind an `I...Service` contract, with its order in `ManagerOrderConstants`.
- The update manager, both draw managers and both debug runtimes keep their members in a `RunTimeCollection` and share the same add, remove and change-order methods.
- Audio has no `Update`, and that is right: a sound played is a one-off event, so `AudioService` is an immediate service like `DrawingService`, and it clears finished sounds whenever any sound plays. It should become a manager when positional audio needs per-frame panning.
- Every `GetXFromModel` over a closed set of model types picks its builder in a `switch` expression whose last arm throws a logged exception, and checks the built type. Only `GraphicService` goes through `IModelProcessingService`, because modules add their own graphic models.
- Time-based drawing follows the game clock: `Animation` and `TextCursor` both advance from `TotalGameTime`, so drawing twice in a frame doesn't speed them up.
- Every service logs a failure through `LogAsError` before throwing it, and model builders check for missing array entries and log them. Missing text lines are skipped rather than rejected, as a text with a blank line is still valid.
- Saved enums are saved by name: `MouseButton` and `TextureRegionMode` carry `JsonStringEnumConverter`, and `Keys` goes through `KeysArrayJsonConverter`.
- `SoundPlayback` is the one model built without `required` members, because only the engine may create one, and C# doesn't allow `required` members less visible than their type.
- Asset names, function names and content kinds look like named types but aren't, for good reasons: they are open-ended keys or generic tags.

**Negatives**
- The model builders throw different exceptions for the same failure. A model no builder handles throws `InvalidCastException` in `AreaService` and `CollisionService`, `ArgumentException` in `SoundService`, `ImageService` and `GraphicTextService`, and `NotSupportedException` in `CollisionService.GetSimpleCollisionAreaFromModel`. A built type that isn't the one asked for throws `InvalidCastException` in four services and `ArgumentException` in `GraphicTextService`.
- `KeysArrayJsonConverter` is attached to `ActionControlModel.ControlKeys` with an attribute, but `RectangleJsonConverter` is attached to nothing, so every caller must add it to its options.
- `IAnimationService` has no generic `GetAnimationFromModel<T>`, unlike the image, sound, area, collision and text services, so `ModelMapper` casts to `TriggeredAnimation` itself.
- Two disk model bases are concrete and outside `Abstract/`: `AnimationModel` (base of `TriggeredAnimationModel`) and `GraphicalTextModel` (base of `SimpleTextModel` and `WritableTextModel`). `DiskModelTypeResolver` only adds the `"Type"` property for abstract bases, so a property typed as one of them would save a derived model without its extra fields.
- `DebugDrawRuntime` and `DebugUpdateRuntime` have no group methods, unlike the managers. Adding them needs debug versions of `IHaveDrawables` and `IHaveUpdateables`.

**Improve**
- Settle on one exception type for each builder failure.
- Attach `RectangleJsonConverter` to the `Rectangle` properties of the disk models, as `KeysArrayJsonConverter` is.
- Add `GetAnimationFromModel<T>`, and make `GraphicalTextModel` an abstract `GraphicalTextBaseModel` (with an abstract base for animations too) in `Abstract/`.
- Give the debug runtimes groups once something needs them.

## 9. Features: 8.02 / 10

**Positives**
- Broad for its size: modules, assets, saving, layered drawing, images, animations, text editing, input actions, a camera with tasks, collision detection, audio, and debugging and logging all work together.
- The features share one design. Everything saveable has a disk model, everything drawn goes through the draw services by layer, and everything updated goes through the update service.
- What a game needs first (start-up, assets, the loop, the camera) is the strongest part.

**Negatives**
- Drawing can't rotate, scale or flip, which a top-down game needs for characters that face different ways.
- Input is keyboard and mouse only, and collisions are found but nothing helps resolve them.

**Improve**
- Add transformed drawing first, as it is the gap a game would hit soonest. Gamepad actions and collision overlap depth come next.

### Start-up and modules: 9.75 / 10

A game adds one module per layer. Each supplies its services, its registrations (processors, asset types, functions, disk model assemblies), its start-up models and a control context, and the engine runs the phases in layer order.

**Positives**
- Program set-up is a short list of modules, and the order rules are enforced, not just documented. When several modules supply a start-up control context, the last wins and a warning names the modules and contexts.
- Settings (window, quit key and button, debug key, background color, log folder and level, collision rule) are in one `EngineSettings`.
- Loading instructions are a set of content managers and plain linkages, and a game adds a kind of content with one class that implements `IAmAContentKind`.

**Negatives**
- A linkage's `ContentFolder` is a plain string, so a linkage written by hand with a mistyped folder is silently never read.

**Improve**
- Register content kinds, so start-up can warn about a linkage whose folder no kind reads.

### Assets: 8.75 / 10

Textures, fonts, sounds and songs are registered by name and loaded on first use. They unload on a sweep once no holder or scope keeps them.

**Positives**
- Weak holders mean nothing has to remember to release an asset, and scopes keep assets alive across a level.
- A game can add its own asset types and providers, and conflicting names are reported.

**Negatives**
- Song assets have no content provider and nothing that uses them.
- Loading is synchronous, so a large first use stalls the frame. Sweeping is manual (`Sweep`, `CollectAndSweep`), so nothing unloads unless the game asks.
- A holder can't release an asset early, and `FontService` holds every font for the whole run.

**Improve**
- Add a song provider when music needs streaming.

### Disk models and serialization: 8.25 / 10

Everything saveable has a disk model, and typed processors turn models into live objects. Disk model types are found by assembly and saved with a type name, and name clashes fail at start-up.

**Positives**
- Processors are typed and unique, and a mismatch names the model and the expected type.
- Live objects save themselves through `ToModel()`, and saves are written safely through a temporary file.
- Controls files name their keys and mouse buttons, so they can be read and edited by hand, and a name that doesn't exist stops start-up naming the file.

**Negatives**
- Callers must put the JSON options together themselves, and rectangles save wrongly without `RectangleJsonConverter`.
- Only abstract bases save a type name, so a property typed as `AnimationModel` or `GraphicalTextModel` loses a derived model's extra fields.
- Processors match the exact model type only, so a subclass of a model needs its own processor.
- `AreaCollectionModel` saves a width and height that loading ignores.

**Improve**
- Offer the engine's JSON options from one place, and make the concrete bases abstract.
- Fall back to the nearest base type's processor when there is no exact match.

### Updating and drawing: 9 / 10

Updateables run by update order and drawables by draw layer, in a world pass through the camera and an overlay pass on the screen above it. Drawable and updateable groups let each part of something sit on its own layer or order.

**Positives**
- Adds, removes and layer changes are safe at any time, including during an update or draw.
- The world draw gives drawables the camera's visible area through `DrawContext`, and the engine's drawables skip themselves when off screen.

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
- Nothing can be drawn rotated, scaled or flipped: `IDrawingService.Draw` takes only a position, source rectangle, optional stretch and color.
- Animations have no events (such as "finished") for game code to react to.
- `IndependentGraphic` always draws in white, so it can't be tinted or faded.

**Improve**
- Add rotation, scale, origin and flip to drawing, then to images.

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

### Camera: 9 / 10

The camera moves, zooms and rotates, stays inside optional world limits, and runs tasks: follow, pan, hold, return and free movement. Control contexts can move, zoom or turn it when the running task allows.

**Positives**
- Screen and world coordinates convert both ways, and `VisibleArea` gives what is on screen, even when rotated.
- Tasks queue, interrupt and hand over in the same frame, and pans and returns take an easing function.
- The viewport follows the window each frame, so a resized window keeps the camera centred.

**Negatives**
- No camera shake, and no smoothing beyond what the tasks do.
- Pans and returns allocate every frame.

**Improve**
- Add a shake task.

### Areas and collisions: 7.5 / 10

Areas, sub areas and collision areas are rectangles, alone or in collections, with half-open edges. Collision detection finds overlaps between owners' collision areas and asks one project rule which ones count.

**Positives**
- Collision areas have no position of their own, so they move with their owner and can be shared.
- Collision checks allocate nothing, and results go into a list the caller reuses.
- Area collection bounds are exactly the box around their sub areas, so they agree with `Contains`.

**Negatives**
- Only axis-aligned rectangles; no circles or other shapes.
- Collisions are found but not resolved; pushing things apart is left to the game.

**Improve**
- Add a helper that gives the overlap depth of a collision, which resolution needs.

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

**Needs the user**
- Offer the engine's JSON options from one place, and attach `RectangleJsonConverter` to the disk models' `Rectangle` properties. (Architecture, Consistency)
- Pick one exception type for "no builder for this model" and one for "built the wrong type", and use them in every model-building service. (Consistency)
- Add `IAnimationService.GetAnimationFromModel<T>`, and make `AnimationModel` and `GraphicalTextModel` abstract bases in `Abstract/`. This renames saved types. (Consistency, Features)
- Make `CameraView` a value type, or have the pan and return tasks reuse one view, so they don't allocate per frame. (Performance)
- Have modules register their content kinds, so start-up can warn about a linkage whose content folder no kind reads. (Features)
- Fall back to the nearest base type's processor when a model type has no processor of its own. (Features)
- Add group methods to the debug runtimes, with debug versions of `IHaveDrawables` and `IHaveUpdateables`, once something needs them. (Consistency)
- Let fonts unload: check a font out where it is used instead of holding every font in `FontService` for the whole run. (Features)

**Longer work**
- Load assets off the main thread, so a large first use doesn't stall a frame. (Features)

**Features**
- Rotation, scale, origin and flip when drawing
- Positional audio, panned and faded from the camera
- Pausing and resuming sounds, one at a time and when the game pauses
- Streamed songs for music
- Gamepad buttons and sticks for actions
- Rebinding actions while the game runs
- Overlap depth for collisions
- Circles and other collision shapes
- Animation events
- Text line limits by width, and word wrapping
- Camera shake
- Recent warnings and errors shown on screen in debug mode

The JSON options, exception types and abstract bases would bring Convention consistency and Architecture to 10. Transformed drawing and positional audio would add the most to Features.

## History

- 2027-01-01: Finished the small work list: locals for returned collections, clearer names, state in fields, sealed test classes, logged checks for missing text lines, collection entries and texture names, NaN-safe camera rotation, a game-clock cursor blink, logged failures in the last four services, one text editor per writable text, and a Mesa hash check in CI. 9.59 / 10.
- 2027-01-01: Fresh review. 9.3 / 10.
- 2027-01-01: Partial review of the camera manager's allowed-control check as an indexed loop, and `TextureRegionType` and `TextHighlightResultType` renamed to `TextureRegionMode` and `TextLineHighlight`, with `TextureRegionMode` saved by name. Debug runtime groups, a spatial index, sound pooling and cached reads stay deferred until a need shows. 9.7 / 10.
