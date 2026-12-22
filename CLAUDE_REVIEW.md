# Claude Review

Reviewed 2026-12-10, on `master` at `524976a` plus the changes later committed as `818d702`.

**Updated 2026-12-10** on `master` at `5b18c82`, which fixes four listed bugs: pre-render lists, duplicate runtime items, non-square composite images and incomplete `ToModel()`. Build, tests, coverage and size were re-measured. Only the changed code was re-read.

**Updated 2026-12-13** on `master` at `1f032d7`, which adds the asset service (`afdc446`, `ef75e6c`, `1f032d7`). Textures and fonts now load on first use and unload once nothing uses them, and the `Dispose` chain is gone. Build, tests, coverage and size were re-measured. Only the asset code and the claims it touches were re-read.

**Updated 2026-12-13** on `master` at `9b05bdf`, which adds engine modules (`62c027c`) and safe level saving (`9b05bdf`). Projects now plug into the engine through one `IEngineModule` each, `Engine._graphics` is now the `Graphics` property, and a wrong model mapping for `TileMapModel` was fixed. Build, tests, coverage and size were re-measured. Only the module and level-saving code was re-read.

**Updated 2026-12-14** on `master` at `c8e5656`, after a code quality pass. Style rules are now enforced in the build, all warnings are cleared and treated as errors, the service locator is gone from the services, and the `DrawLayer` bug is fixed. Build, tests, coverage and size were re-measured. Only the code that changed was re-read, and the scores below were revised for what changed.

**Basis:** a full build, the full test run with coverage, and a read of the main engine, UI, tiling and level editor code. Not every file was read line by line, and the level editor was only launched to confirm it starts, so nothing here judges how it looks or feels in use. Open bugs listed below were found by reading the code and were not reproduced.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings treated as errors |
| Tests | 552 passed, 0 skipped, 0 failed |
| Line coverage | Engine 69% (EngineTests), Common 46% (CommonTests), LevelEditor 42% (LevelEditorTests) |
| Size | About 25,200 lines of C#, about 7,700 of them tests |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 8.5 / 10 (was 8) |
| Code quality and consistency | 8 / 10 (was 7) |
| Correctness and robustness | 7.5 / 10 (was 7) |
| Testing | 7 / 10 |
| Documentation | 5.5 / 10 (was 5) |
| Performance | 6 / 10 |
| Level editor features | 4 / 10 |
| Build, tooling and repository | 6.5 / 10 (was 4) |
| **Overall (average)** | **6.6 / 10** (was 6.0) |

---

## 1. Architecture and design: 8 / 10

**Positives**
- Clear layering: `Engine`, then `Common`, then `LevelEditor`, with dependencies pointing one way.
- Services sit behind interfaces and are wired in readable composition roots, in dependency order.
- Disk models are separate from live objects (`ToModel()` / `GetXFromModel`).
- Asset lifetime is now handled by `AssetService`: assets load on first use, are tracked by weak holders and scopes, and unload on `Sweep`. Projects add their own asset types through `AssetRegistration` providers.
- The new UI (`UiNode`, `UiScreen`, `UiPointer`, `UiRenderer`) separates layout, input and drawing well, which is why it can be tested without a window.
- Projects now plug in through one `IEngineModule` each (`CommonModule`, `LevelEditorModule`) instead of seven separate hooks on `Engine`. Each module supplies its services, registrations and startup, the engine runs each phase in layer order, and `Program.cs` is now a short, readable list of modules. Module code uses `GetRequiredService`, so a missing dependency fails at startup with a clear message.
- The cursor, user interface and hover state services no longer depend on each other. `CursorControlComponent`, `UiService` and `UiTextInputControlContext` take their dependencies in their constructors, and `CommonModule` builds the cursor component once every service exists.
- A misspelled cursor updater name and two modules registering the same function name now stop startup with a message naming the cause, like a missing click handler does.

**Negatives**
- `GameServiceContainer` is still used as a service locator in the runtime draw managers and `Engine` itself. The module and mapper composition roots use it as intended.
- Click handlers and cursor updaters are still looked up by string name, though a wrong name now fails at startup.
- Content loading depends on registration order, which only a comment protects.

