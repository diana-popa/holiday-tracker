# Spec: Half-day holidays

> Playbook stage 2 (Design), part 1: the spec. Method: the human states intent ([intent.md](intent.md)), the AI drafts the spec and resolves ambiguity by asking, the human signs off.
> Status: **APPROVED by user (2026-12-02)**

## 1. Problem
Team members sometimes take only a morning or an afternoon off. Today the tracker only records whole days, so a half-day is either logged as a full day (over-reporting absence, false overlap warnings) or not logged (under-reporting). Sprint planning needs accurate "who is actually around" data.

## 2. Goals / Non-goals
**Goals**
- Each holiday carries a period: `Full` (default), `AM`, or `PM`.
- Overlap detection only flags days where people are really off at the same time.
- Calendar and list views show the period.
- Existing data and existing API clients keep working unchanged.

**Non-goals (user decisions)**
- No 0.5-day counting; the per-person count stays one per day.
- No Slack changes: `SlackService`, notifications and Slack tests are untouched and ignored.
- No change to bank-holiday handling, team management, or authentication.

## 3. User stories
1. As a team member, I want to mark a day as AM, PM or full day so my real availability is shown.
2. As a team member, I want existing holidays to remain full days so nothing changes unexpectedly.
3. As a team member, I want to change a day's period without deleting and re-adding it.
4. As a scrum master, I want overlaps flagged only when people are off at the same time (AM/AM, PM/PM, or either with a full day) so I don't get false alarms.
5. As any viewer, I want to see AM/PM on the calendar and list at a glance.

## 4. Acceptance criteria
| # | Criterion |
|---|-----------|
| AC1 | `Holiday` has a `Period` field with values `Full`, `AM`, `PM`; the default is `Full`. |
| AC2 | `POST /api/holiday` without `period` stores `Full` (old clients unaffected). With `period` of `AM`/`PM`/`Full` stores it. Any other value returns HTTP 400. |
| AC3 | Posting an existing (person, date) with a different period updates that row's period; it never creates a second row (one row per person per day is preserved). |
| AC4 | `GET /api/holiday` returns each holiday with `period` (string) plus a server-computed `overlaps` map `{ "YYYY-MM-DD": ["Person", ...] }`; existing `holidays` and `team` properties remain. |
| AC5 | Overlap rule: two people overlap on a date if either is `Full`, or both are the same half. AM + PM = no overlap. For 3+ people, a person is included if they overlap with at least one other person that day. |
| AC6 | Existing databases (no `Period` column) are upgraded on startup with all existing rows = `Full`, without data loss. Startup is idempotent on already-upgraded and on brand-new databases. |
| AC7 | Per-person day count is unchanged (a half-day counts as 1 day in chips, legend and list). |
| AC8 | Calendar cell shows a small "AM"/"PM" marker for half-days (nothing for full days); list view tags show "AM"/"PM" as well. |
| AC9 | The UI has a Full / AM / PM selector for the selected person; clicking an empty day adds it with the chosen period; clicking an existing day with the same period removes it; with a different period changes it. |
| AC10 | Existing non-Slack tests pass unchanged; new tests cover data, controller and overlap logic. |

## 5. Open questions – resolved
| Question | Resolution |
|----------|------------|
| Counter semantics (0.5)? | Out: count stays 1 per day (user). |
| Schema creation / existing DBs? | App uses `EnsureCreated()`, which never alters existing tables → add an idempotent startup step that adds the column if missing (see plan). |
| Slack message shows period? | Out of scope (user). Slack is not touched. |
| Where is overlap computed? | Server-side, single tested source of truth (my recommendation; reverses nothing the user said). Flag if you prefer to keep it client-side. |
| Can one person have AM and PM as separate rows? | No; AM+PM is simply `Full`. One row per person per day is kept. |
| Weekends / bank holidays? | Unchanged. |
| Click UX? | Period selector + same click toggle (recommendation). |

## 6. Assumptions and risks (carried to plan)
- The deployed Railway SQLite file may be old; the column migration must tolerate that.
- No test infrastructure for a real SQLite file today; migration tests need a SQLite in-memory/file connection (Microsoft.EntityFrameworkCore.Sqlite is already referenced by the main project).
