---
description: Update one project's review for what changed since its last History entry
argument-hint: <engine | common | leveleditor | basecontent>
---

Do a **partial review** of the project named here: `$ARGUMENTS`

## Project

Match the name without caring about case. If it is missing or matches none of these, ask which project to review and stop.

| Name | Source | Tests | Review file |
|---|---|---|---|
| engine | `src/Engine` | `src/EngineTests` | `Reviews/CLAUDE_REVIEW_ENGINE.md` |
| common | `src/Common` | `src/CommonTests` | `Reviews/CLAUDE_REVIEW_COMMON.md` |
| leveleditor | `src/LevelEditor` | `src/LevelEditorTests` | `Reviews/CLAUDE_REVIEW_LEVELEDITOR.md` |
| basecontent | `src/BaseContent` | none | `Reviews/CLAUDE_REVIEW_BASECONTENT.md` |

## Steps

1. Read `.claude/REVIEW_GUIDE.md` and follow it exactly, then read the current review file.
2. Find what changed: take the date of the newest History line, and list the commits since then that touch the project's source or test folders (`git log --since=<date> --stat -- <source> <tests>`), plus any uncommitted changes there (`git status`, `git diff`). If nothing changed, say so and stop without editing the file.
3. Read the changed code. For each change:
   - If it fixes a finding or finishes a work list or Speculative item, delete that finding and item.
   - If it adds a bug, a style-guide break (see `.claude/CLAUDE.md`), a break from a pattern the project uses elsewhere, a gap in tests or docs, or a new feature, add it to the right section, the work list, or a Features subsection. A change that is only worth making once a need shows goes in the Speculative section instead.
   - Check every claim against the code before writing it.
4. Re-run the measures: build `src/Game.sln`, run the tests with coverage (`dotnet test src/Game.sln --collect:"XPlat Code Coverage" --results-directory <a new temporary folder>`, reading this project's rates from its own test project's `coverage.cobertura.xml`), and recount the size. Update the Basis table.
5. Adjust only the scores the changes affect, recompute the Features average and the overall average, and update the work list's closing sentence.
6. Add a History line at the top: `- <today's date>: Partial review of <what changed, briefly>. <overall> / 10.`
7. Don't commit. When done, tell the user what changed in the review, the new overall score, and what wasn't re-read.
