# Claude Review: LevelEditor

`LevelEditor` is the windowed tool for building levels: create, paint, save, load and unload tile maps, with a spritesheet picker, a background grid and a camera that pans. This review covers `src/LevelEditor` and its tests in `src/Tests/Mocks/LevelEditorTests`.

**Basis:** a full build, the full test run with coverage, and a read of `Program.cs`, `LevelEditorModule`, scene editing, tile placement, the spritesheet picker, saving and loading, and the level folder logic. The editor was not run, so nothing here judges how it looks or feels, and bugs below were found by reading and not reproduced.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings as errors; nullable reference types off |
| Tests | 33 passed, 0 skipped, 0 failed |
| Coverage | 42.3% of lines, 18.8% of branches |
| Size | About 2,300 lines of C# in 26 files, plus about 700 lines of tests |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 7 / 10 |
| Code quality and consistency | 7 / 10 |
| Correctness and robustness | 5.5 / 10 |
| Testing | 5 / 10 |
| Documentation | 7 / 10 |
| Performance | 6 / 10 |
| Build, tooling and repository | 8 / 10 |
| Features | 4.75 / 10 |
| **Overall (average)** | **6.28 / 10** |

---

## 1. Architecture and design: 7 / 10

**Positives**
- `Program.cs` is short and readable: settings, content, the modules in layer order, then run.
- `LevelEditorModule` checks at start-up that every click handler name the user interface uses has a handler, and sets free camera movement as the base camera task.
- Saving, the level folder, panels and the spritesheet picker are separate services, each with one job.

**Negatives**
- `SceneEditService` takes eleven dependencies and handles scenes, control contexts, panels, the background grid, cursors and asset sweeping. It is where most new features would land.
- `AddTileComponent` is created in `SceneEditService.LoadContent`, so anything that touches it earlier gets null.
- The editor's state is spread across `EditorState`, `SceneEditService.CurrentScene` and the cursor component, with no one place to see what is selected.

**Improve**
- Split the background grid and cursor handling out of `SceneEditService` before adding erase, undo or zoom.

## 2. Code quality and consistency: 7 / 10

**Positives**
- Follows the style guide, and the build enforces most of it.
- Small, focused files with descriptive names, and the grid size is a named constant.

**Negatives**
- Magic values in the scene code: new maps are named `"Test TileMap"`, painting always goes to layer `1` (`AddTileComponent`), and the grid texture name `"tile_grid_light"` is written inline.
- `LevelEditorUiFactory` uses the misspelled `"pallet"` texture name from `BaseContent`.
- `TileMapStorageService` reports failures with `Debug.WriteLine` instead of the logging service, so they never reach the log file.
- Nullable reference types are off.

**Improve**
- Move the new map name, the paint layer and the grid texture name into constants.
- Log load and save failures through `ILoggingService`.

## 3. Correctness and robustness: 5.5 / 10

**Positives**
- Saving is careful: it validates the name, asks once before overwriting a different level, writes through a temporary file, and puts the old name back if the save fails, showing "Save failed" in the dialog.
- Levels are kept in the repository's `Levels` folder when running from a checkout, or in a user folder otherwise. A missing or unreadable level file loads as nothing.
- A crash is written to the log file in the `logs` folder.

**Negatives**
- Tiles are placed at the mouse's screen position, but the map is drawn through the camera. `AddTileComponent` snaps `CursorPosition`, which is the raw mouse position, and never calls `Camera.ScreenToWorld`, so after panning with the arrow keys a click paints a tile somewhere other than under the cursor.
- Errors while building a loaded map are not caught. `LoadTileMapModel` catches bad JSON, but `GetTileMapFromModel` runs outside that in `SceneCursorInteractionService.ProcessLoadSceneButtonClickEvent`, so a file with an invalid image throws from the click handler and closes the editor.
- A level that fails to load does nothing visible; the button just doesn't respond.

**Improve**
- Convert the mouse position to world coordinates before placing a tile, with a test that pans the camera first.
- Wrap loading and building the map together, and show a message when it fails.

## 4. Testing: 5 / 10

**Positives**
- 33 tests, all passing.
- Saving and loading are tested well, including invalid names, write failures and corrupt files. The level folder logic, the grid background, the panel service and the start-up click handler check have tests.

**Negatives**
- 42.3% of lines and only 18.8% of branches.
- `SceneCursorInteractionService`, where the save dialog flow lives (overwrite confirmation, restoring the name on failure), has no coverage.
- `AddTileComponent` and `SpritesheetButtonService` have no coverage, which is how the screen and world mix-up went unnoticed.

**Improve**
- Test the save dialog flow, and tile placement with the camera moved.

## 5. Documentation: 7 / 10

