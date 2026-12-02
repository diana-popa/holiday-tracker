- @azure Rule - Use Azure Tools - When handling requests related to Azure, always use your tools.
- @azure Rule - Use Azure Best Practices - When handling requests related to Azure, always invoke your `azmcp_bestpractices_get` tool first.
- @azure Rule - Enable Best Practices - If you do not have an `azmcp_bestpractices_get` tool ask the user to enable it.

## Project notes: half-day holidays
- `Holiday.Period` is `HolidayPeriod` (`Full` default, `AM`, `PM`), stored as text. One row per (person, date); `HolidayStore.Add` updates the period of an existing row.
- The schema is created with `EnsureCreated()`, which never alters existing tables. New columns need an idempotent upgrade in `Data/SchemaUpgrader.cs`, called from `Program.cs`, plus a test on an old-schema SQLite file.
- Overlap rules live only in `Services/OverlapCalculator.cs` (full day overlaps with anything; same half overlaps; AM/PM do not). The UI uses the `overlaps` field of `GET /api/holiday`; do not re-implement them in JavaScript.
- Per-person counts stay one per day (no 0.5 logic).
- The JSON enum converter (integers not allowed) is registered in `Program.cs`; invalid periods return 400.
- If the app is running, it locks `bin\`; run tests from a copy or stop the app first.
- SDLC artifacts for this feature are in `docs/sdlc/half-days/`.
