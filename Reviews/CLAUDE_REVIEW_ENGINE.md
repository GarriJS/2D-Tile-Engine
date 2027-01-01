# Claude Review: Engine

`Engine` is the core of the game: start-up and modules, assets, disk models, the update and draw loop, graphics and text, input and text editing, the camera, areas and collisions, audio, and debugging and logging. This review covers `src/Engine` and its tests in `src/Tests/Mocks/EngineTests` and `src/Tests/Integration/EngineIntegrationTests`.

**Basis:** a full read of every source folder, with XML docs checked by sampling rather than one by one, and a fresh read of the named types, collision types and audio code; a full solution build; and the full test run with coverage. The unit tests were read only for structure and to check whether a finding is covered. The engine ran in a window only through the integration tests on the development machine, where the audio tests played sound; whether CI has an audio device was not checked. The game itself was not played, and the opt-in frame scenario was not re-run, so the frame times below were not re-measured.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings as errors and nullable reference types on |
| Tests | 910 unit tests passed; 26 integration tests passed and 1 skipped (the opt-in frame scenario); 0 failed |
| Coverage | 88.4% of lines and 88.4% of branches from the unit tests; the integration tests alone cover 41.8% of lines and 28.5% of branches |
| Size | 14,442 lines of C# in 236 files, plus 12,948 lines of unit tests in 130 files and 2,216 lines of integration tests in 25 files |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 9.75 / 10 |
| Code quality and consistency | 10 / 10 |
| Correctness and robustness | 9.5 / 10 |
| Testing | 9.75 / 10 |
| Documentation | 10 / 10 |
| Performance | 9.25 / 10 |
| Build, tooling and repository | 10 / 10 |
| Convention consistency | 8 / 10 |
| Features | 8 / 10 |
| **Overall (average)** | **9.36 / 10** |

---

## 1. Architecture and design: 9.75 / 10

**Positives**
- The engine depends on nothing else in the solution. A game plugs in one `IEngineModule` per layer, and container lookups happen only in composition roots (`ServiceInitializer`, `ModelMapper`, `AssetRegistrationMapper`).
- Start-up runs in clear phases: configure, register, initialize components, load content, prepare, start modules. Every service is prepared before any module starts, so game code never meets a half-set-up service. `ServiceLifecycleOrder` reads each service's constructor and runs a service before the services it depends on, so the order of the registration list can't cause a phase bug.
- `RunTimeCollection` is the one place that keeps things by layer or order. It handles adds, removes and layer changes during a visit. The update manager, both draw managers and the debug runtimes all use it.
- `RuntimeDrawManager` holds the shared drawing code, and `RuntimeWorldDrawManager` and `RuntimeOverlaidDrawManager` only supply their transform and visible area.
- Collision detection loops over `IAmACollisionArea.SimpleCollisionAreas`, so any collision area made of rectangles works. One project rule (a named `Func<CollisionContext, bool>`) decides which overlaps count, and the engine only passes collision types to it.
- Model processors (`ModelProcessor.For<TModel, TResult>`), asset registrations (`AssetRegistration.For<TAsset>`) and module functions (`FunctionGroup<T>`) are typed. The compiler checks each one, and duplicates fail at start-up.
- Asset types (`IAmAAsset`) and content kinds (`IAmAContentKind`) are interfaces with one class per type or kind. Each content kind names its folder once.
- Areas are only geometry. Drawing one goes through an `AreaOutline` that holds the layer and color.
- The debug runtimes are in the loops only while the debug flag is on, so anything added to them shows only in debug mode.
- Disk models are only data. Graphics are measured and sized only as live objects, so a composite image is sized in one place.
- An animation keeps its random state as plain data (`Animation.RandomState`, stepped by `XorShiftRandom`), so it holds no service, can be built by hand, and never changes another animation's timings. `AnimationService` seeds it from `IRandomService`.
- An asset carries no name of its own (`IAmAAsset` has no members), so nothing can rename a loaded asset.
- Identifiers the game defines and the engine only compares (`CollisionType`, `AudioTrackType`, `SoundCueType`) derive from one `NamedType` record. Value equality lets a value rebuilt from its saved name equal the game's shared instance, and disk models save only the name.
- Audio separates choosing from playing. Each sound answers `IAmASound.TryGetSoundToPlay`, so `AudioService` has no type checks and a game's own sound kind plays without changes. Tracks are defined by the game, and `SoundVariants` keeps its random state as data, as animations do.