**Improve**
- Replace the remaining container lookups in the draw managers and `Engine`.
- Make the content loading order explicit, so it does not depend on registration order.

## 2. Code quality and consistency: 7 / 10

**Positives**
- A written style guide (`CLAUDE.md`) that the code follows, and an `.editorconfig` that makes the build enforce it: `this.` qualification, modifier order, accessibility modifiers, naming, namespace and using style, and unused usings. The build has no warnings and treats any new one as an error.
- Small, focused files, one type each, with descriptive names.
- Classes are sealed unless inherited, and tile and cursor collections can only be changed through their owners.

**Negatives**
- Small leftovers: the `pallet` texture asset keeps its old spelling, and `BaseContent/BaseContent/` and `IAmAContentExporter` do not follow the Feature/Models/Services layout.
- Five TODOs remain: how the cursor is loaded, LINQ in input handling, configurable font settings, texture region handling in `ImageService`, and the width and length calculation in `AreaService`.
- Nullable reference types are on in the test projects but off in all production projects. Turning them on is the largest cleanup left and would be hundreds of warnings in `Engine`. It is a safety and documentation gain with no performance benefit, so it can wait.

**Improve**
- Settle the remaining TODOs, fix the `pallet` spelling and move the `BaseContent` files.
- Turn on nullable reference types one project at a time, starting with `Common`, once the cheaper work is done.

## 3. Correctness and robustness: 7 / 10

**Positives**
- Saves go through a temporary file, so a failed save keeps the old level. Levels are stored in `Levels/` in the repository (or `%AppData%\Game\Levels` outside a source checkout), and a missing or corrupt level file loads as nothing instead of crashing. These were fixed after the 2026-12-13 update and are tested.
- Saving validates file names, asks before overwriting another level and restores the old name if the save fails.
- `RunTimeCollection` handles adds and removals made while it is being iterated, and is tested.
- Shared texture disposal is fixed. The `Dispose` chain was removed, and a texture stays loaded while any image using it is alive. `ContentAssetProvider` unloading nothing (backslash paths) was also fixed, with a test that loads real compiled content. Not yet checked on screen.
- Missing textures fall back to a visible debug texture instead of crashing.
- Service registration failures and missing click handlers now stop startup with a message naming the cause.
- Both previously skipped bugs are fixed: flag subscriptions ignore case, and offset sub-area outlines draw in the right place.
- Independent graphics now save their draw layer, and the draw layer passed to the service replaces the saved one when given.
- Overlaid pre-renders, re-added runtime items, non-square composite images and graphic serialization are fixed and tested. Resizing composite images, including the 3x3 editor buttons, now stretches only the middle. The buttons have not been checked on screen.
- `TileMapModel` was mapped to `GetTileFromModel` instead of `GetTileMapFromModel`. This was not on the list and was fixed with the move to modules.

**Negatives**
- The editor is a windowed app with no error dialog or log, so outside a debugger a startup failure just closes it.
- There is no logging in release builds, only `//LOGGING` placeholders and `Debug.WriteLine`.

**Improve**
- Add an error dialog or log file so a startup failure is visible outside a debugger.

## 4. Testing: 7 / 10

**Positives**
- 552 tests that run in seconds, all passing with none skipped.
- Good coverage of text editing, runtime managers, physics, serialization and UI layout.
- Consistent naming and structure.

**Negatives**
- Coverage is about two thirds of the engine and under half elsewhere.
- Little coverage of the level editor's interaction code, which is where user-facing bugs would show.
- No CI, so tests only run when someone remembers to.

**Improve**
- Add tests for save and load failures and for tile placement.
- Run build and tests on every push.

## 5. Documentation: 5 / 10

**Positives**
- XML comments on nearly every member, including the user interface nodes and renderer, which had many gaps. Overrides use `inheritdoc`, and the compiler now checks that the comments match the code.
- Boilerplate `Initializes ...` remarks are removed and the stale summaries are fixed.
- `CLAUDE.md` explains the conventions and solution layout.
- The better comments explain why, such as the notes in `UiPointer` and `UiRenderer`.

**Negatives**
- No README: nothing says what the project is, how to build or run it, or what the controls are (F1 toggles debug, tilde quits).
- Many comments still only restate the name, such as "Gets or sets the ..." on trivial properties.

