---
name: code-hygiene
description: Enforce code hygiene by checking for long files, overly large functions, mixed responsibilities, dead code, duplicated logic, and committed console.log statements; apply safe fixes when possible and report remaining refactors. Use when Codex needs to clean, review, or harden code before commit or PR.
---

# Code Hygiene

Use this skill to verify and improve maintainability without changing behavior.

## Workflow

1. Identify the scope.
   Prefer the modified files from `git diff --name-only`.
   If the user names paths, inspect those paths first.
2. Run `./.codex/skills/code-hygiene/scripts/audit-code-hygiene.sh [paths...]`.
3. Run targeted searches when needed:
   `rg -n "console\\.log" <paths>`
   `rg -n "TODO|FIXME|HACK" <paths>`
   `rg -n "unused|obsolete|deprecated" <paths>`
4. Inspect each flagged file before editing.
5. Apply safe fixes directly.
6. Re-run the audit and the project quality gates affected by the changes.

## What To Enforce

- Keep files short.
  Prefer extracting cohesive helpers, components, services, or value objects once a file becomes hard to scan.
  Treat files above roughly 300 lines as a review trigger, not an automatic split.
- Keep functions simple.
  Treat functions above roughly 40 lines as a review trigger.
  Extract helpers when one function validates, transforms, persists, and formats in the same block.
  Flatten deeply nested branches when a guard clause makes the intent clearer.
- Keep one responsibility at a time.
  Split orchestration from business rules.
  Split framework or IO details from domain logic.
  Avoid functions that both decide policy and perform transport, persistence, or rendering.
- Remove dead code.
  Delete unused private helpers, unreachable branches, stale comments, and obsolete parameters when local evidence is clear.
  Do not remove public API surface or behavior that may be used externally without proof.
- Reduce duplication.
  Extract a shared helper only when repeated code expresses the same rule and the shared abstraction stays simpler than the duplicated code.
  Do not create vague utility layers.
- Remove `console.log`.
  Replace with the project logging mechanism when logging is still needed.
  Delete debug output entirely when it has no runtime value.

## Fix Rules

- Preserve behavior first.
- Prefer small refactors over broad rewrites.
- Edit the smallest safe scope that resolves the issue.
- Add or update tests when a refactor changes control flow or extracts business logic.
- If a file is long but internally coherent, note it as a follow-up instead of forcing an artificial split.
- If dead code or duplication is only suspected, report it instead of guessing.

## Output

Report:

- commands run
- files changed
- issues fixed
- remaining hygiene risks
- validation run
