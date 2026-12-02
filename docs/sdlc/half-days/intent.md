# 00 – Intent

The "why" behind this exercise, captured so every later artifact can be traced back to it.

## Original request (verbatim)
> Run the project back through the lifecycle, either as a refresh or by adding a new feature - give me some suggestions for this before moving on. Once i decide what do to, apply each stage and capture the artifacts as if the whole loop were automated ... based on Anthropic's AI-Native SDLC Playbook. take it step by step, create a plan first, then do changes only after my confirmation

## Purpose
Illustrate and understand the stages of an AI-native software lifecycle using this small example app and one example feature. This is a learning experiment, **not** production use.

## Options considered
The request asked for either a **refresh** of the existing project or a **new feature**. These were offered before work began:

**Refresh**
1. Modernise the stack: .NET 8 to .NET 10, packages, Dockerfile.
2. Harden and audit: security review (Slack webhook, no auth, committed `holidays.db`) and coverage gaps.

**New feature**
3. Slack slash command / `/off` bot.
4. Leave types and half-days with a per-person allowance counter.
5. iCal / Outlook feed.
6. Sprint-aware overlap alerts (2+ people off during sprint dates).
7. Custom bank-holiday sources / more countries.

## Chosen option
**Option 4 in a reduced form: half-day holidays without the counter.** A holiday day can be Full, AM or PM; there is **no half-day counter** (no 0.5 counting) and no leave types. The per-person count stays one per day.

## Success criteria
- A user can set Full / AM / PM per holiday day; existing holidays become Full.
- Overlap is flagged only when the same half is covered by two people (a full day overlaps with anything).
- Calendar and list views show an AM/PM marker.
- Existing databases are upgraded safely, with no data loss.
- Each playbook stage leaves an artifact (see [summary.md](summary.md)), and the tests for the new behavior pass.

## Constraints and decisions
- **Slack is out of scope:** Slack code and tests were not touched or considered, because the test Slack account has expired.
- **Local only:** deployment means running locally. Railway deployment is out of scope, and the Railway items in `deploy.md` are a not-executed reference.
- **Plan first, human approval gates:** the spec and plan were written first, with no code changes until the user approved them.
- **No push without an explicit go-ahead.** Commits are local; no PR was opened.
- Git hooks are never bypassed.

## Caveat about the stage list
The first version of this exercise used a 7-stage list (spec, plan, build, test, review, deploy, operate/learn) that the assistant defined **from memory of the playbook, without verifying it**. It was later realigned to the six stages of Anthropic's AI-Native SDLC Playbook (Plan, Design, Build, Test, Deploy, Maintain); the mapping is in [summary.md](summary.md). The summary of the playbook used for the realignment was supplied by the user and has not been independently checked either.

## Related
- [summary.md](summary.md): one-page outcome
- [spec.md](spec.md), [plan.md](plan.md), [build-log.md](build-log.md), [test-report.md](test-report.md), [deploy.md](deploy.md), [maintain.md](maintain.md), [demo-script.md](demo-script.md)
- [next-intent.md](next-intent.md): draft intent for the next cycle
