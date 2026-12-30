# Claude Review: Engine

Fresh review on 2026-12-21, on `master` at `9afebc7`. It covers `src/Engine` and its tests in `src/EngineTests`, and nothing else. The other projects have their own reviews: `CLAUDE_REVIEW_COMMON.md`, `CLAUDE_REVIEW_LEVELEDITOR.md` and `CLAUDE_REVIEW_BASECONTENT.md`.

**History.** First review on 2026-12-14 at `223cf5d` (6.6 / 10), three updates on 2026-12-15, a semi-fresh pass on 2026-12-16 (7.6, then 7.9), an Engine-only pass on 2026-12-17 (7.75), a completed review on 2026-12-18 (7.9, then 8.1), and a fresh review on 2026-12-19 (8.1, then 8.25 after its small fixes, committed in `828f988`). Every bug those passes found is fixed; the list is in the Done checklist at the end.

**Updated 2026-12-29** at `82f4911`, which fixes every item in "First: small" below. Build and tests were re-run (0 warnings, 778 Engine tests passing, 8 more than before) and only the changed code was re-read. The fixes:
- `RunTimeCollection.AddModel` no longer returns early for a model waiting to join the key being visited, so a model added and then moved during a visit goes to its new key. Tested.
- `GraphicService.GetTextureRegionFromModel` throws for a tiled region whose `TextureBox` has no width or height, so the hang is caught at load. Tested.
- The camera's zoom limits push each other: setting `MinimumZoom` above the maximum raises the maximum, and setting `MaximumZoom` below the minimum lowers the minimum. `Zoom` still uses `Math.Clamp`, which can no longer throw. Tested. Changing a limit still doesn't re-clamp the current zoom.
- `IAmAArea.Bounds` has no default body. The triggered animation processor names `TriggeredAnimation` (with a cast, as `GetAnimationFromModel` returns `Animation`). The pre-render draw order is `ManagerOrderConstants.PreRenderManagerDrawOrder`. `ControlState.TypedText` is `required` and `init`.
- `IRuntimeDrawService` and `IRuntimeOverlaidDrawService` say which one draws through the camera and which draws on the screen above it.

The scores marked "after the small fixes" below now hold: Code quality 9, Correctness 9.5, and **8.2 / 10** overall. The rest of the text describes the code at `9afebc7`.

