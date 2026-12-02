# Plan: Half-day holidays

> Playbook stage 2 (Design), part 2: execution planning. Status: **APPROVED by user (2026-12-02).**

## 1. Current state (from reading the code)
- `Holiday { Id, Person, Date(string yyyy-MM-dd) }`; uniqueness by (Person, Date) enforced in `HolidayStore.Add` (not in DB).
- Schema is created by `db.Database.EnsureCreated()` in `Program.cs`; there are no EF migrations. `EnsureCreated` does **not** add columns to an existing `holidays.db` → manual, safe upgrade needed.
- Overlap is computed client-side in `index.html` (`people.length > 1`), in both banner and red dot.
- Controller: `GET/POST/DELETE api/holiday`; POST calls Slack (left untouched).
- Tests: MSTest + EF InMemory; `HolidayStoreTests`, `HolidayControllerTests` (Slack tests ignored).

## 2. Design
### 2.1 Data model
```csharp
public enum HolidayPeriod { Full = 0, AM = 1, PM = 2 }
public class Holiday { ...; public HolidayPeriod Period { get; set; } = HolidayPeriod.Full; }
```
- Stored as TEXT (`"Full"|"AM"|"PM"`) via `HasConversion<string>()` in `AppDbContext.OnModelCreating` – readable in the DB, and robust to enum reordering.
- JSON: `JsonStringEnumConverter` (integers disallowed) so the API speaks `"AM"` etc.; missing `period` → `Full`; unknown value → automatic 400 from model binding.

### 2.2 Schema change / migration (SQLite, backward compatible)
New `Data/SchemaUpgrader.cs`, called in `Program.cs` right after `EnsureCreated()`:
1. Only runs for relational providers (`Database.IsRelational()`), skipping InMemory tests.
2. `PRAGMA table_info('Holidays')`; if no `Period` column:
   `ALTER TABLE Holidays ADD COLUMN Period TEXT NOT NULL DEFAULT 'Full';`
3. Idempotent (check-then-alter); a new DB created by `EnsureCreated` already has the column, so it is a no-op.
- Existing rows get `Full` from the column default – no data rewrite, no data loss, safe on re-run.
- Rollback: old code ignores the extra column (EF only selects mapped columns), so rolling back the app needs no DB change. Back up `holidays.db` before first deploy (see deploy doc).
- Why not EF Migrations: the project has none and uses EnsureCreated; introducing migrations would require baselining production – bigger risk than one guarded ALTER. Recorded as a follow-up.

### 2.3 Overlap logic (single source of truth)
New `Services/OverlapCalculator.cs` (pure, static, no Slack dependency):
- `static bool Conflicts(HolidayPeriod a, HolidayPeriod b) => a == Full || b == Full || a == b;`
- `static Dictionary<string, List<string>> GetOverlaps(IEnumerable<Holiday>)` – group by date; include a person if they conflict with at least one other person that day; omit dates with fewer than 2 such people.

### 2.4 API
| Endpoint | Change |
|----------|--------|
| `GET /api/holiday` | Adds `period` on each holiday and top-level `overlaps`. `holidays`, `team` unchanged. |
| `POST /api/holiday` | Body `{person,date,period?}`. Existing row → period updated (upsert, AC3); else inserted. Invalid period → 400. Slack call line left exactly as is. |
| `DELETE /api/holiday` | Unchanged. |

`HolidayStore.Add` becomes upsert for an existing (person,date): update `Period` if different. Existing test `Add_DuplicateHoliday_ShouldNotAddTwice` stays valid (same period → still 1 row).

### 2.5 UI (`wwwroot/index.html`, vanilla JS)
- Add a Full / AM / PM segmented selector beside the hint line (visible once a person is selected); default Full.
- `toggleDay`: none → POST with period; same period → DELETE; different period → POST (update).
- Include `period` in the POST body; store `overlaps` from the API; banner and red dot use `overlaps` instead of `people.length > 1`.
- Calendar cell: small "AM"/"PM" tag per half-day person (dot gets a tiny label in the title and a corner tag). List tags show `· AM`/`· PM`. Legend text for period added. Counts unchanged (AC7).
- Update the help/legend text with one line about half-days.

## 3. Tasks
| ID | Task | Files |
|----|------|-------|
| T1 | Add `HolidayPeriod`, `Holiday.Period` | `Models/Holiday.cs` |
| T2 | EF string conversion | `Data/AppDbContext.cs` |
| T3 | `SchemaUpgrader` + call from startup; enum JSON option | `Data/SchemaUpgrader.cs`, `Program.cs` |
| T4 | Upsert in store | `Data/HolidayStore.cs` |
| T5 | `OverlapCalculator` | `Services/OverlapCalculator.cs` |
| T6 | Controller: return `overlaps`; keep Slack line | `Controllers/HolidayController.cs` |
| T7 | UI changes | `wwwroot/index.html` |
| T8 | Tests (see §5) | `HolidayTracker.Tests/*` |
| T9 | Docs: README.txt, copilot-instructions.md, SDLC artifacts 03–07 | docs + root |

Order: T1 → T2 → T3 → T4 → T5 → T6 → T7, tests alongside T3–T6.

## 4. Risks and mitigations
| Risk | Mitigation |
|------|------------|
| Production DB lacks column → 500 on every call | `SchemaUpgrader` at startup + test on a real SQLite file created with the old schema |
| Concurrent instances racing the ALTER (Railway restarts/overlap) | Single instance; ALTER is wrapped so a "duplicate column" error is tolerated |
| Enum serialisation breaks old clients | Absent `period` defaults to `Full`; response adds fields only |
| Client/server overlap divergence | Overlap computed only on the server |
| Slack inadvertently affected | `SlackService` and its tests not edited; controller's Slack call unchanged |
| `holidays.db` is tracked locally/OneDrive | Tests use temp files, never the real DB; no real DB modified except by normal app startup |

## 5. Test strategy (Slack excluded)
- **OverlapCalculator** (new): Full/Full, Full/AM, AM/AM overlap; AM/PM no overlap; three people (AM, AM, PM → only the AMs); single person none; different dates.
- **HolidayStore** (data): default period Full; stores AM/PM; upsert changes period without duplicate; string conversion round-trips.
- **SchemaUpgrader** (migration): temp SQLite file with old schema + rows → upgrade → rows are `Full`, new inserts work; running twice is a no-op; fresh DB no-op.
- **Controller**: POST default → Full; POST AM → stored; POST update; GET returns `overlaps` with AM/PM not overlapping; invalid-period 400 (model-binding level checked via JSON deserialisation test).
- Regression: all existing Holiday store/controller tests pass untouched. Slack tests are ignored if affected.
- Manual smoke (build log): run app against a copy of the old DB, add AM/PM, verify calendar.

## 6. Definition of done
All ACs in `spec.md` met; non-Slack tests green; review findings in `deploy.md` addressed; docs updated; local deploy checklist done; **no PR / push without a further explicit go-ahead**.

## 7. Deliverables after approval
`build-log.md`, `test-report.md`, `deploy.md` (review, local deploy, rollback, draft PR), `maintain.md` (clearly labelled SIMULATED), README.txt and `.github/copilot-instructions.md` updates.

## 8. Decisions needing your confirmation
1. Overlap computed server-side and returned as `overlaps` in GET (vs client-only).
2. Guarded startup `ALTER TABLE` rather than introducing EF Migrations.
3. Period stored as text (`Full/AM/PM`).
4. Period selector + same-click toggle UX; clicking with a different period changes it.
