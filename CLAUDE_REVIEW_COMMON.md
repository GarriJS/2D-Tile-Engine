# Claude Review: Common

Fresh review on 2026-12-14, on `master` at `223cf5d`. It covers `src/Common` and its tests in `src/CommonTests`. The earlier review was used only as a pointer to where to look, and its scores were not carried over. The other projects have their own reviews: `CLAUDE_REVIEW_ENGINE.md`, `CLAUDE_REVIEW_LEVELEDITOR.md` and `CLAUDE_REVIEW_BASECONTENT.md`.

**Basis:** a full build, the full test run with coverage, and a read of the user interface (`UiScreen`, `UiPointer`, `UiRenderer`, `UiService`), cursors, tiling and `CommonModule`. The UI node layout code was only skimmed. Bugs listed below were found by reading the code and were not reproduced.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings treated as errors |
| Tests | 44 passed, 0 skipped, 0 failed (CommonTests) |
| Coverage | 46% of lines, 51% of branches |
| Size | About 4,300 lines of C#, plus about 700 lines of tests |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 8 / 10 |
| Code quality and consistency | 6.5 / 10 |
| Correctness and robustness | 6.5 / 10 |
| Testing | 5.5 / 10 |
| Documentation | 5.5 / 10 |
| Performance | 6.5 / 10 |
| Features | 6.5 / 10 |
| Build, tooling and repository | 7 / 10 |
| **Overall (average)** | **6.5 / 10** |

---

## 1. Architecture and design: 8 / 10

**Positives**
- The user interface splits cleanly into layout (`UiScreen`, nodes), input (`UiPointer`) and drawing (`UiRenderer`). That is why it can be tested without a window.
- Modals take all input while open, and clicks need press and release on the same node, which matches what users expect.
- `CommonModule` is a clear composition root, and the cursor, user interface and hover state services do not depend on each other.
- Tile and cursor collections can only be changed through their owners.

**Negatives**
- `CursorService.CursorControlComponent` is a settable property that the module fills in after construction. `CursorService.LoadContent` and `GetCursorFromModel` both fail with a null reference if anything runs before that.
- Cursor updaters are looked up by string name, though a misspelled name fails at startup.
- The tiling code knows about cursors: `TileService` creates the tile grid cursor in its own `LoadContent`.

**Improve**
- Pass the cursor position to `CursorService` in its constructor so it no longer needs the component to be assigned later.
- Move the tile grid cursor into the cursor setup.

## 2. Code quality and consistency: 6.5 / 10

**Positives**
- The cursor and tiling code follow the style guide, and the build enforces the parts it can check.
- Small files with descriptive names.

**Negatives**
- The user interface code was written in a different style from the rest of the solution and breaks several style-guide rules that the build cannot check: expression-bodied methods, function calls inside `return` statements and object creation (`new UiRect(Math.Max(...), ...)`), ternaries in returns, and wrapped conditions on one line (`UiScreen`, `UiPointer`, `UiRenderer`).
- `UiService` builds its collaborators in a classic constructor instead of using a primary constructor like the other services.
- One TODO (`CursorService`, how the cursor is loaded), and nullable reference types are off.

**Improve**
- Bring the user interface files in line with the style guide, starting with `UiScreen` and `UiPointer`.

## 3. Correctness and robustness: 6.5 / 10

**Positives**
- The user interface clamps tooltips to the screen, clips scrolled panels and follows window resizing.
- A misspelled cursor updater name stops startup with a clear message.

**Negatives**
- Tile map layers draw in the order they were added, not by layer number. `TileMap` keeps them in a `Dictionary<int, TileMapLayer>`. Painting layer 2 before layer 1 draws layer 2 underneath, and the wrong order is saved and reloaded. It cannot happen yet because the editor only paints layer 1.
- Saving drops any tile graphic that is not an image. `TileMap.ToModel` only gives image graphics an id, and the tile's graphic is not saved inline, so an animated tile is saved with id 0. On load it becomes an invisible tile, and the next save writes it out as nothing.
- `TileService.GetTileMapFromModel` changes the model it is given, filling in each tile's graphic.
- `GetLocalTileCoordinates` truncates toward zero, so negative coordinates land one cell off. It is harmless now, but it will matter once a camera can pan left or up.