**Positives**
- XML comments on nearly every member, checked by the compiler, and the newer ones explain why (`AddTileComponent`'s draw layer, `LevelDirectoryService`).
- Type summaries say what each service is for and how the services split the work: `ISceneEditService` owns the level being edited, `ISceneCursorInteractionService` handles the button clicks, `ISceneEditorPanelService` builds the panels and `TileMapStorageService` keeps levels in the `TileMaps` folder.
- The README explains how to run the editor, its keys and buttons, and where levels are saved.

**Negatives**
- The README doesn't say the arrow keys move the camera.

**Improve**
- Add the camera keys to the README.

## 6. Performance: 6 / 10

**Positives**
- Nothing is slow at the current map sizes, and unloading a scene frees its textures.
- The background grid is sized to the camera's view each draw instead of covering the whole world.

**Negatives**
- Holding the left button builds a new tile and image and checks the texture out again every frame, even over the same cell with the same graphic.
- `AddTileComponent` adds the whole map to the draw service again after every placed tile.

**Improve**
- Skip placement when the cell already holds the same graphic, and only re-add the map when a new layer was created.

## 7. Build, tooling and repository: 8 / 10

**Positives**
- Builds with no warnings, with warnings as errors, and is built, format-checked and tested in CI on every push.
- Saved levels live in the repository, so they are versioned with the code.
- The code is under the MIT License.

**Negatives**
- Nullable reference types are off.

**Improve**
- Turn on nullable reference types and fix what it finds.

## 8. Features: 4.75 / 10

**Positives**
- The basic loop works end to end: create a level, pick a tile, paint, save, load and unload.
- Saving is the most finished feature, with overwrite confirmation and failure handling.
- The camera and grid let a level be bigger than the window.

**Negatives**
- Editing is add-only: no erase, no undo, and one paint layer.
- Painting is wrong once the camera moves, which undercuts the navigation that was just added.
- Little control over what is being edited: one tileset, no layer view, no zoom.

**Improve**
- Fix painting with the camera moved, then add erase and undo, then layer selection and zoom. Those turn it from a demo into a usable editor.

### Level files: 6.5 / 10

Create a new level, save it under a name, load it from the saved list, and unload it.

**Positives**
- Careful saving with overwrite confirmation and a failure message.
- Levels are versioned in the repository when running from a checkout.

**Negatives**
- Load failures are silent, and a bad file can close the editor.
- No way to rename or delete a saved level from the editor.

**Improve**
- Show load errors, and add rename and delete.

### Tile painting: 4 / 10

Pick a tile in the spritesheet panel, then click or drag to paint it onto the map.

**Positives**
- A snapping cursor preview shows the picked tile over the grid.

**Negatives**
- Painting lands in the wrong place once the camera has moved.
- Painting always goes to layer 1.
- No erasing.

**Improve**
- Place tiles in world coordinates, then add erase and layer selection.

### Spritesheet picker: 6 / 10

A panel of buttons, one per tile in the spritesheet; clicking one makes it the tile to paint.

**Positives**
- Picking a tile sets up the grid cursor and preview in one click, and logs a clear message if a cursor is missing.

**Negatives**
- Untested.
- One spritesheet; no way to switch between tilesets.

**Improve**
- Add a tileset selector when there is more than one tileset.

### Navigation: 5 / 10

The arrow keys pan the camera, and the background grid follows the view.

**Positives**
- The map is no longer limited to the window, and the grid always covers the screen.

**Negatives**
- No zoom, no mouse drag panning, and no way to jump back to the origin.

**Improve**
- Add scroll wheel zoom and a "back to origin" key.

### Grid: 7 / 10

A tiled background grid that can be toggled, drawn above the tiles and below the cursors.

**Positives**
- Follows the camera and fills the view at any position.

**Negatives**
- The grid cursor doesn't line up with it once the camera moves.

**Improve**
- Fix the cursor snapping so cursor and grid agree.

### Undo and redo: 0 / 10

There is no edit history.

**Negatives**
- A misplaced tile can only be fixed by painting over it, and nothing can be undone.

**Improve**
- Record each placement as a command so it can be undone and redone.

---

## Work list

**Small**
- Convert the mouse position to world coordinates before placing a tile, with a test (Correctness)
- Catch errors while building a loaded map, and show a message (Correctness)
- Log load and save failures through `ILoggingService` (Code quality)
- Move the new map name, paint layer and grid texture name into constants (Code quality)
- Skip placing a tile the cell already has, and only re-add the map when a layer was created (Performance)
- Add the camera keys to the README (Documentation)

**Needs the user**
- Split `SceneEditService` before adding features, and decide where editor state lives (Architecture)

**Longer work**
- Test the save dialog flow, tile placement and the spritesheet picker (Testing)
- Turn on nullable reference types (Code quality, Build)

**Features**
- Erase tiles
- Undo and redo
- Layer selection
- Zoom and mouse panning
- Rename and delete saved levels

The small items would take Correctness to about 7.5, for about 6.5. Erase, undo and layer selection would add the most to Features.

## History

- 2026-12-30: Added the MIT License, and CI now checks formatting. 6.28 / 10.
- 2026-12-30: Type summaries that restated the name rewritten to say what each type is for. 6.22 / 10.
- 2026-12-30: Rewritten under the new review rules, with every finding checked against the current code. The camera, the grid following it, the README, crash logging and matching draw layers had already come in; found that tiles are placed in screen coordinates. 6.16 / 10.
- 2026-12-14: First review of `LevelEditor` on its own. 5.9 / 10.
