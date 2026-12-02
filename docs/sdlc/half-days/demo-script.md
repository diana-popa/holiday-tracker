# 08 – 5-minute demo script

Audience: managers / team. Goal: show the half-day feature and how each SDLC stage left an artifact behind.

## Before you start (1 min, off-stage)
```powershell
powershell -File docs\sdlc\half-days\demo\run-demo.ps1
```
Opens a **scratch copy** on http://localhost:5099 with a throwaway DB (Alice, Bob, Carlos, Dana, Eli, Fiona; Dec 2026 examples). Slack is disabled and your real `holidays.db` is never touched. Stop with Ctrl+C. Use another port with `-Port 5100`.

## Talking points

| Time | Show | Say |
|------|------|-----|
| 0:00–0:30 | `summary.md` | "We took one small feature, half-day holidays, through the six stages of Anthropic's AI-Native SDLC Playbook. Every stage ends with an artifact the next one reads." |
| 0:30–1:15 | Calendar, December 2026 | "Before, a day off was all-or-nothing. Now each day can be Full, AM or PM. The AM/PM tag shows next to the person's dot." (`img/02-calendar-tags-overlap.png`) |
| 1:15–2:15 | Click **Alice**, then the **AM / PM / Full day** picker | "Pick a name, pick a type, click days. Clicking the same type again removes the day; a different type changes it." Don't click in the demo if you want the seed data unchanged (it is a throwaway copy, so clicking is safe). (`img/01-picker.png`) |
| 2:15–3:15 | 8 Dec vs 9 Dec vs 10 Dec | "8 Dec: Alice is off AM, Bob PM, so no conflict. 9 Dec: both AM, flagged. 10 Dec: Dana is off all day, Eli PM, flagged." Point at the red banner and the dot on the day. |
| 3:15–3:45 | List tab | "The list shows the same AM/PM markers." (`img/03-list.png`) |
| 3:45–4:30 | `plan.md` and `test-report.md` | "The plan was approved before any code was written. 19 new tests, 49 non-Slack tests pass. Old databases are upgraded safely: existing rows become Full." |
| 4:30–5:00 | `deploy.md`, `maintain.md` | "The review found real issues, and the reviewed PR and release approval are still pending. The Maintain stage is **simulated**, because nothing was run in production. Caveats are in the summary." |

## If something goes wrong
- Port busy: run with `-Port 5100`.
- Page looks empty: hard refresh (Ctrl+F5).
- Reset the demo data: stop the script and run it again.
