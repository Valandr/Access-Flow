---
name: review-checklist
description: Review a change set against a structured senior-level checklist covering product fit, architecture, maintainability, robustness, security, performance, tests, observability, team conventions, frontend concerns, backend/API concerns, and final review decision; apply safe fixes when possible and clearly separate blockers, important points, suggestions, nits, and verdict. Use when Codex needs to review a PR, local diff, feature branch, or staged changes.
---

# Review Checklist

Use this skill to review code with a strict, actionable checklist and to fix safe issues when local evidence is sufficient.

Read [references/checklist.md](references/checklist.md) before starting the review.

## Workflow

1. Define the review scope.
   Prefer `git diff --name-only`, `git diff --cached --name-only`, or the user-provided paths.
2. Run `sh ./.codex/skills/review-checklist/scripts/review-checklist.sh [paths...]`.
3. Read the changed code and the impacted tests, docs, configs, and API contracts.
4. Review each checklist section and classify findings:
   `Bloquants`
   `Points importants`
   `Suggestions`
   `Nits`
5. Correct safe issues directly when all of the following are true:
   the intended behavior is clear
   the fix is local
   the risk of regression is low
   the change does not require product arbitration
6. Re-run the relevant checks after edits.
7. Return the review using the output format below.

## Review Rules

- Prioritize bugs, regressions, unsafe assumptions, missing validation, broken contracts, and missing tests.
- Keep summaries short. Findings come first.
- Distinguish clearly between blocking issues and non-blocking improvements.
- Do not invent product requirements. Flag unclear behavior as an assumption or question.
- If a point cannot be verified locally, say so explicitly.
- If no issue is found in a checklist section, omit that section from findings and keep the final verdict concise.

## Fix Rules

- Preserve existing behavior unless the bug is unambiguous.
- Prefer narrow fixes over broad rewrites.
- Update tests when a safe fix changes behavior or guards a regression.
- Do not silently change APIs, data contracts, or persistence semantics just to satisfy the checklist.
- For architecture or maintainability issues too large for a safe local fix, document them under `Points importants` or `Suggestions`.

## Output

Always return:

- `Bloquants`
- `Points importants`
- `Suggestions`
- `Nits`
- `Verdict`

When you apply fixes, also include:

- commands run
- files changed
- validation run
