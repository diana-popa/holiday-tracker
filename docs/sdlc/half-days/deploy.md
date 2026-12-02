# Deploy: Half-day holidays

> Playbook stage 5 (Deploy). Artifact: a reviewed pull request and release approval. **Both are PENDING:** the push to `origin` is blocked by a 403 permission error (the git credential `diana-popa_mmcgh` has no write access to `diana-popa/holiday-tracker`), so no PR could be opened. **Deployment target is local only (user decision). Railway deployment is out of scope: no Railway or production steps were executed.**

## Review (AI first pass; the human owns approval)
The Snyk/`securityFindings` tool was unavailable, so the security review is manual.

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
| 11 | Process | A merge with upstream `main` committed unresolved conflict markers in `wwwroot/index.html`, which broke the page script. Found while preparing the demo. | High (was live on `origin/main`) | Fixed in `f01cc59` |

Fixes applied during review: the merge-marker fix (#11). Items 5–7 and 10 are pre-existing or out of scope and are recorded in the backlog (`maintain.md`, `next-intent.md`).

Verdict: ready for human review and release approval once the push is possible.

## Release approval and pull request
- [ ] Push to `origin/main` or a branch: **blocked by 403** (no write access for the current credential).
- [ ] Reviewed pull request: **PENDING** (draft description below).
- [ ] Release approval by a human: **PENDING**.

## Local deployment (executed path)
Done so far:
- [x] Published and ran the app locally from a throwaway copy with a seeded scratch database (port 5098), with the Slack webhook config removed from the copy. The calendar and list views were checked in a browser (the AM/AM and Full/PM overlaps flagged, AM/PM not flagged).
- [x] Verified the upgrade of an old-schema database in a smoke test (see `test-report.md`).

Still to do on your real local install (executed 2026-12-02, with user authorization; no holidays were added or changed on the real app):
- [x] Stopped the running instances: the `HolidayTracker.exe` (PID 33464) and the `dotnet run` host (PID 81948) that locked `bin\`, plus the :5098 scratch preview.
- [x] Backed up `HolidayTracker\holidays.db` to `HolidayTracker\backup-<timestamp>\`. **Caveat:** by then the DB had already been upgraded (the previously running instance had restarted on the new build at 17:03, after the code changes), and no `-wal`/`-shm` files existed. So the backup is of the upgraded file, not the pristine pre-change one.
- [x] Started the real app (`dotnet run --no-launch-profile` in `HolidayTracker`, port 5000, with `Slack__WebhookUrl` set empty so nothing can post to Slack).
- [x] `Period` column exists in the real DB; all 17 existing rows are `Full` (read-only check).
- [x] `GET /api/holiday` returns existing holidays with `period: "Full"`. The list view in the browser shows all 17 days with no AM/PM tags, and the counts are unchanged.
- [ ] Manual UI check of adding AM/PM (picker, tags, overlap) is **not done on the real app**, to avoid writing to the real DB. It was checked on the scratch copy (see above).
- [x] Deleted the scratch preview copy.

## Local commits (not pushed)
`db44c27` feature (11 files), `3ddeb55` SDLC docs, `f01cc59` merge-marker fix, `862a9ad` demo kit and summary, `24e6000` untrack SQLite `-shm`/`-wal`, `f9e6f28` ignore `.vs`, a `.gitignore` fix, the intent commit `34c9503`, and the playbook realignment commit. `Q2\README.txt` stays in the parent `Q2` folder, outside the repo.

## Rollback (local)
1. Stop the app.
2. Restore the backed-up `holidays.db`, or keep the upgraded DB: older code ignores the `Period` column.
3. Revert the code files listed in `build-log.md`.

## Railway / Docker reference checklist (NOT EXECUTED, out of scope)
Kept for reference only; no item below was run.
- [ ] The Dockerfile needs no changes; the upgrade runs at startup.
- [ ] Back up the volume before deploying and prefer a single instance.
- [ ] Deploy and check the upgrade in the Railway logs; roll back by redeploying the previous image (the extra column is harmless to old code).

## Draft PR description (not opened)
**Title:** Add half-day holidays (Full / AM / PM)

**What:** Each holiday has a `Period` (`Full` default, `AM`, `PM`). Overlap detection counts only same-half or full-day clashes and is computed server-side (`overlaps` in `GET /api/holiday`). The calendar and list show AM/PM tags, and there's a Full/AM/PM picker. The per-person count is unchanged. Existing DBs are upgraded safely at startup by an idempotent `ALTER TABLE`.

**Not changed:** Slack code and Slack tests.

**Testing:** 49 non-Slack tests pass (19 new), including migration tests on an old-schema SQLite file. End-to-end smoke test on an old-schema DB.

**Risk:** low. The change is additive and a rollback needs no DB change. See `docs/sdlc/half-days/` for the full spec, plan and review.
