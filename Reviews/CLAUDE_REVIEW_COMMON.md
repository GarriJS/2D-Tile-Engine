# Claude Review: Common

`Common` holds game-level features built on the engine: a retained user interface, cursors, tile maps, scenes, keyboard camera movement and the loading of content projects. This review covers `src/Common` and its tests in `src/Tests/Mocks/CommonTests`.

**Basis:** a full build, the full test run with coverage, and a read of tiling, cursors, scenes, the camera movement helper, `CommonModule`, `UiService`, `UiScreen` and the start of the other user interface files. The user interface node layout and `UiRenderer` were only skimmed, and nothing was run in a window.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings as errors; nullable reference types off |
| Tests | 57 passed, 0 skipped, 0 failed |
| Coverage | 49.3% of lines, 53.0% of branches |
| Size | About 4,300 lines of C# in 63 files, plus about 900 lines of tests |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 7.5 / 10 |
| Code quality and consistency | 6.5 / 10 |
| Correctness and robustness | 5.5 / 10 |
| Testing | 5.5 / 10 |
| Documentation | 6 / 10 |
| Performance | 7 / 10 |
| Build, tooling and repository | 8 / 10 |
| Features | 6 / 10 |
| **Overall (average)** | **6.5 / 10** |

---

## 1. Architecture and design: 7.5 / 10

**Positives**
- The user interface splits into layout (`UiScreen` and the nodes), input (`UiPointer`) and drawing (`UiRenderer`), which is why layout and input can be tested without a window.
- `CommonModule` is one clear composition root, and the cursor, user interface and hover state services don't depend on each other.
- A tile map is a drawable group: each `TileMapLayer` is a drawable on the map's draw layer plus its layer number, so layers draw in layer order and other drawables can sit between them.
- Tile and cursor collections can only be changed through their owners.

**Negatives**
- `CursorService.CursorControlComponent` is a settable property the module fills in after construction. `CursorService.LoadContent` and `GetCursorFromModel` fail with a null reference if they run before that.
- Tiling knows about cursors: `TileService.LoadContent` builds the tile grid cursor, with its texture name and size written inline.
- `UiService` builds its collaborators in a classic constructor instead of taking them through a primary constructor like the other services.
- `Common` depends on `BaseContent` for the content exporter interface and the control names, so the game-level library is tied to one particular content project.

**Improve**
- Give `CursorService` the cursor position when it is built, so it no longer needs the component assigned later.
- Move the tile grid cursor into the cursor set-up.

## 2. Code quality and consistency: 6.5 / 10

**Positives**
- Tiling, cursors, scenes and the camera helper follow the style guide, and the build enforces the parts it can check.
- Small files with descriptive names.

**Negatives**
- The user interface files break several style-guide rules the build can't check: expression-bodied methods and properties (`UiScreen.Add`, `Panels =>`), constant-right comparisons (`this._modals.Count > 0`), calls inside object creation (`new Rectangle((int)..., ...)` in `UiRenderer` and `CommonDebugService`), and wrapped conditions on one line.
- `CursorService` has a `//TODO find a better way to load the cursor`, and builds the basic cursor from inline values (texture name and an 18 by 28 size).
- Nullable reference types are off, so `GetCursorFromModel` can return null from a non-nullable signature without a warning.

**Improve**
- Bring the user interface files in line with the style guide, starting with `UiScreen` and `UiPointer`.
- Turn on nullable reference types; this is the smallest project with real logic, so it is the cheapest place to start.

## 3. Correctness and robustness: 5.5 / 10

**Positives**
- The user interface clamps tooltips to the screen, clips scrolled panels and follows window resizing.
- A misspelled cursor updater name, or one with the wrong type, stops start-up with a clear message.

**Negatives**
- The tile grid cursor snaps in screen coordinates, but tile maps are drawn in world coordinates through the camera. `CursorControlComponent` sets the cursor position straight from the mouse, and `TileService.TileGridCursorUpdater` snaps that to the grid without `Camera.ScreenToWorld`, so once the camera moves or zooms the cursor no longer lines up with the tiles. Found by reading, not reproduced.
- `TileService.GetLocalTileCoordinates` cuts with `(int)`, which rounds towards zero, so any point left of or above the origin lands one cell off. Once the camera shows negative world coordinates, the grid cursor and placement are off by a cell there.
- Saving drops any tile graphic that isn't an image. `TileMap.ToModel` only gives image graphics an id, and `TileModel.Graphic` is not saved, so an animated tile is saved with id 0, loads with no graphic, and is lost on the next save.
- `TileService.GetTileMapFromModel` changes the model it is given, filling in each tile model's graphic.