**Negatives**
- `SoundPlayback.Instance` has a public setter. The audio service owns and disposes the instance, but game code can replace it, which leaves the old instance playing and never freed, or change its volume, which the next track change overwrites.

**Improve**
- Make `SoundPlayback.Instance` read-only outside the engine.

## 2. Code quality and consistency: 10 / 10

**Positives**
- Most code follows the style guide closely: injected field blocks, `this.` everywhere, constant-left comparisons, `<inheritdoc />` on implementations, and calls resolved into locals before returns.
- Files are named after their types, folders follow the `Feature/Kind` rule, and public constants use `UPPER_SNAKE_CASE` get-only properties, with read-only lists (`KeyboardHelper.SHIFT_KEYS`).
- Shared geometry lives in `AreaGeometry`, and areas, sub areas and collision areas all use it.
- Classes are small and single-purpose. The text editor is split into movement, deletion, insertion and wrapping steps.
- Model-building services fail the same way: they check the built type and throw a logged exception that names the model and the type asked for (`AreaService`, `CollisionService`, `GraphicTextService`, `ImageService`, `SoundService`). Their private helpers share the public `GetXFromModel` naming.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 3. Correctness and robustness: 9.5 / 10

**Positives**
- Start-up fails early and clearly for missing loading instructions, a missing or mistyped collision rule, duplicate processors, colliding disk model names and bad controls files.
- Animations (including triggered animations with fewer than two frames), composite images and tiled texture regions are checked when built from their models, so bad data fails at load, not during play. A model that can't be built throws, and the reason is logged first through `ILoggingService.LogAsError`.
- `RunTimeCollection` stays consistent when the visited action throws, and records each model's key so it can always be removed.
- The camera's zoom limits can't cross or drop to zero, its zoom ignores NaN, and its task queue caps how many tasks finish in one frame.
- Logging never blocks the game. Lines go through a bounded queue to a background writer, dropped lines are counted, and the log is flushed on crash and on exit.
- `ModelSerializer.Serialize` writes to a temporary file and moves it over the old one, so a failed save doesn't corrupt the old file.
- Text editing keeps line breaks where they belong when lines join: Delete, backspace and deleting a selection take the break of the last joined line, and a joined line over the character limit wraps onto the next line.
- Every cut to whole pixels goes through `VectorExtensions.ToPixelPoint` and `ToPixelRectangle`, which round down and round each edge, so negative coordinates land on the right pixel and touching areas still touch.
- The engine disposes the drawing service's sprite batch and pixel texture on exit, before the graphics device goes, and stops and frees every playing sound.
- Bad sound models fail at load: a missing sound effect name, track or registered sound effect, empty variants, a repeated cue, or a cued sound inside a cued sound. Playing never throws: a sound with nothing to play, a track that was never added and a full track are logged, and the sounds already playing carry on.

**Negatives**
- A `Simple` texture region draws at its texture box size but reports its display area as its `Dimensions`. When the two differ, an `IndependentGraphic` culls against the wrong bounds and can disappear while part of it is still on screen.
- `IJsonService.GetJsonFilePath` trusts the file name. A name with `..` or a path separator reaches outside the folder unless the caller checks `IsValidFileName` first.
- `CollisionService` builds a `CollisionType` from whatever name a collision area model has. A model with no collision type loads with a null name instead of failing at load, and then matches no collision type the game declares.

**Improve**
- Make a `Simple` region's dimensions its texture box size, and have the JSON service reject file names that aren't valid.
- Reject a collision area model with no collision type name, with a logged error, as `SoundService` does for a sound with no track.

## 4. Testing: 9.75 / 10

