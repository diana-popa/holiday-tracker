# 05 – Review: Half-day holidays

> SDLC stage 5 (Review). AI self-review of the diff; the human remains the approver. The Snyk/securityFindings tool was unavailable, so security review is manual.

## Findings
| # | Area | Finding | Severity | Status |
|---|------|---------|----------|--------|
| 1 | Migration | `ALTER TABLE` is a fixed string, with no user input. Check-then-alter is idempotent. Existing rows default to `Full`; no data rewrite. | Info | OK, tested |
| 2 | Migration | Two instances starting at once could both try the ALTER; the second would fail on "duplicate column". The app runs a single local instance, and the plan notes this. | Low | Accepted (local only) |
| 3 | Migration | EF Core model has `HasDefaultValue(Full)` with a string conversion; a `Full` insert uses the default rather than an explicit value, which is harmless. | Info | OK |
| 4 | Security | Input validation: invalid `period` strings and integers get 400 from the model binder (tested at JSON level and in the smoke run). | Info | OK |
| 5 | Security | No raw SQL with user data; EF parameterises all queries. The new UI renders `h.period` only from the closed enum, so there is no new XSS surface. Person names were already interpolated into `innerHTML`/`onclick` (pre-existing; `selectPerson('${name}')` and team names). | Medium (pre-existing) | Not changed, in backlog |
| 6 | Correctness | `GetOverlaps` uses `Person` names; the same person can't appear twice per date because of the upsert. A race across concurrent POSTs could still create duplicates (no unique index; pre-existing). | Low (pre-existing) | Backlog: unique index on (Person, Date) |
| 7 | Correctness | A POST to change the period still calls `NotifyHolidayAdded` (Slack), as the controller always did. Left as is by user decision, so Slack may be notified when only a period changes. | Low | Documented, out of scope |
| 8 | Compatibility | Response only adds fields; old clients that omit `period` get `Full`. Rolling the code back is safe: the extra column is ignored by old EF code. | Info | OK |
| 9 | UI | Calendar cells now show an extra tag per half-day dot (max 4 people shown). Narrow cells may wrap; acceptable. | Low | Manual check |
| 10 | Maintainability | The pre-existing duplicate `MockHttpMessageHandler` type warning (CS0436) remains. | Info | Backlog |

## Fixes applied during review
- None required beyond the original implementation. Items 5–7 and 10 are pre-existing or out of scope and are recorded in the backlog (07).

## Verdict
Ready for deploy-prep, subject to a manual UI check.
