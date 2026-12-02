# Half-day holidays: executive summary

**What:** Team Holiday Tracker let people mark a whole day off only. We added **Full / AM / PM** per day and ran the work through the **six-stage loop of Anthropic's AI-Native SDLC Playbook** (Plan, Design, Build, Test, Deploy, Maintain). In the playbook, AI does the first pass of each stage, humans own the approval gates, and each stage ends by committing an artifact the next stage reads. This is an experiment to illustrate the process, run **locally only**. The original request, purpose and options are in [intent.md](intent.md).

## What changed for users
- Pick Full day, AM or PM before clicking a day; AM/PM tags appear on the calendar and in the list.
- A clash is flagged only when two people are off the **same half** (a full day clashes with anything).
- Holiday counts are unchanged: one per person per day. Existing holidays become Full automatically.

![Calendar with AM/PM tags and overlap banner](img/02-calendar-tags-overlap.png)

## Playbook stages mapped to our artifacts

| # | Playbook stage | Artifact | Status |
|---|----------------|----------|--------|
| 1 | Plan | [intent.md](intent.md) | Done; approved by the user |
| 2 | Design | [spec.md](spec.md), [plan.md](plan.md) | Done; both signed off by the user (2026-12-02) |
| 3 | Build | [build-log.md](build-log.md), commit `db44c27` (code and tests) | Done |
| 4 | Test | [test-report.md](test-report.md) | Done; 49 non-Slack tests pass (19 new) |
| 5 | Deploy | [deploy.md](deploy.md) (review, local deploy, rollback, draft PR) | Local deploy done. **Reviewed PR and release approval are PENDING** (push blocked by a 403 permission error) |
| 6 | Maintain | [maintain.md](maintain.md), then [next-intent.md](next-intent.md) | **Simulated**; the next intent is a draft awaiting approval |

Human approval gates: the intent, spec and plan sign-offs (plus an explicit go-ahead before any push). Demo kit: [demo-script.md](demo-script.md) (5 minutes; scratch copy, real data untouched).

## Key numbers
- 49 non-Slack tests passing, 19 of them new.
- Local commits (not pushed): `db44c27` feature, `3ddeb55` docs, `f01cc59` merge fix, `862a9ad` demo kit and summary, `24e6000` untrack SQLite runtime files, `f9e6f28` ignore `.vs`, a `.gitignore` fix, `34c9503` intent, and the playbook realignment commit (`git log` has the exact list). No pull request.

## Honest caveats
- **Our first stage list was from memory.** The original 7-stage list (spec, plan, build, test, review, deploy, retro) was defined by the assistant from memory of the playbook and not verified against it. It was then realigned to the six playbook stages above (the playbook description came from the user and was not independently checked).
- **The Maintain stage is simulated.** No real users or production data were involved.
- **Release is not complete.** There is no reviewed PR or release approval yet, because the push to `origin` fails with a 403 (the credential has no write access).
- **Security review was manual.** The Snyk scanner was not available in the session.
- **Slack was deliberately left alone** (the test account has expired). A change to only AM/PM would still notify Slack, and Slack tests were not run.
- **The real-database backup was taken after the upgrade**, so it is not a pristine pre-change copy (the upgrade is additive and was verified).
- **Process slip:** the build started before the design decisions (plan §8) were formally approved; the approval was recorded afterwards.
- **A merge with upstream `main` committed unresolved conflict markers in `wwwroot/index.html`**, which broke the page script (no picker, no calendar) and reached `origin/main`. It was found while preparing the demo and fixed locally in `f01cc59`; the fix is not pushed yet. Lesson: run the app and tests after every merge.
