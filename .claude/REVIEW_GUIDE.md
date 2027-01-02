# Review guide

Each project has a review in the `Reviews/` folder at the repository root, `Reviews/CLAUDE_REVIEW_<PROJECT>.md` (`ENGINE`, `COMMON`, `LEVELEDITOR`, `BASECONTENT`). A review scores the project, says what is good and bad about it, and keeps a list of work that would improve it. Follow these rules when writing or updating one.

## Updating a review

- **After work from the list:** remove the finished items from the list and their findings from the sections, adjust the scores they affect, recompute the overall average, and add a History line.
- **Fresh review** (`/fresh-review <project>`): read the whole project again without relying on the existing text, re-run the measures, and rewrite every section. Note it in History.
- **Partial review** (`/partial-review <project>`): re-read only what changed since the last History entry, update the findings, scores and measures it affects, and say so in the History line.

## Rules

- **One project per review.** A review covers one project and its test project, nothing else. A finding that lives in another project goes in that project's review.
- **Don't reference other projects.** Write each review so it stands on its own. `Engine` depends on nothing, so its review never mentions `Common`, `LevelEditor` or `BaseContent`. A project may mention a project it depends on only when a finding can't be explained without it, and never a project that depends on it.
- **Describe the project as it is now.** Everything above the History section describes the current code. It does not mention commits, dates, earlier scores, what was fixed or changed, or how long something has been open ("was 8", "now fixed", "carried over", "since the last review"). When something is fixed, delete it from the review instead of saying it was fixed.
- **Completed work is removed, not ticked.** When an item on the work list is done, delete it from the list and from the section that raised it, and add a line to History.
- **Speculative changes get their own section.** A change that is only worth making once a need shows (a scenario that shows a cost, something that needs an API, a feature that depends on it) goes in the Speculative section, not the work list, and says what would make it worth doing. A section's Improve list points there rather than repeating it, and a speculative change doesn't lower a score on its own. When its need shows, move it to the work list.
- **Plain, specific language.** Name the type or member (`RunTimeCollection.AddModel`), say what goes wrong and when, and say why it matters. Use short sentences and full words.
- **Only claim what was checked.** Findings come from reading the code, the build and the tests. If something wasn't checked (for example, the app wasn't run), the Basis line says so.

## Layout

Use these parts, in this order.

1. **Title**: `# Claude Review: <Project>`.
2. **Introduction**: one or two sentences on what the project is and what the review covers.
3. **Basis**: one sentence on how the review was done (full read or only some areas, build, tests, coverage), then a table of measures: build result, tests, coverage, size.
4. **Scorecard**: a table with one row per category and an **Overall (average)** row. The overall score is the plain average of the scored categories, rounded to two decimals at most. A category with too little to judge is marked `— (not scored)` and left out of the average.
5. **One section per category**, numbered, in this order, each titled with its score (`## 1. Architecture and design: 9 / 10`):
   1. Architecture and design
   2. Code quality and consistency
   3. Correctness and robustness
   4. Testing
   5. Documentation
   6. Performance
   7. Build, tooling and repository
   8. Convention consistency
   9. Features

   Each section has three lists: **Positives**, **Negatives** and **Improve**. Improve says what would raise the score.

   **Convention consistency** judges whether the project solves the same problem the same way everywhere, which Code quality and consistency does not cover: that section checks each file against the style guide, this one compares the patterns across files. Look for an established pattern (such as `NamedType` for identifiers) that some code should use but doesn't, several ways of doing one job (such as building live objects from disk models), parallel parts that don't match (such as the update and draw runtimes), and names that break the project's naming scheme. When two parts differ for a good reason, say so as a positive, so the difference isn't raised again.
6. **Features** is the last category. It opens like the other sections, with **Positives**, **Negatives** and **Improve** lists that judge the feature set as a whole: its breadth, how well the features fit together, and the biggest gaps. Then it has a subsection for each major feature of the project (`### Collisions: 7 / 10`). Pick the features that matter to someone using the project, such as "Camera" or "Tile maps", not internal parts. Include features the project is expected to have but lacks or barely has, scored low, so gaps count. Each subsection starts with a sentence or two on what the feature does, then has its own Positives, Negatives and Improve. The Features score is the average of its subsection scores.
7. **Work list**: `## Work list`, the open work that would raise the score, as plain bullets grouped under these headings, leaving out empty groups:
   - **Small**: quick fixes Claude can make without asking.
   - **Needs the user**: decisions or changes to public interfaces the user should agree to first.
   - **Longer work**: larger changes.
   - **Features**: new features.

   Each item says which category it helps, in brackets (`(Correctness)`). End with one sentence on what the list would do to the score.
8. **Speculative**: `## Speculative`, the changes that wait on a need, as plain bullets. Each says the change, the category it would help in brackets, and what would make it worth doing (`- Add a spatial index for culling (Performance). When scenes grow well past the 10,000 tiles measured.`). Leave the section out when there are none.
9. **History**: `## History`, the only place for the past. Brief dated notes, newest first, one line each: what was reviewed or done and the overall score after it (`- 2026-12-30: Fresh review. 8.3 / 10.`). Don't use commit hashes. Keep it short; merge or drop old lines when it grows long.