**Positives**
- 910 unit tests, all passing, covering 88.4% of lines and 88.4% of branches.
- `EngineIntegrationTests` runs the real engine once, with a real window and graphics device. It checks the whole start-up sequence against a recording module. It checks drawing by rendering offscreen and reading the pixels back: rectangles, stretched images, the camera transform, composite images at several sizes, debug mode, the FPS and TPS counters, and text with its editing cursor. A font built in code, with every glyph a solid block, makes text checkable pixel by pixel. Each drawing test saves a screenshot.
- Together the two suites close the unit tests' gaps. `DrawingService` (0% from unit tests) is 90% covered, `WritingService` 100%, `ServiceInitializer` 100%, `Engine` 90% and `DebugService` 98%.
- They run in CI on Mesa's llvmpipe software OpenGL, and CI sets `ENGINE_REQUIRE_GRAPHICS_DEVICE`, so a broken graphics device fails the run instead of skipping it.
- Audio is split so most of it needs no audio device: each sound's choosing, sound building and `AudioService`'s logging paths are unit tests, and the integration tests play real sounds to check the voice limit, track volume and mute, and `Stop`. They skip when the machine has no audio device.
- `RunTimeCollection`, collisions, the camera and its tasks, input state, text editing (including joins of soft-wrapped lines), animation timing from a seeded random state, assets, functions, start-up order and logging have focused tests, including changes during a visit and failure paths.
- Tests that need a `Game` share one through a fixture, and shared test helpers are written once.

**Negatives**
- Neither suite covers `AudioService.SetMasterVolume`, a sound that finishes on its own (every test stops its sounds), or disposing the service with sounds still playing.
- The other least-covered classes are `SimpleImage` (64%), and `FreeMovementCameraTask` and the debug runtimes (74–75% with both suites).

**Improve**
- Add integration tests for the master volume, a short sound that finishes and is cleared out, and disposing with sounds playing.

## 5. Documentation: 10 / 10

**Positives**
- Every member has XML docs, checked by the compiler.
- Type summaries say what the type is for. Overlapping services say how they differ, and models say what they stand for (`Position` is an object so owners and areas can share it).
- The important types explain why: `RunTimeCollection`, `ServiceLifecycleOrder`, `ICollisionService`, `IHaveDrawables`, `IDebugService`, `CameraManager` and `LoggingService`.
- Contract members say what their results mean and when they fail. `IRuntimeDrawService` says adding twice does nothing and changes during a draw are safe. `Camera.MinimumZoom` explains how the limits push each other. `TextureRegionType.Simple` says it ignores the display area.
- Inline comments explain non-obvious choices, such as the forward-slash content paths, the whole-pixel camera offset and the indexed loops that avoid allocations.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 6. Performance: 9.25 / 10

**Positives**
- Frames are measured. The frame scenario in `EngineIntegrationTests` runs real frames in a Release build and writes a report. Its last report, from the development machine, put an empty 320×180 scene at about 0.23 ms a frame and about 820 bytes allocated, and neither that scene nor a 10,000 tile scene ran the garbage collector in 600 frames.
- World drawing is culled. The world draw manager puts the camera's visible area on `DrawContext` once per draw, and independent graphics, area outlines and drawable rectangles skip themselves when off screen. A tiled texture region draws only the repeats that overlap the visible area, so a large tiled background costs only what is on screen.
- Collision checks, key reads and control state queries allocate nothing per frame, using indexed loops and a reused key buffer. The runtime managers and debug runtimes visit their collections with static actions and state (`RunTimeCollection.ForEachActive<TState>`), so they allocate no closure, and outlines are drawn as four rectangles without an iterator.
- `CompositeImage.Dimensions` is worked out when the regions are set or resized, so culling reads it for free.
- Assets unload once nothing uses them, and holder lists prune themselves.

**Negatives**
- Culling visits every drawable to check it. A spatial index would fix that, but isn't worth it at the sizes measured.
- Each frame builds a new `ControlState` and four lists, and each visit of a `RunTimeCollection` walks a `SortedDictionary`, whose enumerator allocates a stack. The last measurement put the per-frame allocation under 1 KB.
- `AreaCollection.Width`, `Height`, `TopLeft` and `Bounds` each loop over the sub areas on every read. `Camera.Transform` and `Camera.VisibleArea` rebuild the matrix on every read, and `VisibleArea` also inverts it.
- `CameraManager.ApplyControls` calls LINQ `Contains` on an `IReadOnlyList` every frame.
- Collisions have no broad phase. This is by design: callers pass only nearby owners.
- Each sound played creates a new `SoundEffectInstance` and `SoundPlayback`. A finished sound's instance is only freed when its track next plays or changes volume, so a track that goes quiet keeps its last instances until then.

**Improve**
- Reuse the control state's lists between frames, and keep the runtime collections' keys in a structure whose visit doesn't allocate.
- Leave the uncached reads until a scenario shows them.
- Clear finished sounds on every track whenever any sound plays, and pool instances if sound-heavy scenes show the allocations.

