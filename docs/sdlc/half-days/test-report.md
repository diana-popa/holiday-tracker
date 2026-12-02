# Test report: Half-day holidays

> Playbook stage 4 (Test). Artifact: verification results. Slack tests excluded by user decision (`--filter "FullyQualifiedName!~Slack"`).

## Result
**49 passed, 0 failed, 0 skipped** (MSTest, .NET 8, run from a clean copy; 19 of the 49 are new).

## New tests
| Layer | Test | Covers |
|-------|------|--------|
| Overlap | `Conflicts_FollowsHalfDayRules` (7 data rows) | Full/Full, Full/AM, PM/Full, AM/AM, PM/PM = overlap; AM/PM and PM/AM = none (AC5) |
| Overlap | `GetOverlaps_AmAndPm_NoOverlap` | AM + PM same day is not an overlap |
| Overlap | `GetOverlaps_ThreePeople_OnlyConflictingListed` | AM, AM, PM → only the two AM people listed |
| Overlap | `GetOverlaps_FullDayWithHalfDay_BothListed` | full day overlaps with any half |
| Overlap | `GetOverlaps_DifferentDatesOrSinglePerson_NoOverlap` | no false positives |
| Data | `Holiday_DefaultPeriod_IsFull` | AC1 default |
| Data | `Add_ExistingDayWithNewPeriod_UpdatesWithoutDuplicate` | AC3 |
| Data | `Period_IsPersistedAsText_AndRoundTrips` | real SQLite file, stored as `"PM"` text |
| Migration | `SchemaUpgrader_OldDatabase_AddsColumnAndKeepsRowsAsFull` | old-schema file with rows → rows kept as `Full`, new inserts work (AC6) |
| Migration | `SchemaUpgrader_RunTwiceAndOnFreshDatabase_IsNoOp` | idempotency; fresh DB |
| Migration | `SchemaUpgrader_InMemoryProvider_IsSkipped` | test providers unaffected |
| Controller | `Add_WithPeriod_StoresPeriod_AndUpdateChangesIt` | AC2/AC3 via controller |
| Controller | `GetAll_ReturnsOverlaps_AmPmNotOverlapping_AmAmOverlapping` | AC4/AC5 via controller |
| Controller | `Json_PeriodDeserialisation_DefaultsToFull_AndRejectsInvalid` | missing period → `Full`; `"Lunch"` and integer `1` rejected (AC2) |

## Regression
All pre-existing non-Slack store and controller tests pass unchanged.

## End-to-end smoke (real app, old-schema DB, port 5099, temp copy)
Script `files\smoke.py`: created a DB with the old schema and one row, started the app, then:

| Step | Result |
|------|--------|
| GET on legacy row | returned with `period: "Full"` (migration worked) |
| POST without `period` | 200 (stored Full) |
| POST AM / PM | 200 |
| POST `"Lunch"` | **400** |
| POST update to PM | 200, still one row per person per day |
| GET overlaps | Alice+Bob (Full/Full) and Carlos+Dana (PM/PM) flagged |

## Not covered
- Browser UI interactions (picker, tags, red dot) are not automated; verify manually (see below).
- Manual UI checklist: select a name → picker appears; add AM; click again → removes; click with PM selected → changes; AM vs PM for two people shows no red dot; AM vs AM shows it; list view shows the AM/PM tag; counts unchanged.
