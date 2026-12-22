# Claude Review: BaseContent

Fresh review on 2026-12-14, on `master` at `223cf5d`. It covers `src/BaseContent`, which holds the shared content (fonts, images, a tileset, input controls), its name constants and the content exporter. The earlier review was used only as a pointer to where to look, and its scores were not carried over. The other projects have their own reviews: `CLAUDE_REVIEW_ENGINE.md`, `CLAUDE_REVIEW_COMMON.md` and `CLAUDE_REVIEW_LEVELEDITOR.md`.

**Basis:** a full build and a read of every code and JSON file. Sections with too little to judge are marked `* / 10` and do not count towards the overall score.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings treated as errors |
| Tests | None (no test project) |
| Coverage | 2% of branches. Line coverage reads 69%, but only because other projects' tests load the constants. |
| Size | About 770 lines of C#, mostly constants |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 5.5 / 10 |
| Code quality and consistency | 5.5 / 10 |
| Correctness and robustness | 5 / 10 |
| Testing | 3 / 10 |
| Documentation | 5 / 10 |
| Performance | * / 10 (not relevant, not counted) |
| Features | * / 10 (too little to score, not counted) |
| Build, tooling and repository | 6 / 10 |
| **Overall (average)** | **5.0 / 10** |

---

## 1. Architecture and design: 5.5 / 10

**Positives**
- Content names live in constants (`FontNames`, `BaseControlNames`, `PaletteColors`), so other projects do not repeat string literals.

**Negatives**
- The project mixes content with loading code. `IAmAContentExporter`, `ContentExporter` and `BaseServiceProvider` are how every content project is found and loaded, but they live in one particular content project. `LevelEditor` depends on `BaseContent` just to describe its own content.
- `BaseContent/BaseContent/` and the root-level code files do not follow the Feature/Models/Services layout.

**Improve**
- Move the exporter interface and class into `Common` (or `Engine`) and leave `BaseContent` as content plus constants.

## 2. Code quality and consistency: 5.5 / 10

**Positives**
- Classes are sealed, and the build enforces the style guide.

**Negatives**
- `ContentExporter` has the same "list the files in a folder" method four times over.
- `InitialDiscModels` is on the interface and the class but nothing uses it, and "Disc" is misspelled.
- The `pallet` texture keeps its misspelled name.
- `BaseServiceProvider` braces a single-statement `if`, against the style guide.

**Improve**
- Fold the four `Get...Names` methods into one that takes the folder name.
- Remove `InitialDiscModels` and rename `pallet` to `palette` (with its reference in `LevelEditor`).

## 3. Correctness and robustness: 5 / 10

**Negatives**
- In `base_controls.json` the `middleClick` action is mapped to mouse button 3, which is `XButton1`. The middle button is 2. Nothing uses `middleClick` yet, so it has not shown up.
- `ContentExporter` finds content through `Directory.GetCurrentDirectory()`, so the editor finds no fonts, images or controls when started from another working directory.
- `ContentExporter` builds paths with hard-coded backslashes, so it only works on Windows even though MonoGame DesktopGL runs elsewhere.

**Improve**
- Map `middleClick` to button 2.
- Build paths with `Path.Combine` from `AppContext.BaseDirectory`.

## 4. Testing: 3 / 10

**Positives**
- The constants are simple enough not to need tests.

**Negatives**
- No test project. `ContentExporter` and `PaletteColorToTextureBoxHelper` contain logic, and the control mapping bug above would have been caught by a test that loads `base_controls.json`.

**Improve**
- Test the exporter against a temporary folder, and check each control in `base_controls.json` against the expected button.

## 5. Documentation: 5 / 10

**Positives**
- XML comments on every code file.

**Negatives**
- Several comments are copied from other members and are wrong: `GetImageNames` says "Gets the tile set names", and the get-only `ContentManagerName` says "Gets or sets".
- The font files are committed without any license text. Check their terms before sharing the project.

**Improve**
- Fix the copied comments.
- Add the font license text next to the fonts.

## 6. Performance: * / 10

Not relevant to this project.

## 7. Features: * / 10

Too little to score. The project provides three monospace fonts (light, regular, bold), a mouse cursor, a palette, light and dark tile grid images, one tileset (`dark_grass_simplified`) and seven input actions (three mouse clicks and WASD).

## 8. Build, tooling and repository: 6 / 10

**Positives**
- `Content.mgcb` builds the shared content, and the `mgcb` tool manifest matches the MonoGame version.

**Negatives**
- The tool manifest in `BaseContent/.config` is repeated in `Engine` and `LevelEditor`.
- No license file, and the fonts have no license text (solution-wide decision).

**Improve**
- Share one tool manifest between the projects.

---

## Checklist: what Claude can do to raise the score

### First: fix known bugs, each with a test
- [ ] Map `middleClick` to the middle mouse button (Correctness)
- [ ] Find content from the application folder with `Path.Combine` (Correctness)

### Second: cheap wins
- [ ] Fold the four `Get...Names` methods into one (Code quality)
- [ ] Remove `InitialDiscModels`, rename `pallet` and fix the copied comments (Code quality, Documentation)
- [ ] Add tests for the exporter and the control mappings (Testing)
- [ ] Share one tool manifest between the projects (Tooling)

### Third: design
- [ ] Move the exporter code out of the content project (Architecture)

These would take `BaseContent` to about 7.

Choosing a license and checking the font terms are decisions only you can make, so they are not on the checklist.