**Improve**
- Snap the tile grid cursor in world coordinates (through `Camera.ScreenToWorld`) and draw it in the world, or convert back to the screen after snapping.
- Round tile coordinates down with `Math.Floor`, with a test for negative coordinates.
- Give every graphic type an id when saving, or reject tiles whose graphic can't be saved.
- Build tiles from the id lookup without writing into the model.

## 4. Testing: 5.5 / 10

**Positives**
- 53 tests, all passing.
- The user interface is well covered: layout, input, serialization and text input state. Cursors, `CommonModule`, the camera helper and tile map layers have tests.

**Negatives**
- 49.3% of lines and 53.0% of branches.
- `TileService`, `UiService`, `UiRenderer` and `CursorControlComponent` have no coverage.
- No save and load round trip test for `TileMap`, which would have caught the lost non-image graphics.

**Improve**
- Add a `TileMap` round trip test with more than one layer and a non-image graphic.
- Test `GetLocalTileCoordinates` with negative coordinates, and `CursorControlComponent`'s cursor switching.

## 5. Documentation: 6 / 10

**Positives**
- The better comments explain why: why a click handler runs last in `UiPointer`, why composite images are only resized when their size changes, how a tile map is drawn as a group.
- Type summaries say what each type is for. For example, `CursorControlComponent` moves the cursors, swaps to the hover cursors over the user interface and then hands input to it, and `HoverState` lets world input ignore clicks meant for the interface.

**Negatives**
- Many user interface members lack the `<param>` and `<returns>` tags the style guide asks for (`UiScreen.Add`, `UiScreen.Find`), and several summaries don't follow the phrasing rules ("The panels, in drawing order.", "Whether a modal is open.").

**Improve**
- Fill in the missing tags while restyling the user interface files.

## 6. Performance: 7 / 10

**Positives**
- User interface layout only runs when something changes, and images are cached per node and only resized when the node's size changes.
- Reading a tile map's drawables allocates nothing.
- Tile map layers draw only what is on screen. Each layer works out which rows and columns the camera's visible area covers, plus one more above and to the left for graphics that spill over from off screen, and either looks up just those cells or visits its tiles, whichever is fewer. The cost of drawing a map follows the screen, not its size.

**Negatives**
- `CursorControlComponent.ConsumeControlState` removes and re-adds the active cursors to the overlay every frame, even when nothing changed.

**Improve**
- Only swap cursors when the hover state changes.

## 7. Build, tooling and repository: 8 / 10

**Positives**
- Builds with no warnings, with warnings as errors, and is built, format-checked and tested in CI on every push.
- No tool manifest or settings of its own; it uses the shared ones.
- The code is under the MIT License.

**Negatives**
- Nullable reference types are off.

**Improve**
- Turn on nullable reference types and fix what it finds.

## 8. Features: 6 / 10

**Positives**
- The user interface is a capable, data-driven toolkit and the strongest feature here.
- Tile maps draw as groups, so they layer properly with everything else.
- The features build on the engine's services rather than around them.

**Negatives**
- The features don't yet agree on coordinates: the tile grid cursor works in screen space while tile maps are drawn in world space through the camera.
- Tile maps can only grow: no removing tiles or layers, and non-image graphics are lost on save.
- Scenes are only a tile map, so there is nothing yet for things that live in a level.

**Improve**
- Settle on world coordinates for everything placed in a level, then fill in the tile map gaps (remove, save every graphic) before widening what a scene holds.

### User interface: 7.5 / 10

A retained user interface built from nodes: rows and columns with padding, gaps and alignment, anchored panels, scrolling panels with clipping, buttons, checkboxes, images, text, text input, modals and tooltips. Screens can be loaded from JSON, and click handlers are found by name.

**Positives**
- Modals take all input while open, and a click needs press and release on the same node.
- Layout only reruns when something changes, and window resizing is followed.
- Debug mode outlines the hovered node.

