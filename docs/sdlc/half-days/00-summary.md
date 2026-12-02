# Half-day holidays: executive summary

**What:** Team Holiday Tracker let people mark a whole day off only. We added **Full / AM / PM** per day, and ran the work through the seven stages of an AI-native software lifecycle, keeping a document for each stage. It is an experiment to illustrate the process, run **locally only** (no deployment, nothing pushed). The original request, purpose and constraints are in [00-intent.md](00-intent.md).

## What changed for users
- Pick Full day, AM or PM before clicking a day; AM/PM tags appear on the calendar and in the list.
- A clash is flagged only when two people are off the **same half** (a full day clashes with anything).
- Holiday counts are unchanged: one per person per day. Existing holidays become Full automatically.

![Calendar with AM/PM tags and overlap banner](img/02-calendar-tags-overlap.png)

## The seven stages

| # | Stage | Artifact | Outcome |
|---|-------|----------|---------|
| 1 | Spec | [01-spec.md](01-spec.md) | Problem, user stories, acceptance criteria; approved |
| 2 | Plan | [02-plan.md](02-plan.md) | Design, safe database upgrade, 4 decisions approved |
| 3 | Build | [03-build-log.md](03-build-log.md) | Backend, UI and migration implemented |
| 4 | Test | [04-test-report.md](04-test-report.md) | 49 non-Slack tests pass (19 new) |
| 5 | Review | [05-review.md](05-review.md) | Code, security and migration review with findings |
| 6 | Deploy | [06-deploy.md](06-deploy.md) | Local run only; real database upgraded, 17 rows kept as Full |
| 7 | Operate/learn | [07-retro.md](07-retro.md) | **Simulated** retro and follow-up backlog |

Demo kit: [08-demo-script.md](08-demo-script.md) (5 minutes; scratch copy, real data untouched).

## Key numbers
- 49 non-Slack tests passing, 19 of them new.
- Local commits: feature `db44c27`, docs `3ddeb55`, then the merge fix and the demo kit (see `git log`). Not pushed, no pull request.

## Honest caveats
- **Stage 7 is simulated.** No real users or production data were involved.
- **Security review was manual.** The Snyk scanner was not available in the session.
- **Slack was deliberately left alone.** A change to only AM/PM still sends a Slack notification, and Slack tests were not run.
- **The real-database backup was taken after the upgrade**, so it is not a pristine pre-change copy (the upgrade is additive and was verified).
- **Process slip:** the build started before the design decisions (plan §8) were formally approved; the approval was recorded afterwards.
- **A merge with the upstream `main` committed unresolved conflict markers in `wwwroot/index.html`**, which broke the page script (no picker, no calendar). It was found while preparing the demo, resolved (kept the upstream tooltips and bank holidays plus the half-day logic) and committed separately. Lesson: run the app and tests after every merge.
