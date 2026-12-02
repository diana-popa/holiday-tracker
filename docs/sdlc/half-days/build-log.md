# Build log: Half-day holidays

> Playbook stage 3 (Build). Artifact: the code diff and generated tests (commit `db44c27`). Approved by user after the Design stage. Scope notes from user: deployment is **local run only**; Railway deployment is out of scope (no Railway or production steps executed). Slack code is untouched.

| Task | Change | Files |
|------|--------|-------|
| T1 | `HolidayPeriod` enum (`Full`, `AM`, `PM`); `Holiday.Period` defaults to `Full` | `Models/Holiday.cs` |
| T2 | Period stored as text via `HasConversion<string>()`, default `Full` | `Data/AppDbContext.cs` |
| T3 | `SchemaUpgrader.Upgrade` adds `Period TEXT NOT NULL DEFAULT 'Full'` if the column is missing (check via `pragma_table_info`); skipped for non-relational providers. Called after `EnsureCreated()`. Enum JSON converter registered with integers disallowed | `Data/SchemaUpgrader.cs`, `Program.cs` |
| T4 | `HolidayStore.Add` is now an upsert: existing (person,date) gets its period updated, otherwise inserted | `Data/HolidayStore.cs` |
| T5 | `OverlapCalculator.Conflicts` / `GetOverlaps` (pure logic) | `Services/OverlapCalculator.cs` |
| T6 | `GET /api/holiday` returns `{ holidays, team, overlaps }`. POST/DELETE and the Slack call are unchanged | `Controllers/HolidayController.cs` |
| T7 | Full/AM/PM picker shown when a person is selected; click toggles (same period removes, different period updates); AM/PM tags on calendar dots and list tags; overlap banner and red dot use server `overlaps`; help text updated. Counts unchanged | `wwwroot/index.html` |
| T8 | Tests (see `test-report.md`) | `HolidayTracker.Tests/HalfDayTests.cs`, `HolidayControllerTests.cs` |

## Notes and deviations
- A running instance of the app (PID 28968, started outside this session) locks `bin\`, so builds and tests were run from a copy of the project in the session `files\ht-test` folder, with no changes to the original `bin`/`obj` and no stop of the user's process.
- Existing `holidays.db` in the project folder was not touched by tests or smoke runs. **It will be upgraded on the next normal app start** (expected).
- `SlackService`, its tests, and the Slack call in the controller were not edited.
- Pre-existing warning CS0436 (`MockHttpMessageHandler` is compiled into both projects) is unrelated and left alone.
- The security scanning tool required by the workspace rules (`securityFindings`/Snyk) is not available in this session; a manual security review is in `deploy.md`.