**Updated 2026-12-30** at `f961e7f`, which shares one implementation between the draw managers (the first "needs the user" item). Build and tests were re-run (0 warnings, 778 Engine tests passing) and only the changed code was re-read.
- `RuntimeDrawManager` is now an abstract base holding the drawables, the add, remove, group and layer change methods, and a sealed `Draw`. `RuntimeWorldDrawManager` (the camera's manager, renamed) and `RuntimeOverlaidDrawManager` supply only their transform and their pre-render list, in about 20 lines each.
- The interfaces follow the same shape: `IRuntimeDrawService` holds the shared members, and `IRuntimeWorldDrawService` and `IRuntimeOverlaidDrawService` extend it. Only those two are registered, so callers still ask for the one they mean. The world service was `IRuntimeDrawService` before, so its callers in the engine and the level editor were renamed.
- `DebugOverlaidDrawRuntime` is gone, as it was identical to `DebugDrawRuntime`. `IDebugService.DebugOverlaidDrawRuntime` keeps its name and is a `DebugDrawRuntime`.
- The two manager test files still test the shared code once each. They were kept as they are, since each also checks its own transform and pre-render list.

That removes the main Architecture negative, so Architecture goes to **9.5**, for **8.25 / 10** overall. In section 1 below, `RuntimeDrawManager` means what is now `RuntimeWorldDrawManager`.

**Updated again on 2026-12-30**, in the commit that adds this note, which does two more "needs the user" items. Build and tests were re-run (0 warnings, 778 Engine tests passing) and only the changed code was re-read.
- `IAmACollisionArea` exposes `SimpleCollisionAreas`, the simple collision areas it is made of. A simple area returns a one-item list of itself, made once and kept so collision checks still don't allocate, and `CollisionAreaCollection` returns its parts. `CollisionService` loops over both owners' simple areas, so the two switches and the `NotSupportedException` are gone and a project-defined collision area works. The two tests that guarded the switches were replaced by one for a project-defined collision area and one that the one-item list is kept.
- `AreaGeometry` gains `ToRectangle` and `DrawOutline`. `SubAreaBase`, `SimpleCollisionAreaBase`, `SimpleAreaBase` and `AreaCollection.Bounds` use them, so the pixel cutting and outline drawing are written once.
- The interface now names the abstract `SimpleCollisionAreaBase`, so a new kind of rectangle must inherit it. That fits, as collisions are only found between rectangles.

That removes the carried-over collision switch from Architecture (still **9.5**, as the other carried-over items remain) and the area duplication from Code quality, which goes to **9.5**, for **8.3 / 10** overall.

**What changed since the last review.** Two commits. `828f988` committed the last review's small fixes. `9afebc7` added drawable groups: `IHaveDrawables`, and `AddDrawableGroup` / `RemoveDrawableGroup` on both draw services, so each part of something like a tile map can sit on its own draw layer. The rest of that commit is in Common and the level editor.

**What this pass did.** It read the whole Engine again with fresh eyes rather than only the changes: start-up, assets, model processing, functions, disk models, the camera, controls, graphics, text, animations, physics, collisions, the runtime managers, debugging and logging. It found one small new bug in `RunTimeCollection`, one hidden hang in tiled texture regions, and a few smaller items. The last review's "needs the user" items are all still open.

**Basis:** a full rebuild of the solution with warnings as errors, the full Engine test run with coverage, and a read of every Engine file.

| Measure | Result |
|---|---|
| Build | 0 errors, 0 warnings, with warnings as errors and nullable reference types on |
| Tests | 768 passed, 0 skipped, 0 failed (EngineTests; was 761) |
| Coverage | 86.5% of lines, 85.9% of branches (unchanged) |
| Size | About 13,300 lines of C# in 218 files, plus tests |

## Scorecard

| Category | Score |
|---|---|
| Architecture and design | 9 / 10 (unchanged) |
| Code quality and consistency | 8.5 / 10 (was 9 after the fixes); 9 after the small fixes |
| Correctness and robustness | 9 / 10 (was 9.5 after the fixes); 9.5 after the small fixes |
| Testing | 9 / 10 (unchanged) |
| Documentation | 8 / 10 (unchanged) |
| Performance | 6.5 / 10 (unchanged) |
| Features | 6.5 / 10 (unchanged) |
| Build, tooling and repository | 8 / 10 (unchanged) |
| **Overall (average)** | **8.1 / 10** at `9afebc7`; **8.2 / 10** after the small fixes |

Drawable groups are a small, clean addition. The score dips a little from the last review's 8.25 because a full read found two correctness items the earlier passes missed, and the group code adds to a duplication that was already there.

---

## 1. Architecture and design: 9 / 10

**Positives**
- `Engine` depends on nothing else in the solution. Projects plug in through one `IEngineModule` each, in layer order, and every container lookup is in a composition root.
- **Drawable groups fit the existing design.** `IHaveDrawables` is a single read-only list, and the draw services add each part as a normal drawable. `RunTimeCollection` did not have to change, because adding a drawable again already moves it when its layer changed. The doc on `IHaveDrawables` says when the list is read and how to add or take out a part.
- The collision design still fits the engine's scope: the engine finds overlaps, one project rule decides which ones count, and collision types are opaque to the engine.
- The asset system, `RunTimeCollection`, typed model processors, the camera and start-up order checking (`ServiceLifecycleOrder`) are still the strongest parts.

**Negatives**
- **The two draw managers are near copies.** `RuntimeDrawManager` and `RuntimeOverlaidDrawManager` differ only in the camera transform and which pre-render list they use. `9afebc7` copied the two group methods into both, so there are now five methods written twice. The same is true on a smaller scale of `DebugDrawRuntime` and `DebugOverlaidDrawRuntime`.
- Carried over: the collision service switches over a public, open `IAmACollisionArea` and throws `NotSupportedException` for anything else; areas carry draw state (`DrawLayer`, `OutlineColor`); the pre-render pipeline and `ShaderAsset` still have no users anywhere in the solution; `Animation` holds an `IRandomService` as a model property; module functions are registered as plain `Delegate`s.

**Improve**
- Give the two draw managers a shared base, or have one class take the transform and pre-render hooks as arguments. A small internal helper that both use would also do.
- The carried-over items are in "Needs the user".

## 2. Code quality and consistency: 8.5 / 10

**Positives**
- The new group code follows the style guide: `ArgumentNullException.ThrowIfNull`, `<inheritdoc />`, unbraced single-statement loops, and docs that explain the why.
- The last review's small items are all fixed and committed: one-line initializers, `_ =` on discarded results, read-only `ControlState` lists, required sizes on sub areas.
- Every injected field block, `this.` qualification and constant-left comparison this pass checked was correct.

**Negatives**
- The draw manager duplication above.
- **`IAmAArea`'s default `Bounds` is now dead code.** Both implementers (`SimpleAreaBase` and `AreaCollection`) define their own `Bounds`, so the default body is never used (0% coverage). It also uses the position as the top left, which is wrong for `AreaCollection`, so a future area that relied on it would repeat last review's bug.
- `ModelMapper` registers the `TriggeredAnimationModel` processor as producing `Animation`, not `TriggeredAnimation`. It works, because the result is checked by its runtime type, but it reads like a mistake next to the other processors, which all name their exact type.
- `PreRenderManager` sets `DrawOrder = int.MinValue` inline, while every other manager takes its order from `ManagerOrderConstants`.
- `ControlState.TypedText` is `{ get; set; }` with a default, while its lists are `required ... { get; init; }`, so a state can be changed after it is built.
- Carried over: `SimpleCollisionAreaBase` duplicates `SubAreaBase`; `GetTextFromModel` logs and returns null while a missing font throws; `AreaService` and `CollisionService` throw `InvalidCastException` "Cannot cast..." for an unsupported model, which reads like a wrong `T`; test helpers nest their types.

**Improve**
- Make `IAmAArea.Bounds` a plain interface member with no body, so each area has to define it.
- Name `TriggeredAnimation` in its processor, and move the pre-render draw order into `ManagerOrderConstants`.
- Make `TypedText` `required` and `init`, like the lists.

## 3. Correctness and robustness: 9 / 10

**Positives**
- Every bug found by every earlier pass is fixed, each with a test.
- Start-up fails early and clearly for a missing collision rule, colliding disk model names, duplicate processors, missing loading instructions and bad controls files.
- `RunTimeCollection` handles adds, removes and layer changes during a visit, and stays consistent when the action throws.

**Negatives**
- **New bug: a drawable added during a visit, then moved, stays on its old layer.** `RunTimeCollection.AddModel` returns early when the model is already in `_pendingAdds`, before it checks whether the key changed. So if, during a draw of layer 5, something adds a drawable on layer 5 and then changes its `DrawLayer` to 7 and adds it again (as `AddDrawableGroup` invites), it stays on layer 5. Its recorded key also stays 5, so later removals still work, and adding it again after the visit moves it. The early return isn't needed: without it, the key-change check removes the pending add and the model goes to its new key, and the normal path already ignores a second add. `ChangeDrawableLayer` is not affected, because it removes first. This is rare (it needs an add and a move inside the same draw or update), but it breaks the promise in `IRuntimeDrawService.AddDrawableGroup`'s doc.
- **Hidden hang: a tiled texture region with a zero-size `TextureBox`.** `TextureRegion.DrawTiledTextureRegion` divides the display size by `TextureBox.Width` and `Height`, and nothing checks that they are above 0. On .NET 8 x64, casting the resulting infinity to `int` gives `int.MinValue`, so the region silently draws nothing. On ARM64, and on every platform from .NET 9 onward, float-to-int casts saturate, so the repeat counts become `int.MaxValue` and the draw loop runs almost forever. One typo in a JSON file would freeze the game after a runtime upgrade. Checking the size when the region is built from its model (`GraphicService.GetTextureRegionFromModel`) catches it at load, like the composite image and animation checks.
- `PreRenderManager.Draw` loops with `foreach` over its lists, so a pre-render that adds or removes a pre-render throws. There are no pre-renders yet, so this is only worth fixing if the pipeline stays.
- `Camera.Zoom` clamps with `Math.Clamp(value, MinimumZoom, MaximumZoom)`, which throws if a project sets `MinimumZoom` above `MaximumZoom`. Changing either limit also doesn't re-clamp the current zoom.
- The debug key is read in `Engine.Update` from the control state before the control manager updates, so it acts on the previous frame's input. It still fires once per press, so the only effect is a one-frame delay.
- Carried over: positions cut to whole pixels with `(int)` (towards zero, so negative coordinates are off by one); `CollisionRuleName` is `required string?`; processors match the exact model type only; `DrawingService` and `TextureService` never dispose their `SpriteBatch` and textures.

**Improve**
- Remove the early return in `RunTimeCollection.AddModel`, with a test that adds and then moves a model during a visit.
- Reject a `TextureBox` with no width or height for tiled regions at load, with a test.
- Clamp zoom with `Math.Max` / `Math.Min` so that bad limits don't throw, or check them in the setters.

## 4. Testing: 9 / 10

**Positives**
- 768 tests, all passing. Drawable groups have tests on both managers: adding, adding again after a change, moving a part whose layer changed, removing, and null groups.
- `RunTimeCollection` has broad tests for changes during a visit, which made the bug above easy to find by reading.

**Negatives**
- No test adds a model and then changes its key within the same visit, which is the gap the new bug is in.
- No test for a zero-size tiled texture region.
- Carried over: `Engine`, `ServiceInitializer`, `DrawingService`, `WritingService` and the debug runtimes need a running game or graphics device (0 to 22% coverage); `FreeMovementCameraTask` is at 56%.

**Improve**
- Add the two tests above along with their fixes.

## 5. Documentation: 8 / 10

**Positives**
- `IHaveDrawables` explains when the list is read, how to add a part and how to take one out, which is exactly the part a caller would get wrong.
- `RunTimeCollection`, `ServiceLifecycleOrder`, `ICollisionService` and `PreRenderManager` all explain the why, not only the what.

**Negatives**
- `IRuntimeDrawService` and `IRuntimeOverlaidDrawService` still say "Represents a runtime draw manager", which names the class rather than what the service does, and doesn't say which one draws through the camera.
- Restating comments are still common in older files ("Represents an area service.", "Gets or sets the texture box.", "Represents a model mappings."). Carried over.

**Improve**
- Say on the two draw service interfaces that one draws the world through the camera and the other draws on the screen above it.

## 6. Performance: 6.5 / 10

**Positives**
- Collision checks and input allocate nothing per frame beyond the new control state.
- Assets unload once nothing uses them, and holder lists prune themselves.

**Negatives**
- Still not measured.
- Carried over: a new `ControlState` and four lists each frame, a closure in each runtime manager's `Draw` and `Update`, a new `SubArea` and two LINQ sums on every `CompositeImage.Dimensions` read, no culling against `Camera.VisibleArea`, and no broad phase for collisions (by design).
- `AreaCollection.Bounds` reads `TopLeft` twice, and `Width` and `Height` each loop over the sub areas twice. That is fine for debug outlines, but worth caching if bounds are used per frame.

**Improve**
- Measure a frame first, then cull with `Camera.VisibleArea` if drawing is the cost.

## 7. Features: 6.5 / 10

**Positives**
- Drawable groups let multi-layer objects such as tile maps interleave with other drawables.
- Collision detection with project-defined types and rules; a camera that moves, zooms and rotates; layered drawing with a screen-space overlay; simple, tiled, stretched and 9-slice images; animations; text and editable text; JSON input actions; lazy assets; a debug overlay; file logging.

**Negatives**
- Collisions are detected but not resolved (likely Common's job).
- Sound and song assets load but cannot be played, and shaders cannot be used.
- Gamepad input is limited to the quit button.

**Improve**
- Sound playback is still the smallest of these, as the assets already load.

## 8. Build, tooling and repository: 8 / 10

**Positives**
- Builds with no warnings, with warnings as errors and nullable reference types on.
- GitHub Actions builds and tests every push and pull request.

**Negatives**
- Most of the style guide is still checked only by reading.
- No license file, and the fonts have no license text (solution-wide).
- The `CLAUDE_REVIEW*.md` files are git-ignored, so the reviews are not in the history.

**Improve**
- Add `dotnet format --verify-no-changes` to the workflow.

---

## Checklist: what Claude can do to raise the score

### Done (earlier passes)
- [x] Fix duplicate pre-renders, composite image validation, area collection sizes and working-directory paths
- [x] Prune asset holders on checkout
- [x] Move window size, quit key and debug key into `EngineSettings`, and clean up `Engine.cs`
- [x] Inject the draw managers' dependencies and remove every run-time service lookup
- [x] Document the start-up phases, and enforce lifecycle order within a layer
- [x] Store functions by delegate type, then name, and tell missing functions from mistyped ones
- [x] Hide `RunTimeCollection`'s internals, and keep its keys from changing behind its back
- [x] Settle every TODO, add a logging service and replace the `// LOGGING` placeholders
- [x] Share one game across the tests, fixing the test host crash
- [x] Remove LINQ and array allocations from per-frame input
- [x] Split `TextEditor`, and fix backspace, enter and overflow at line breaks
- [x] Write a README, and add a GitHub Actions workflow
- [x] Use `<inheritdoc />` on implementations
- [x] Check animation models at load, and advance animations by the game clock
- [x] Repeat held keys at a fixed rate
- [x] Fix `ImageModelComparer`'s hash, and test text measuring and writing
- [x] Share one tool manifest, and turn on nullable reference types
- [x] Let `ContentAssetProvider` return its conflicts
- [x] Guard the debug counters when there is no debug font
- [x] Pass `color` through images and texture regions
- [x] Replace `DynamicInvoke` with typed model processors
- [x] Notify flag listeners from a copy, and copy dimensions in `SimpleImage.SetDrawDimensions`
- [x] Build independent graphics through `GraphicService`
- [x] Read typed text from `Window.TextInput`
- [x] Add a camera and view transform, make it own its position, and merge the `BeginDraw` overloads
- [x] Check the loading instructions at start-up
- [x] Base the FPS and TPS counters on real time through a `RateMeter`
- [x] Make area edges half-open, with one shared contains test
- [x] Fail at start-up on disk model name collisions, and name the model type on duplicate processors
- [x] Cap queued camera tasks finishing in one frame
- [x] Take the background color from `EngineSettings`
- [x] Fix the five bugs of the 2026-12-18 pass
- [x] Set control contexts up once, when they first become active
- [x] Add collision detection between areas (`ef0bf78` to `d25f98f`)
- [x] Fix `AreaCollection` with negative offsets, the doc slips, required sub area sizes, one-line initializers, read-only `ControlState` lists and `_ =` on discarded results, and test drawing collision area collections (`828f988`)

### First: small (done in `82f4911`)
- [x] Remove the early return in `RunTimeCollection.AddModel`, so a model added and then moved during a visit goes to its new key, with a test (Correctness, Testing)
- [x] Reject a zero-size `TextureBox` on tiled texture regions when building them from a model, with a test (Correctness)
- [x] Remove the body of `IAmAArea.Bounds`, so every area must define its own (Code quality)
- [x] Name `TriggeredAnimation` in its processor, move the pre-render draw order into `ManagerOrderConstants`, and make `ControlState.TypedText` `required` and `init` (Code quality)
- [x] Keep the camera's zoom limits from crossing, so clamping never throws (Correctness)
- [x] Say on `IRuntimeDrawService` and `IRuntimeOverlaidDrawService` which one draws through the camera (Documentation)

### Second: needs the user
- [x] Share one implementation between `RuntimeDrawManager` and `RuntimeOverlaidDrawManager` (and the two debug draw runtimes) (Architecture, Code quality) (`f961e7f`)
- [x] Expose a collision area's simple parts on `IAmACollisionArea`, so the service loops instead of switching (Architecture, carried over). Small, but changes a public interface.
- [x] Share the rectangle and outline code between `SubAreaBase` and `SimpleCollisionAreaBase` through `AreaGeometry` (Code quality, carried over)
- [ ] Pick one policy for unbuildable text models: log and return null, or throw (Code quality, carried over)
- [ ] Decide whether to keep the unused pre-render pipeline and `ShaderAsset` (Architecture, carried over)
- [ ] Register module functions with their types (Architecture, carried over; must stay lean)
- [ ] Try typing in the running editor (Testing, carried over)

### Third: longer work
- [ ] Round positions down (floor) when cutting to pixels, through one helper (Correctness)
- [ ] Measure a frame before any more performance work, then cull with `Camera.VisibleArea` (Performance)
- [ ] Check formatting in CI with `dotnet format --verify-no-changes` (Tooling)

### Later: features
- [ ] Collision response (likely in Common)
- [ ] Sound playback
- [ ] Gamepad input for actions

The first group is done, taking Correctness back to 9.5 and Code quality to 9, for 8.2 overall. Sharing the draw managers is also done, taking Architecture to 9.5, for 8.25. Looping over collision areas' simple parts and sharing the area geometry take Code quality to 9.5, for 8.3. Past that, as before, Performance and Features hold the score down.