## 7. Build, tooling and repository: 10 / 10

**Positives**
- Builds with no warnings, with warnings as errors and nullable reference types on, and `.editorconfig` enforces much of the style guide in the build.
- GitHub Actions builds, checks formatting with `dotnet format --verify-no-changes`, and runs both test suites on every push and pull request.
- Package versions are pinned in one place, with one shared tool manifest. Test output folders are ignored.
- The code is under the MIT License, in `LICENSE` at the repository root.

**Negatives**
- None found.

**Improve**
- Nothing at this score.

## 8. Convention consistency: 8 / 10

**Positives**
- `CollisionType`, `AudioTrackType` and `SoundCueType` all follow the `NamedType` pattern the same way: a one-line sealed record, the name saved in the disk model, and the record rebuilt by the service on load.
- Every engine service with per-frame work is a game component named `...Manager`, in a `Managers/` folder, behind an `I...Service` contract, with its order in `ManagerOrderConstants`.
- The update manager, both draw managers and both debug runtimes keep their members in a `RunTimeCollection` and share the same add, remove and change-order methods.
- Audio has no `Update`, and that is right. The update and draw managers hold things that need work every frame, and a sound played is a one-off event, so `AudioService` is an immediate service like `DrawingService`. Finished sounds are cleared when a track next plays or changes volume, before the voice limit is checked, so the limit stays correct without a per-frame tick. This is the same catch-up-on-use idea that lets `Animation` advance inside `Draw`. The service should become an `AudioManager` when positional audio needs per-frame panning.
- Sounds choose and the service plays (`IAmASound.TryGetSoundToPlay`), the same split graphics have: the polymorphic choice sits on the model, and the state (tracks, voices, instances) stays in the service.
- Identifiers that look like named types but aren't stay as they are, for good reasons: asset names (`TextureName`, `FontName`, `SoundEffectName`) are open-ended keys into the asset registry, function names such as `EngineSettings.CollisionRuleName` are keys into `IFunctionService`, and content kinds are types used as generic tags that carry a folder.

**Negatives**
- Action names don't use the `NamedType` pattern. `ActionControlConfiguration.ActionName` is a `string`, and `ControlState.ActionNameIsFresh`, `ActionNameIsActive` and `ActionNameIsActiveForGivenTime` compare strings, so a mistyped action name compiles and silently never fires.
- Game state flags are strings too. Every `IGameStateService` member takes a `string flagName`, and `DebugConstants.DEBUG_FLAG_NAME` is a string constant. The flags are compared ignoring case, which a `NamedType` record does not do, so moving them needs a decision on case.
- Building live objects from disk models is done four ways: an `if`/`else` chain (`SoundService`, `ImageService`), a `switch` statement (`CollisionService`, `AreaService.GetAreaFromModel`), a `switch` expression (`GraphicTextService`, `AreaService.GetSubAreaFromModel`, `AnimationService`), and `IModelProcessingService` (only `GraphicService`).
- `GetXFromModel` methods treat a null model differently. `IGraphicService.GetGraphicFromModel` and the `IGraphicTextService` methods accept null and return null, while sound, image, area and collision throw. `CollisionService.GetCollisionAreaFromModel` also skips the `ArgumentNullException.ThrowIfNull` the others make.
- Disposal is kept by hand. `ServiceInitializer.StartServices` collects configurables, loadables and preparables from their phase interfaces, but `Engine.Dispose` names the drawing, audio and logging services one by one, so a new disposable service is easy to forget.
- The random state seed is written out twice, as `unchecked((uint)this._randomService.GetRandomInt(int.MinValue, int.MaxValue))` in both `AnimationService` and `SoundService`.
- The update and draw runtimes don't match. Draw has `IHaveDrawables` with `AddDrawableGroup` and `RemoveDrawableGroup`, update has no group, and `DebugDrawRuntime` and `DebugUpdateRuntime` copy the manager methods without the group ones.
- `ActionControlModel` saves keys and mouse buttons as `int[]`, converted back by `ActionControlService.ToEnumValue`, while other saved enums use `JsonStringEnumConverter<T>`. `MouseButtonTypes` has no converter attribute.
- Some names break the project's scheme: `IWritingService.Draw` beside `IAmSubWritable.Write`; `IAmGraphicText` without the "A" of `IAmAGraphic`, `IAmAImage` and `IAmAArea`; `ControlContext.ProcessControlState` beside `IAmAControlContextComponent.ConsumeControlState`; and `MouseButtonTypes`, which is plural and whose `Types` ending clashes with the `XType` names kept for named types (`TextureRegionType` and `TextHighlightResultType` clash more mildly).
- `Core/Files/Models/Contract/` is the one singular `Contract` folder, so `ICanBeSerialized` lives in `Engine.Core.Files.Models.Contract`.
- Member order drifts in a few types: `DebugDrawRuntime` and `DebugUpdateRuntime` put the `required` property above the private field, `Camera` puts `SmallestZoomLimit` between its properties, and `ControlManager` mixes private helpers among its public members.

