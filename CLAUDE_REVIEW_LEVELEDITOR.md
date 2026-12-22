# Claude Review: LevelEditor

Fresh review on 2026-12-14, on `master` at `223cf5d`. It covers `src/LevelEditor` and its tests in `src/LevelEditorTests`. The earlier review was used only as a pointer to where to look, and its scores were not carried over. The other projects have their own reviews: `CLAUDE_REVIEW_ENGINE.md`, `CLAUDE_REVIEW_COMMON.md` and `CLAUDE_REVIEW_BASECONTENT.md`.

**Basis:** a full build, the full test run with coverage, and a read of `Program.cs`, scene editing, tile placement, saving and loading, and the level folder logic. The editor was not launched for this review, so nothing here judges how it looks or feels in use. Bugs listed below were found by reading the code and were not reproduced.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings treated as errors |
| Tests | 29 passed, 0 skipped, 0 failed (LevelEditorTests) |
| Coverage | 42% of lines, 19% of branches |
| Size | About 2,200 lines of C#, plus about 600 lines of tests |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 7 / 10 |
| Code quality and consistency | 7 / 10 |
| Correctness and robustness | 6.5 / 10 |
| Testing | 5 / 10 |
| Documentation | 5 / 10 |
| Performance | 6 / 10 |
| Features | 4 / 10 |
| Build, tooling and repository | 6.5 / 10 |
| **Overall (average)** | **5.9 / 10** |

---

## 1. Architecture and design: 7 / 10

**Positives**
- `Program.cs` is short and readable: content, then the modules in layer order, then run.
- `LevelEditorModule` checks at startup that every click handler name used by the user interface has a handler.
- Saving, level folders and panels are separate services, each with one job.

**Negatives**
- `SceneEditService` takes twelve dependencies and handles scenes, controls, panels, the background grid, cursors and asset sweeping. It is the place most future features would land.
- `AddTileComponent` is created in `SceneEditService.LoadContent`, so anything that touches it earlier gets null.
- The editor's state is spread across `EditorState`, `SceneEditService.CurrentScene` and the cursor component, with no single place to see what is selected.

**Improve**
- Split the background grid and cursor handling out of `SceneEditService` before adding erase, undo or a camera.

## 2. Code quality and consistency: 7 / 10

**Positives**
- Follows the style guide, and the build enforces it.
- Small, focused files with descriptive names.

**Negatives**
- Magic values in the scene code: new maps are named "Test TileMap", painting always goes to layer 1, and the grid texture name and its 320 pixel size are written inline.
- New tile maps get draw layer 1 (`SceneEditService`) but loaded ones get draw layer 0 (`TileService`).
- `LevelEditorUiFactory` refers to the `pallet` texture by its misspelled name (the asset lives in `BaseContent`).
- Nullable reference types are off.

**Improve**
- Move the map defaults, paint layer and grid settings into constants, and use the same draw layer for new and loaded maps.

## 3. Correctness and robustness: 6.5 / 10

**Positives**
- Saving is careful. It validates the name, asks once before overwriting a different level, writes through a temporary file, and puts the old name back if the save fails. The save dialog shows "Save failed" instead of failing silently.
- Levels are kept next to the source folder when running from a checkout, or in a user folder otherwise. A missing or corrupt level file loads as nothing.

**Negatives**
- Errors after the file is read are not caught. `LoadTileMapModel` catches bad JSON, but building the map (`GetTileMapFromModel`) happens outside that handler. A file with an invalid composite image throws from the click handler and closes the editor.
- A level that fails to load does nothing visible. The button just does not respond.
- The editor is a windowed app with no error dialog or log file, so outside a debugger any crash just closes it. Load and save problems only go to `Debug.WriteLine`.
- Tiles whose graphic cannot be saved are lost on save (see the Common review). The editor does not warn about this.

**Improve**
- Wrap the whole load, model and map together, and show a message when it fails.
- Add a top-level exception handler that writes a log file and shows the error.

## 4. Testing: 5 / 10

**Positives**
- 29 tests, all passing with none skipped.
- Saving and loading are tested well, including invalid names, write failures and corrupt files.
- The level folder logic and the startup click handler check are tested.

**Negatives**
- 42% of lines and only 19% of branches.
- No tests for the save dialog flow in `SceneCursorInteractionService` (overwrite confirmation, restoring the name on failure), which is where the save logic actually lives.
- No tests for tile placement in `AddTileComponent`.
- No CI (solution-wide).

**Improve**
- Test the save dialog flow and tile placement.

## 5. Documentation: 5 / 10

**Positives**
- XML comments on nearly every member, checked by the compiler.

**Negatives**
- No README: nothing says how to build or run the editor, where levels are saved, or what the controls are (F1 toggles debug, tilde quits).
- Many comments only restate the name, and `SetCurrentScene` has an empty `<param>` tag.

**Improve**
- Add a README with the build steps, the controls and where levels are saved.

## 6. Performance: 6 / 10

**Positives**
- Nothing is slow at the current map sizes, and unloading a scene frees its textures.

**Negatives**
- Holding the left button creates a new tile, a new image and a new texture checkout every frame, even over the same cell. The texture's holder list grows by one each frame until the scene is unloaded (see the Engine review).
- The background grid is a single tiled image sized to the window, redrawn in full every frame.

**Improve**
- Skip placement when the cell already holds the same graphic.

## 7. Features: 4 / 10

**Positives**
- Create, paint, save, load and unload a level, with a tile grid, a snapping cursor preview, a spritesheet picker and overwrite confirmation.

**Negatives**
- No way to erase a tile.
- No undo or redo.
- No camera panning or zoom, so a map can be no bigger than the window.
- Painting always goes to layer 1, and there is no way to pick or show layers.
- The background grid is sized when a scene opens and does not follow window resizing.
- No way to rename or delete a saved level from the editor.

**Improve**
- Add erase first, then undo, then a camera, then layer selection.

## 8. Build, tooling and repository: 6.5 / 10

**Positives**
- Builds with no warnings, and warnings are errors (`Directory.Build.props`).
- Saved levels live in the repository's `Levels/` folder, so they are versioned with the code.

**Negatives**
- No CI or license file (solution-wide).
- The `mgcb` tool manifest in `LevelEditor/.config` is repeated in `Engine` and `BaseContent`.

**Improve**
- Add a GitHub Actions workflow that builds and tests on every push.
- Share one tool manifest between the projects.

---

## Checklist: what Claude can do to raise the score

### First: protect your work
- [ ] Catch errors while building a loaded map, and show a message (Correctness)
- [ ] Add a top-level error handler with a log file (Correctness)

### Second: cheap wins
- [ ] Write a README with build steps, controls and the level folder (Documentation)
- [ ] Skip placing a tile the cell already has (Performance)
- [ ] Move the magic values into constants and use one draw layer for maps (Code quality)
- [ ] Test the save dialog flow and tile placement (Testing)

### Third: design
- [ ] Split `SceneEditService` before adding features (Architecture)

### Fourth: features
- [ ] Erase tiles
- [ ] Undo and redo
- [ ] Camera pan and zoom
- [ ] Layer selection
- [ ] Resize the background grid with the window
- [ ] Rename and delete saved levels

Features are what hold the editor back most. The first two groups would take it to about 6.5, and erase, undo and a camera to about 7.
