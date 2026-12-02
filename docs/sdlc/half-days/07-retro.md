# 07 – Retro (SIMULATED operate / learn stage)

> **SIMULATED.** The app was not deployed and no real usage, telemetry or user feedback exists. Everything below is illustrative of what the Operate/Learn stage would produce in an automated loop.

## Simulated signals (illustrative, not real)
- Hypothetical adoption: several team members use AM/PM within the first sprint.
- Hypothetical observation: fewer false overlap warnings on mixed AM/PM days.
- Hypothetical feedback: "I want to see AM/PM in the Monday summary."

## What the loop actually showed (real)
- The spec stage caught a real hazard early: `EnsureCreated` doesn't alter existing tables, so the feature needed a safe migration.
- Moving overlap logic server-side made it unit-testable, which removed duplicate client logic.
- The build was blocked by a running app locking `bin\`; the workaround (test in a copy) worked, but a CI-like clean build would avoid this.
- Plan-first plus approval gate kept scope under control (Slack and deploy dropped on request).

## Learnings
- Write acceptance criteria that map 1:1 to tests; it made the test report easy.
- Schema changes without migrations need explicit idempotent upgrade code and a real-file test.
- Keep the AI to a narrow scope boundary (Slack) and record the resulting side effects (finding 7 in the review).

## Follow-up backlog
1. Slack: show AM/PM in notifications and weekly summary; don't notify when only the period changes.
2. Unique index on Holidays (Person, Date) to stop race duplicates.
3. Adopt EF Migrations (baseline first) instead of the startup ALTER.
4. Escape person names in the UI (`innerHTML`/`onclick`) to remove the pre-existing XSS risk.
5. Fix the duplicate `MockHttpMessageHandler` (CS0436).
6. Browser-level UI tests (e.g. Playwright) for the picker and tags.
7. Optional: 0.5-day counting, if the team decides it wants it.
8. Docker/Railway verification once deployment is back in scope.
