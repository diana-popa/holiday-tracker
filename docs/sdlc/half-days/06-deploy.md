# 06 – Deploy prep: Half-day holidays

> SDLC stage 6 (Deploy). **Deployment target is local only (user decision). Railway deployment is out of scope: no Railway or production steps were executed.** Nothing has been committed, pushed, or opened as a PR.

## Local deployment (executed path)
Done so far:
- [x] Published and ran the app locally from a throwaway copy with a seeded scratch database (port 5098), with the Slack webhook config removed from the copy. The calendar and list views were checked in a browser (the AM/AM and Full/PM overlaps flagged, AM/PM not flagged).
- [x] Verified the upgrade of an old-schema database in a smoke test (see 04).

Still to do on your real local install (executed 2026-12-02, with user authorization; no holidays were added or changed on the real app):
- [x] Stopped the running instances: the `HolidayTracker.exe` (PID 33464) and the `dotnet run` host (PID 81948) that locked `bin\`, plus the :5098 scratch preview.
- [x] Backed up `HolidayTracker\holidays.db` to `HolidayTracker\backup-<timestamp>\`. **Caveat:** by then the DB had already been upgraded (the previously running instance had restarted on the new build at 17:03, after the code changes), and no `-wal`/`-shm` files existed. So the backup is of the upgraded file, not the pristine pre-change one.
- [x] Started the real app (`dotnet run --no-launch-profile` in `HolidayTracker`, port 5000, with `Slack__WebhookUrl` set empty so nothing can post to Slack).
- [x] `Period` column exists in the real DB; all 17 existing rows are `Full` (read-only check).
- [x] `GET /api/holiday` returns existing holidays with `period: "Full"`. The list view in the browser shows all 17 days with no AM/PM tags, and the counts are unchanged.
- [ ] Manual UI check of adding AM/PM (picker, tags, overlap) is **not done on the real app**, to avoid writing to the real DB. It was checked on the scratch copy (see above).
- [x] Deleted the scratch preview copy.

## Local commit
- [x] Committed locally in the `HolidayTracker` git repo on `main`: `db44c27` "Add half-day holidays (Full/AM/PM)" (11 files: code, tests, `.github/copilot-instructions.md`). Not pushed; no PR.
- These SDLC artifacts (`docs\sdlc\half-days\`) were moved into the repo and committed in a second local commit. `README.txt` stays in the parent `Q2` folder, outside the repo.

## Rollback (local)
1. Stop the app.
2. Restore the backed-up `holidays.db`, or keep the upgraded DB: older code ignores the `Period` column.
3. Revert the code files listed in 03.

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