**Improve**
- Add a README.
- Remove boilerplate comments as files are touched, which the style guide now allows.

## 6. Performance: 6 / 10

**Positives**
- UI layout only runs when something changes.
- UI images are cached per node.
- Nothing suggests a problem at the current map sizes. No profiling was done.

**Negatives**
- Input handling allocates several lists and LINQ closures every frame (already a TODO).
- Every tile in a map is drawn, whether or not it is on screen.
- Holding the left button creates a new tile object every frame, even over the same cell.

**Improve**
- Skip placement when the cell already holds that tile.
- Draw only visible tiles once there is a camera.
- Profile before doing anything more.

## 7. Level editor features: 4 / 10

**Positives**
- Create, paint, save, load and unload all exist, with a tile grid, cursor preview and overwrite confirmation.

**Negatives**
- No way to erase a tile.
- No undo or redo.
- No camera panning or zoom, so maps are limited to the window.
- Painting always goes to layer 1.
- The background grid is sized when a scene opens and does not follow window resizing.

**Improve**
- Add erase first, then undo, then a camera, then layer selection.

## 8. Build, tooling and repository: 4 / 10

**Positives**
- Clean solution that builds from the command line with no warnings.
- `.editorconfig` encodes the style guide and the build enforces it. `Directory.Build.props` holds the shared settings and turns warnings into errors.
- `Directory.Packages.props` pins MonoGame and the test packages in one place, and the `mgcb` tool manifests match the MonoGame version.
- `.gitattributes` fixes the line endings of source files, and there is a thorough `.gitignore`.

**Negatives**
- No CI or license file.
- The tool manifests are repeated in three project folders.
- The font files are committed without any license text. Check their terms before sharing the project.
- Many older commit messages are vague ("Fix", "some more UI changes").

**Improve**
- Add a GitHub Actions workflow so the build and tests run on every push.
- Share one tool manifest between the projects.

---

## Checklist: what Claude can do to raise the score

### First: protect your work
- [x] Save levels through a temporary file so a failed save keeps the old one (Correctness)
- [x] Move saved levels out of `bin`, and copy the existing ones across (Correctness)
- [x] Handle corrupt or missing level files without crashing (Correctness)

### Second: fix known bugs, each with a test
- [x] Overlaid pre-renders going to the wrong list (Correctness)
- [x] Duplicate items in `RunTimeCollection` (Correctness)
- [x] Non-square composite images (Correctness)
- [x] Shared texture disposal (Correctness)
- [x] Save the draw layer of independent graphics (Correctness)
- [x] The two skipped tests (Correctness, Testing)
- [x] Report service registration and missing click handler errors at startup (Correctness, Architecture)
- [x] Finish the incomplete `ToModel()` methods (Correctness)

### Third: cheap wins
- [ ] Write a README (Documentation)
- [x] Clear the 14 build warnings, then treat warnings as errors (Tooling)
- [ ] Add a GitHub Actions build and test workflow, if the repository is on GitHub (Tooling, Testing)
- [x] Add `.editorconfig` and `Directory.Build.props`, and pin package versions (Tooling, Code quality)
- [x] Seal classes, fix identifier typos and delete commented-out code (Code quality)
- [x] Make the public underscore collections read-only from outside (Code quality)
- [x] Enforce the style guide in the build and fix what it found (Code quality)
- [ ] Settle the five remaining TODOs, fix the `pallet` spelling and move the `BaseContent` files (Code quality)

### Fourth: features
- [ ] Erase tiles
- [ ] Undo and redo
- [ ] Camera pan and zoom, drawing only visible tiles
- [ ] Layer selection
- [ ] Resize the background grid with the window

### Fifth: longer work
- [x] Break the cursor / UI / hover dependency cycle and remove the service locator from the services (the draw managers and `Engine` still use it)
- [ ] Turn on nullable reference types project by project
- [ ] Add logging to replace the `//LOGGING` placeholders
- [ ] Raise test coverage, especially for the level editor

The first three groups are mostly done and took the overall score from 6.0 to 6.6. The README, CI and the remaining TODOs would take it to about 7, and the feature and longer work to around 7.5.

Choosing a license and checking the font terms are decisions only you can make, so they are not on the checklist.