**Improve**
- Add an `ActionType` named type for actions, with `ControlState` taking it, and save keys and mouse buttons by name at the same time.
- Decide whether game state flags become a `GameStateFlagType` with exact matching.
- Use one way to build live objects from models: a `switch` expression for closed engine hierarchies, and `IModelProcessingService` only where modules add their own types. Pick one null rule for `GetXFromModel`.
- Collect every `IDisposable` service in the lifecycle order and dispose them in `Engine.Dispose`, add an `IRandomService` method for a random state seed, and give updateables groups to match drawables.
- Fix the names, the `Contract` folder and the member order.

## 9. Features: 8 / 10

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
- Settings (window, quit and debug keys, background color, log folder and level, collision rule) are in one `EngineSettings`.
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
- Sound effects load from each content manager's `SoundEffects` folder, like textures and fonts.

**Negatives**
- Song assets have no content provider and nothing that uses them.
- Loading is synchronous, so a large first use stalls the frame. Sweeping is manual (`Sweep`, `CollectAndSweep`), so nothing unloads unless the game asks.
- A holder can't release an asset early. It is held until the holder is collected, and `FontService` holds every font for the whole run.

**Improve**
- Add a song provider when music needs streaming.

### Disk models and serialization: 8 / 10

Everything saveable has a disk model, and typed processors turn models into live objects. Disk model types are found by assembly and saved with a type name, and name clashes fail at start-up.

**Positives**
- Processors are typed and unique, and a mismatch names the model and the expected type.
- Live objects save themselves through `ToModel()`, and saves are written safely through a temporary file.

**Negatives**
- Processors match the exact model type only, so a subclass of a model needs its own processor.
- Controls files store keys and mouse buttons as numbers, so they are hard to read and edit by hand.
- `AreaCollectionModel` saves a width and height that loading ignores.

**Improve**
- Fall back to the nearest base type's processor when there is no exact match.
- Save keys and mouse buttons by name.

### Updating and drawing: 9 / 10

Updateables run by update order and drawables by draw layer, in a world pass through the camera and an overlay pass on the screen above it. Drawable groups let each part of something sit on its own layer.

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
- Nothing can be drawn rotated, scaled or flipped: `IDrawingService.Draw` takes only a position, source rectangle and color.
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
- The viewport follows the window each frame, so a resized window keeps the camera centred.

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

- Collision types are named types, so a rule compares them against the game's shared instances with `==`.

**Negatives**
- Only axis-aligned rectangles; no circles or other shapes.
- Collisions are found but not resolved; pushing things apart is left to the game.

**Improve**
- Add a helper that gives the overlap depth of a collision, which resolution needs.

### Debugging and logging: 8 / 10

A debug key toggles a debug flag, which shows FPS and TPS counters, one line of the debug font apart. While the flag is on, debug runtimes in the world and the overlay draw and update anything that opts in. Logging writes to the debugger and to a file per run, keeping the last five.

**Positives**
- Logging never stalls the game and survives a crash.
- Anything can opt into debug drawing or updating through small interfaces, and it shows only in debug mode without checking the flag itself.

**Negatives**
- There is no on-screen log or console.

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

**Small**
- Reject a collision area model with no collision type name, with a logged error. (Correctness)
- Add integration tests for `SetMasterVolume`, a sound that finishes on its own, and disposing the audio service with sounds playing. (Testing)
- Clear finished sounds on every track whenever any sound plays. (Performance)
- Add an `IRandomService` method that gives a random state seed, and use it in `AnimationService` and `SoundService`. (Consistency)
- Collect every `IDisposable` service in the lifecycle order and dispose them from `Engine.Dispose`, in place of the hand-kept list. (Consistency)
- Add `ArgumentNullException.ThrowIfNull` to `CollisionService.GetCollisionAreaFromModel`, and put the `DebugDrawRuntime`, `DebugUpdateRuntime`, `Camera` and `ControlManager` members in order. (Consistency)

