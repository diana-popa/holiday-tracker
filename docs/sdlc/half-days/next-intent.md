# Next intent (DRAFT: needs user approval)

> Playbook stage 1 (Plan) of the **next** cycle. Seeded from the backlog in [maintain.md](maintain.md), which is simulated, plus real findings in [deploy.md](deploy.md). **Status: DRAFT. Nothing here is approved or started.**

## Purpose
Close the loop on the half-day feature: remove the known gaps and risks, so the feature could be released for real.

## Candidate scope (the user picks and orders)
1. **Slack:** show AM/PM in notifications and the weekly summary, and do not notify when only the period changes. *(Currently out of scope: the Slack test account has expired.)*
2. **Data integrity:** unique index on Holidays (Person, Date) to stop race duplicates.
3. **Schema management:** adopt EF Migrations (baseline first) instead of the startup `ALTER TABLE`.
4. **Security:** escape person names in the UI (`innerHTML` / `onclick`) to remove the pre-existing XSS risk.
5. **Build hygiene:** fix the duplicate `MockHttpMessageHandler` (CS0436), and the app project compiling the tests folder, which breaks a plain `dotnet publish`.
6. **UI tests:** browser-level tests (e.g. Playwright) for the picker, tags and overlap banner.
7. **Optional:** 0.5-day counting, if the team decides it wants it.
8. **Deployment:** Docker/Railway verification once deployment is back in scope.
9. **Process:** merge hygiene (run the app and tests after every merge) and obtaining push access for a reviewed PR.

## Success criteria (to be agreed)
- Each chosen item has acceptance criteria in a new `spec.md` and passing tests.
- No regression in the 49 existing non-Slack tests.

## Constraints (carried over, to be confirmed)
- Plan-first with human approval gates; no push without an explicit go-ahead.
- Slack and Railway stay out of scope unless the user brings them in.

## Approval
- [ ] Approved by user: ______ (date)
