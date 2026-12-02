# 00 – Intent

The "why" behind this exercise, captured so every later artifact can be traced back to it.

## Original request (verbatim)
> Run the project back through the lifecycle, either as a refresh or by adding a new feature - give me some suggestions for this before moving on. Once i decide what do to, apply each stage and capture the artifacts as if the whole loop were automated ... based on Anthropic's AI-Native SDLC Playbook. take it step by step, create a plan first, then do changes only after my confirmation

## Purpose
Illustrate and understand the stages of an AI-native software lifecycle using this small example app and one example feature. This is a learning experiment, **not** production use.

## Options considered
The request asked for either a **refresh** of the existing project or a **new feature**. Suggestions were offered to the user before work began, and the user chose a new feature. The individual alternatives that were suggested are not recorded in this repo; add them here if you want the full decision trail.

## Chosen option
**Half-day holidays:** mark a holiday day as Full, AM or PM. There is **no half-day counter** (no 0.5 counting); the per-person count stays one per day.

## Success criteria
- A user can set Full / AM / PM per holiday day; existing holidays become Full.
- Overlap is flagged only when the same half is covered by two people (a full day overlaps with anything).
- Calendar and list views show an AM/PM marker.
- Existing databases are upgraded safely, with no data loss.
- Each stage leaves an artifact (`00` to `08` in this folder), and the tests for the new behavior pass.

## Constraints and decisions
- **Slack is out of scope:** Slack code and tests were not touched or considered, because the test Slack account has expired.
- **Local only:** deployment means running locally. Railway deployment is out of scope, and the Railway items in `06-deploy.md` are a not-executed reference.
- **Plan first, human approval gates:** the spec and plan were written first, with no code changes until the user approved them.
- **No push without an explicit go-ahead.** Commits are local; no PR was opened.
- Git hooks are never bypassed.

## Caveat about the stage list
The stages and artifact list (spec, plan, build, test, review, deploy, operate/learn) were defined by the assistant **from memory of the playbook and have not been verified against Anthropic's AI-Native SDLC Playbook itself**. Treat the mapping as an illustration, not an authoritative reading of the playbook.

## Related
- [00-summary.md](00-summary.md): one-page outcome
- [01-spec.md](01-spec.md) to [08-demo-script.md](08-demo-script.md)