**Improve**
- Keep layers sorted (`SortedDictionary`) and draw them by layer number.
- Give every graphic type an id when saving, or reject tiles with graphics that cannot be saved.
- Round tile coordinates with `Math.Floor`.

## 4. Testing: 5.5 / 10

**Positives**
- 44 tests, all passing with none skipped.
- The user interface is well covered: layout, input, serialization and text input state, plus tests for the cursor service and `CommonModule`.

**Negatives**
- 46% of lines and 51% of branches.
- No tests for tiling. The layer order and graphic loss above would both have been caught by a save and load round trip test of `TileMap`.
- No tests for `CursorControlComponent`.
- No CI (solution-wide).

**Improve**
- Add a `TileMap` round trip test with more than one layer and a non-image graphic.

## 5. Documentation: 5.5 / 10

**Positives**
- The better user interface comments explain why, such as why a click handler runs last in `UiPointer` and why composite images are only resized when their size changes.

**Negatives**
- Many user interface members lack the `<param>` and `<returns>` tags the style guide asks for (`UiScreen.Resize`, `UiScreen.HitTest`, `UiPointer.Update`).
- Some summaries are wrong or garbled: `TileMap` "Represents a tileModel map", and `CursorControlComponent` "Represents a cursor control Block".
- No README (solution-wide).

**Improve**
- Fill in the missing tags and fix the garbled summaries while restyling the user interface files.

## 6. Performance: 6.5 / 10

**Positives**
- UI layout only runs when something changes.
- UI images are cached per node and only resized when the node's size changes.

**Negatives**
- `TileMap` draws every tile, whether or not it is on screen.
- `CursorControlComponent` removes and re-adds the active cursors to the overlay every frame, even when nothing changed.

**Improve**
- Only swap cursors when the hover state changes.
- Draw only visible tiles once there is a camera.

## 7. Features: 6.5 / 10

**Positives**
- A capable retained user interface: rows and columns with padding, gaps and alignment, anchoring, scrolling panels with clipping, buttons, checkboxes, images, text, text input, modals and tooltips.
- Hover-aware cursors with secondary cursors, and a tile grid cursor that snaps to cells.
- Tile maps with layers, saved in a compact form that shares graphics.

**Negatives**
- No way to remove a tile or a layer (`TileMapLayer` only has `AddTile`).
- No keyboard focus or navigation in the user interface beyond the active text input.

**Improve**
- Add `RemoveTile`, which the editor needs for erasing.

## 8. Build, tooling and repository: 7 / 10

**Positives**
- Builds with no warnings, and warnings are errors (`Directory.Build.props`).
- Has no tool manifest of its own, so it avoids the duplication in the other projects.

**Negatives**
- No CI or license file (solution-wide).

**Improve**
- Add a GitHub Actions workflow that builds and tests on every push.

---

## Checklist: what Claude can do to raise the score

### First: fix known bugs, each with a test
- [ ] Draw tile map layers by layer number (Correctness)
- [ ] Stop losing non-image tile graphics on save (Correctness)
- [ ] Stop `GetTileMapFromModel` changing its input (Correctness)
- [ ] Use `Math.Floor` for tile coordinates (Correctness)

### Second: cheap wins
- [ ] Add a `TileMap` save and load round trip test (Testing)
- [ ] Only swap cursors when the hover state changes (Performance)
- [ ] Give `CursorService` its cursor position at construction (Architecture)

### Third: consistency
- [ ] Bring the user interface files in line with the style guide and fill in their missing doc tags (Code quality, Documentation)

### Fourth: features
- [ ] `RemoveTile` on tile map layers
- [ ] Draw only visible tiles once there is a camera

### Fifth: longer work
- [ ] Turn on nullable reference types, starting here as the smallest project with real logic (Code quality)

The tiling fixes and their tests would take `Common` to about 7. Restyling the user interface would take it to about 7.5.
