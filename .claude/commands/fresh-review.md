---
description: Do a fresh review of one project and rewrite its review file
argument-hint: <engine | common | leveleditor | basecontent>
---

Do a **fresh review** of the project named here: `$ARGUMENTS`

## Project

Match the name without caring about case. If it is missing or matches none of these, ask which project to review and stop.

| Name | Source | Tests | Review file |
|---|---|---|---|
| engine | `src/Engine` | `src/EngineTests` | `Reviews/CLAUDE_REVIEW_ENGINE.md` |
| common | `src/Common` | `src/CommonTests` | `Reviews/CLAUDE_REVIEW_COMMON.md` |
| leveleditor | `src/LevelEditor` | `src/LevelEditorTests` | `Reviews/CLAUDE_REVIEW_LEVELEDITOR.md` |
| basecontent | `src/BaseContent` | none | `Reviews/CLAUDE_REVIEW_BASECONTENT.md` |

## Steps

1. Read `.claude/REVIEW_GUIDE.md` and follow it exactly. It sets the rules, the layout and the scoring.
2. Measure:
   - Build the whole solution: `dotnet build src/Game.sln`. Record errors and warnings.
   - Run the tests with coverage: `dotnet test src/Game.sln --collect:"XPlat Code Coverage" --results-directory <a new temporary folder>`, and read this project's line and branch rates from the `coverage.cobertura.xml` of its own test project. Note the least-covered classes.
   - Count the project's C# files and lines, and its test lines, leaving out `bin` and `obj`.
3. Read the whole project, folder by folder, without relying on the existing review. Look for bugs, style-guide breaks (see `.claude/CLAUDE.md`), patterns used in one place but not another, missing tests, weak docs, per-frame allocations and missing features. Check each finding against the code before writing it down.
4. Rewrite the review file from scratch in the guide's layout. Keep only the History section from the old file, and add a new line at the top of it: `- <today's date>: Fresh review. <overall> / 10.`
5. Recompute the overall score as the plain average of the scored categories, and the Features score as the average of its subsections.
6. Don't commit. When done, tell the user the overall score and how it moved, the most important new findings, and anything that wasn't read or checked.