**Needs the user**
- Have modules register their content kinds, so start-up can warn about a linkage whose content folder no kind reads. The engine only meets a kind as a type argument today, so it has no list to check against. (Features)
- Make a `Simple` texture region's dimensions its texture box size, which changes what resizing a simple image does. (Correctness)
- Have `IJsonService.GetJsonFilePath` reject file names that `IsValidFileName` refuses, instead of leaving the check to callers. (Correctness)
- Make `SoundPlayback.Instance` read-only outside the engine, so game code can't replace an instance the audio service owns. (Architecture)
- Fall back to the nearest base type's processor when a model type has no processor of its own. (Features)
- Add an `ActionType` named type for actions and have `ControlState` take it instead of action name strings. (Consistency)
- Save keys and mouse buttons by name in controls files, which changes the file format; best done with `ActionType`. (Features, Consistency)
- Decide whether game state flags become a `GameStateFlagType`, which would match names exactly instead of ignoring case. (Consistency)
- Pick one way to build live objects from disk models and one rule for null models in `GetXFromModel`. (Consistency)
- Rename `IAmGraphicText`, `MouseButtonTypes`, `IWritingService.Draw` and `IAmAControlContextComponent.ConsumeControlState`, and the `Core/Files/Models/Contract` folder, to fit the naming scheme. (Consistency)
- Give updateables groups, to match `IHaveDrawables`, and add the group methods to the debug runtimes. (Consistency)
- Let fonts unload: check a font out where it is used instead of holding every font in `FontService` for the whole run. (Features)

**Longer work**
- Reuse the control state's lists between frames, double-buffered so the prior state stays valid. (Performance)
- Keep the runtime collections' keys in a structure whose visit doesn't allocate, in place of the `SortedDictionary`. (Performance)
- Load assets off the main thread, so a large first use doesn't stall a frame. (Features)

**Features**
- Positional audio, panned and faded from the camera
- Pausing and resuming sounds, one at a time and when the game pauses
- Streamed songs for music
- Rotation, scale, origin and flip when drawing
- Gamepad buttons and sticks for actions
- Rebinding actions while the game runs
- Overlap depth for collisions
- Circles and other collision shapes
- Animation events
- Text line limits by width, and word wrapping
- Camera shake
- Recent warnings and errors shown on screen in debug mode

The small items and the Correctness, Architecture and Consistency items that need the user would bring every category but Performance and Features to 10. Transformed drawing and positional audio would add the most to Features.

## History

- 2027-01-01: Start-up phase interfaces renamed to `IConfigure`, `ILoadContent` and `IPrepare`, and preparing moved before the modules start, so the collision rule is found before any start-up code runs. 9.36 / 10.
- 2027-01-01: Added the Convention consistency category from a pass over the engine's patterns: named types, building from models, disposal, the update and draw runtimes, naming, and why audio has no `Update`. 9.36 / 10.

- 2027-01-01: Partial review of named types (collision types as `NamedType` records) and the new audio: tracks, simple sounds, variants and cued sounds, sound effect content, and `GetXFromModel` naming for private model helpers. 9.53 / 10.
- 2026-12-31: Small fixes: NaN zoom ignored, a null independent graphic model and one-frame triggered animations rejected, the TPS counter placed by the font's line spacing, a warning when a module replaces the start-up control context, and no per-frame closures or outline iterators. 9.57 / 10.
- 2026-12-31: Work list filled in from a second look at the code, which found five robustness gaps and the TPS counter overlap. 9.5 / 10.
- 2026-12-31: Tiled texture regions draw only their repeats inside the camera's visible area. 9.56 / 10.
- 2026-12-31: Animations keep their random state as data, `KeyboardHelper` settings are read-only `UPPER_SNAKE_CASE` properties, disk models hold no sizing logic, and assets carry no name. 9.53 / 10.
- 2026-12-30: Small fixes: line joins in text deletion keep the right break and wrap over-long lines, composite model height, zoom limits kept above zero, the image type checked and logged in `ImageService`, `IImageService` failures documented, and style fixes; 15 tests added. 9.38 / 10.
- 2026-12-30: Fresh review. 9.05 / 10.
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