**Negatives**
- No keyboard focus or navigation beyond the active text input.
- `UiService` and `UiRenderer` are untested.

**Improve**
- Add keyboard focus and tab navigation between inputs and buttons.

### Cursors: 5.5 / 10

A primary cursor plus secondary cursors, each with an optional updater function, and separate hover cursors shown over the user interface.

**Positives**
- Hover cursors switch automatically over the user interface.
- Cursor updaters are named functions, checked at start-up.

**Negatives**
- The tile grid cursor snaps in screen coordinates, so it drifts from the world grid once the camera moves.
- The cursors are re-added to the overlay every frame.
- The basic and tile grid cursors are built from inline values in code.
- `CursorService` depends on its component being assigned after construction.

**Improve**
- Load the built-in cursors from models in the content, and only swap cursors when the hover state changes.

### Tile maps: 6 / 10

Tile maps hold numbered layers of tiles by row and column. Each layer draws on its own draw layer, and maps save in a compact form that shares identical images.

**Positives**
- Layers draw in layer order and other drawables can sit between them.
- Identical images are saved once and shared by id.
- Only the tiles on screen are drawn, so large maps cost no more to draw than small ones.

**Negatives**
- No way to remove a tile or a layer: `TileMapLayer` only has `AddTile`.
- Non-image tile graphics are lost on save.
- Tile coordinates are a cell off left of and above the origin.

**Improve**
- Add `RemoveTile`, keep every graphic type on save, and floor tile coordinates.

### Scenes: 4 / 10

A scene is a name, a tile map and the name it was last saved as, with a disk model.

**Positives**
- Gives a single place to hang more scene content later.

**Negatives**
- A scene holds only a tile map; there are no entities, collision areas or other content.

**Improve**
- Decide what a scene holds beyond its tile map (things with positions, collision, spawn points) before building on it.

### Camera movement: 7 / 10

`CameraMovementHelper` turns the camera actions into screen movement for any control context that can move the camera.

**Positives**
- Movement is in screen pixels per second, so it feels the same at every zoom, and diagonal movement isn't faster.

**Negatives**
- Keyboard movement only: no mouse drag, edge scrolling or zoom helper.

**Improve**
- Add a zoom helper for the scroll wheel, and mouse drag panning.

---

## Work list

**Small**
- Snap the tile grid cursor in world coordinates through the camera (Correctness)
- Floor tile coordinates in `GetLocalTileCoordinates`, with a test for negative coordinates (Correctness)
- Stop `GetTileMapFromModel` changing its input (Correctness)
- Only swap cursors when the hover state changes (Performance)
- Add a `TileMap` save and load round trip test (Testing)

**Needs the user**
- Decide how non-image tile graphics are saved: give every graphic an id, or reject them (Correctness)
- Give `CursorService` its cursor position at construction, and move the tile grid cursor into the cursor set-up (Architecture)
- Decide what a scene should hold beyond its tile map (Features)

**Longer work**
- Bring the user interface files in line with the style guide and fill in their doc tags (Code quality, Documentation)
- Turn on nullable reference types (Code quality, Build)
- Tests for `TileService`, `UiService`, `UiRenderer` and `CursorControlComponent` (Testing)

**Features**
- `RemoveTile` on tile map layers
- Keyboard focus and navigation in the user interface
- Scroll wheel zoom and mouse drag panning helpers

The small items and the tiling decisions would take Correctness to about 7.5 and Testing to about 6.5, for about 6.8. Restyling the user interface would take it past 7.

## History

- 2026-12-30: Tile map layers draw only the rows and columns on screen, using the visible area the engine now gives each draw. Tests moved to `src/Tests/Mocks/CommonTests`. 6.5 / 10.
- 2026-12-30: Added the MIT License, and CI now checks formatting. 6.36 / 10.
- 2026-12-30: Type summaries that restated the name, and the garbled ones in `TileMap`, `Tile`, `CursorControlComponent` and `CursorService`, rewritten to say what each type is for. 6.3 / 10.
- 2026-12-30: Rewritten under the new review rules, with every finding checked against the current code. The tile layer order bug was already fixed by drawable groups. Found that the tile grid cursor snaps in screen coordinates. 6.24 / 10.
- 2026-12-14: First review of `Common` on its own. 6.5 / 10.
