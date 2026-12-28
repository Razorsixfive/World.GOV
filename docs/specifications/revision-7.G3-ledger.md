# 7.G3 comparison ledger

[Report](revision-7.G3-implementation.md) · [Frozen definitions](revision-7.G3-protocol.md) · [Reader sample](revision-7.G3-weeks.md)

Each pair compares the same calendar and inputs. Cells show repeated pairs over comparable pairs, legacy → contextual, then contextual minus legacy in percentage points. Undefined ratios are unavailable. No averaging across seeds. All six final failure lists are empty.

| Roster and seed | Optional sequence | Unchanged lead | Raw headline | Raw body | Grouped headline | Grouped body |
|---|---|---|---|---|---|---|
| original-101 | 112/112 → 6/42 (-85.71) | 145/145 → 66/145 (-54.48) | 139/345 → 91/345 (-13.91) | 63/345 → 16/345 (-13.62) | 139/345 → 83/337 (-15.66) | 63/345 → 15/337 (-13.81) |
| original-202 | 112/112 → 4/43 (-90.70) | 145/145 → 67/145 (-53.79) | 139/345 → 89/345 (-14.49) | 63/345 → 12/345 (-14.78) | 139/345 → 83/338 (-15.73) | 63/345 → 9/338 (-15.60) |
| original-303 | 112/112 → 4/41 (-90.24) | 145/145 → 69/145 (-52.41) | 139/345 → 91/345 (-13.91) | 63/345 → 14/345 (-14.20) | 139/345 → 82/336 (-15.89) | 63/345 → 11/336 (-14.99) |
| expanded-101 | 112/112 → 6/42 (-85.71) | 154/154 → 75/154 (-51.30) | 153/394 → 105/394 (-12.18) | 63/394 → 16/394 (-11.93) | 153/394 → 97/386 (-13.70) | 63/394 → 15/386 (-12.10) |
| expanded-202 | 112/112 → 4/43 (-90.70) | 154/154 → 76/154 (-50.65) | 153/394 → 103/394 (-12.69) | 63/394 → 12/394 (-12.94) | 153/394 → 97/387 (-13.77) | 63/394 → 9/387 (-13.66) |
| expanded-303 | 112/112 → 4/41 (-90.24) | 154/154 → 78/154 (-49.35) | 153/394 → 105/394 (-12.18) | 63/394 → 14/394 (-12.44) | 153/394 → 96/385 (-13.90) | 63/394 → 11/385 (-13.13) |


## Completeness and equal access

Daily, weekly and monthly due keys total 98, 15 and 44 per arm. The expanded calendar adds 13 once-only intakes. One same-date retry per arm after day 31, no extra admission, report or operation. All completed their first decision and drained. There are no untouched, censored, overdue, duplicate or unserved keys. Zero unnecessary repeat edges under the registered dependency definition. A different legal test of necessity could give different results.

| Roster | Required | Verified solved | Routed repeats | Waste | Operations and reports per admission, each | Peak pending / combined / end | Oldest days |
|---|---|---|---|---|---|---|---|
| original | 157/157 | 0/157 | 24/24 | 0/152 | 357/157 | 6 / 12 / 0 | 2 |
| expanded | 170/170 | 5/170 | 26/33 | 0/183 | 410/170 | 6 / 13 / 0 | 2 |


All deltas in this table are zero within roster, including per-office delays. Verified deliveries are three P-17 corrections and two matched service receipts. The fixed monthly application never delivers. The 98-day run never reaches the one-year service deadline. Duration to first service for still-unsolved cases is censored even though the administrative queue drains. Zero routed pairs for isolated checks and zero optional pairs in every nonperiodic class are unavailable, never evidence of improvement.

| Trigger and cadence | Due original / expanded | Solved original / expanded | Distinct outcome tuples, expanded legacy → contextual |
|---|---|---|---|
| BPA/access.inspect/once | — / 3 | — / 0 | 1 → 1 |
| BPA/application.file/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| BPA/channel.audit/once | — / 3 | — / 1 | 3 → 3 |
| BPA/forms.inspect/once | — / 4 | — / 1 | 2 → 2 |
| BPA/permit.inspect/once | — / 3 | — / 3 | 2 → 2 |
| BPA/referral.requested/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| BPA/reform.open/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| DEA/deadline.review/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| DIA/intelligence.periodic/daily | 98 / 98 | 0 / 0 | 1 → 3 |
| DIA/intelligence.periodic/weekly | 15 / 15 | 0 / 0 | 1 → 3 |
| DIA/legitimacy.audit/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| DOJ/justification.requested/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| DOJ/law.wrap/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| DOJ/signal.request/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| DPA/retention.requested/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| MFA/funding.authorized/monthly | 4 / 4 | 0 / 0 | 1 → 1 |
| MOT/success.requested/monthly | 4 / 4 | 0 / 0 | 1 → 1 |

Outcome and solved counts pool cadences for the same trigger. A dash means no such trigger. Empty optional sets include all fixed chains. Outcomes use the last observed measures. The access trials all end without temporary access. Repair and expiry have different histories even though that terminal tuple coincides. Of 113 periodic cases per seed, legacy has zero empty sets. Contextual has 70, 69 and 71 in seed order. Excluding these reduces the denominator from 112 to 42, 43 and 41. The unchanged-lead measure retains the routine cases. The new offices increase both numerator and denominator of the load ratio. No net gain in service can be attributed to contextual ranking.

### Wait histogram

Each cell counts 0 / 1 / 2 UTC days including blocks. No longer waits. A dash means no exposure.

| Owner and priority | Original | Expanded |
|---|---|---|
| BPA/due | 6 / 5 / 1 | 17 / 7 / 1 |
| BPA/recovery | 59 / 9 / 0 | 74 / 11 / 0 |
| DEA/due | 0 / 4 / 0 | 0 / 4 / 0 |
| DEA/recovery | 16 / 0 / 0 | 16 / 0 / 0 |
| DIA/due | 105 / 10 / 2 | 105 / 10 / 2 |
| DIA/recovery | 28 / 4 / 0 | 27 / 5 / 0 |
| DOJ/due | 4 / 7 / 1 | 4 / 7 / 1 |
| DOJ/recovery | 16 / 0 / 0 | 16 / 0 / 0 |
| DPA/due | 3 / 1 / 0 | 3 / 1 / 0 |
| DPA/recovery | 8 / 0 / 0 | 9 / 0 / 0 |
| MAS/recovery | — | 4 / 0 / 0 |
| MDT/recovery | — | 7 / 0 / 0 |
| MFA/due | 1 / 2 / 1 | 1 / 2 / 1 |
| MFA/recovery | 20 / 0 / 0 | 21 / 0 / 0 |
| MOT/due | 2 / 2 / 0 | 2 / 2 / 0 |
| MOT/recovery | 39 / 1 / 0 | 39 / 1 / 0 |
| MPTS/recovery | — | 6 / 0 / 0 |
| MSC/recovery | — | 4 / 0 / 0 |

### Load by day

Each roster cell shows arrivals / admitted / queued / deferred keys / decisions. Raw signed stories use effective UTC report dates, which can differ from execution dates. Last two columns show raw then grouped numbers for 101, 202 and 303. Legacy has one story per report. Empty dates count as zero.

| UTC | Original | Expanded | Original stories | Expanded stories |
|---|---|---|---|---|
| 2026-01-01 | 13 / 8 / 3 / 5 / 27 | 13 / 8 / 3 / 5 / 27 | 27 / 27 / 27 / 27 | 27 / 27 / 27 / 27 |
| 2026-01-02 | 1 / 6 / 4 / 0 / 20 | 1 / 6 / 4 / 0 / 20 | 20 / 20 / 20 / 20 | 20 / 20 / 20 / 20 |
| 2026-01-03 | 1 / 1 / 1 / 0 / 14 | 1 / 1 / 1 / 0 / 14 | 14 / 14 / 14 / 14 | 14 / 14 / 14 / 14 |
| 2026-01-04 | 1 / 1 / 0 / 0 / 5 | 1 / 1 / 0 / 0 / 5 | 5 / 5 / 5 / 5 | 5 / 5 / 5 / 5 |
| 2026-01-05 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 0 / 0 / 2 | 2 / 1 / 2 / 1 | 2 / 1 / 2 / 1 |
| 2026-01-06 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-07 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-08 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-09 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-10 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-11 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-12 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 0 / 0 / 2 | 2 / 1 / 2 / 2 | 2 / 1 / 2 / 2 |
| 2026-01-13 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-14 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-15 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-16 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-17 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-18 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-19 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 1 / 0 / 3 | 2 / 2 / 1 / 2 | 3 / 3 / 2 / 3 |
| 2026-01-20 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-21 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-22 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-23 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-24 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-25 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-01-26 | 2 / 2 / 0 / 0 / 2 | 3 / 3 / 1 / 0 / 3 | 2 / 1 / 2 / 1 | 3 / 2 / 3 / 2 |
| 2026-01-27 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-28 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-29 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-30 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-01-31 | 1 / 0 / 0 / 1 / 0 | 1 / 0 / 1 / 1 / 1 | 0 / 0 / 0 / 0 | 1 / 1 / 1 / 1 |
| 2026-02-01 | 12 / 2 / 1 / 11 / 2 | 12 / 2 / 2 / 11 / 2 | 3 / 3 / 3 / 3 | 4 / 4 / 4 / 4 |
| 2026-02-02 | 2 / 8 / 5 / 5 / 25 | 2 / 8 / 6 / 5 / 24 | 26 / 26 / 26 / 26 | 27 / 27 / 27 / 27 |
| 2026-02-03 | 1 / 6 / 4 / 0 / 26 | 1 / 6 / 4 / 0 / 29 | 24 / 23 / 22 / 22 | 24 / 23 / 22 / 22 |
| 2026-02-04 | 1 / 1 / 0 / 0 / 14 | 1 / 1 / 0 / 0 / 14 | 14 / 14 / 14 / 14 | 14 / 14 / 14 / 14 |
| 2026-02-05 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-06 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-07 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-08 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-02-09 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 2 / 2 | 2 / 2 / 2 / 2 |
| 2026-02-10 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-11 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-12 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-13 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-02-14 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-02-15 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-16 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 1 / 0 / 3 | 2 / 1 / 2 / 1 | 3 / 2 / 3 / 2 |
| 2026-02-17 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-18 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-19 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-20 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-21 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-22 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-23 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 1 / 0 / 3 | 2 / 2 / 1 / 2 | 3 / 3 / 2 / 3 |
| 2026-02-24 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-25 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-26 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 2 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-02-27 | 1 / 0 / 0 / 1 / 0 | 1 / 0 / 1 / 1 / 1 | 0 / 0 / 0 / 0 | 1 / 1 / 1 / 1 |
| 2026-02-28 | 1 / 2 / 0 / 0 / 2 | 1 / 2 / 0 / 0 / 3 | 2 / 2 / 2 / 1 | 3 / 3 / 3 / 2 |
| 2026-03-01 | 12 / 2 / 1 / 10 / 2 | 12 / 2 / 1 / 10 / 2 | 7 / 7 / 7 / 7 | 7 / 7 / 7 / 7 |
| 2026-03-02 | 2 / 8 / 6 / 4 / 28 | 3 / 8 / 6 / 5 / 28 | 29 / 29 / 29 / 29 | 29 / 29 / 29 / 29 |
| 2026-03-03 | 1 / 5 / 4 / 0 / 22 | 1 / 6 / 5 / 0 / 23 | 16 / 16 / 15 / 15 | 17 / 17 / 16 / 16 |
| 2026-03-04 | 1 / 1 / 0 / 0 / 14 | 1 / 1 / 2 / 0 / 15 | 14 / 14 / 14 / 14 | 15 / 15 / 15 / 15 |
| 2026-03-05 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-06 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-07 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 3 | 1 / 1 / 1 / 1 | 3 / 3 / 3 / 3 |
| 2026-03-08 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-09 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 0 / 0 / 2 | 2 / 1 / 2 / 1 | 2 / 1 / 2 / 1 |
| 2026-03-10 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-11 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-12 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-13 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-14 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-15 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-16 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 0 / 0 / 2 | 2 / 1 / 2 / 2 | 2 / 1 / 2 / 2 |
| 2026-03-17 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-18 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-19 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-20 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-21 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-22 | 1 / 1 / 0 / 0 / 1 | 2 / 2 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-23 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 1 / 0 / 3 | 2 / 2 / 1 / 1 | 3 / 3 / 2 / 2 |
| 2026-03-24 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-25 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 2 | 1 / 1 / 1 / 1 | 2 / 2 / 2 / 2 |
| 2026-03-26 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-27 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-28 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-29 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-03-30 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 0 / 0 / 2 | 2 / 1 / 2 / 2 | 2 / 1 / 2 / 2 |
| 2026-03-31 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-04-01 | 12 / 8 / 3 / 4 / 20 | 12 / 8 / 3 / 4 / 20 | 20 / 20 / 20 / 20 | 20 / 20 / 20 / 20 |
| 2026-04-02 | 1 / 5 / 4 / 0 / 27 | 1 / 5 / 4 / 0 / 27 | 27 / 27 / 27 / 27 | 27 / 27 / 27 / 27 |
| 2026-04-03 | 1 / 1 / 1 / 0 / 15 | 1 / 1 / 1 / 0 / 15 | 15 / 15 / 15 / 15 | 15 / 15 / 15 / 15 |
| 2026-04-04 | 1 / 1 / 0 / 0 / 3 | 1 / 1 / 0 / 0 / 3 | 3 / 3 / 3 / 3 | 3 / 3 / 3 / 3 |
| 2026-04-05 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-04-06 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 0 / 0 / 2 | 2 / 2 / 1 / 2 | 2 / 2 / 1 / 2 |
| 2026-04-07 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| 2026-04-08 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 0 / 0 / 1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |

### Template frequencies

Columns give legacy then contextual 101 / 202 / 303. The default counts reports using the agency default body.

| Variant | Original | Expanded |
|---|---|---|
| application.return.1 | 2 / 2 / 2 / 2 | 2 / 2 / 2 / 2 |
| application.return.2 | 2 / 2 / 2 / 2 | 2 / 2 / 2 / 2 |
| case.close.1 | 6 / 6 / 6 / 6 | 6 / 6 / 6 / 6 |
| case.close.2 | 10 / 10 / 10 / 10 | 10 / 10 / 10 / 10 |
| case.reopen.1 | 8 / 8 / 8 / 8 | 8 / 8 / 8 / 8 |
| case.reopen.2 | 8 / 8 / 8 / 8 | 8 / 8 / 8 / 8 |
| committee.establish.1 | 10 / 10 / 10 / 10 | 10 / 10 / 10 / 10 |
| committee.establish.2 | 6 / 6 / 6 / 6 | 6 / 6 / 6 / 6 |
| deadline.extend.1 | 8 / 8 / 8 / 8 | 8 / 8 / 8 / 8 |
| deadline.extend.2 | 12 / 12 / 12 / 12 | 12 / 12 / 12 / 12 |
| default | 80 / 80 / 80 / 80 | 133 / 133 / 133 / 133 |
| funding.approve.1 | 7 / 7 / 7 / 7 | 7 / 7 / 7 / 7 |
| funding.approve.2 | 5 / 5 / 5 / 5 | 5 / 5 / 5 / 5 |
| investigation.open.1 | 65 / 6 / 6 / 6 | 65 / 6 / 6 / 6 |
| investigation.open.2 | 64 / 10 / 10 / 10 | 64 / 10 / 10 / 10 |
| justification.issue.1 | 9 / 9 / 9 / 9 | 9 / 9 / 9 / 9 |
| justification.issue.2 | 11 / 11 / 11 / 11 | 11 / 11 / 11 / 11 |
| legitimacy.audit.1 | 3 / 3 / 3 / 3 | 3 / 3 / 3 / 3 |
| legitimacy.audit.2 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| reform.correct.1 | 3 / 3 / 3 / 3 | 3 / 3 / 3 / 3 |
| reform.correct.2 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| responsibility.refer.1 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| responsibility.refer.2 | 3 / 3 / 3 / 3 | 3 / 3 / 3 / 3 |
| retention.review.1 | 6 / 6 / 6 / 6 | 6 / 6 / 6 / 6 |
| retention.review.2 | 6 / 6 / 6 / 6 | 6 / 6 / 6 / 6 |
| review.compare.1 | 0 / 3 / 4 / 4 | 0 / 3 / 4 / 4 |
| review.compare.2 | 0 / 4 / 5 / 2 | 0 / 4 / 5 / 2 |
| review.compare.3 | 0 / 3 / 2 / 4 | 0 / 3 / 2 / 4 |
| review.investigate.1 | 0 / 5 / 6 / 4 | 0 / 5 / 6 / 4 |
| review.investigate.2 | 0 / 6 / 7 / 8 | 0 / 6 / 7 / 8 |
| review.investigate.3 | 0 / 7 / 3 / 4 | 0 / 7 / 3 / 4 |
| review.receipt.1 | 0 / 25 / 23 / 25 | 0 / 25 / 23 / 25 |
| review.receipt.2 | 0 / 29 / 24 / 25 | 0 / 29 / 24 / 25 |
| review.receipt.3 | 0 / 16 / 22 / 21 | 0 / 16 / 22 / 21 |
| review.tally.1 | 0 / 6 / 6 / 6 | 0 / 6 / 6 / 6 |
| review.tally.2 | 0 / 4 / 7 / 8 | 0 / 4 / 7 / 8 |
| review.tally.3 | 0 / 5 / 4 / 2 | 0 / 5 / 4 / 2 |
| signal.verify.1 | 3 / 3 / 3 / 3 | 3 / 3 / 3 / 3 |
| signal.verify.2 | 1 / 1 / 1 / 1 | 1 / 1 / 1 / 1 |
| success.announce.1 | 9 / 9 / 9 / 9 | 9 / 9 / 9 / 9 |
| success.announce.2 | 7 / 7 / 7 / 7 | 7 / 7 / 7 / 7 |

### Custody

SHA-256 of paired CLI stdout on Windows. The first run used excess callback reservations. Both sets passed the frozen gates. Retain the difference. Only the corrected runs are the final comparison.

| Pair | Initial | Final |
|---|---|---|
| original-101 | `cb49c9cba77999aea6470294e72b74620ec9450cff5e723fae0a184218fdada4` | `cb49c9cba77999aea6470294e72b74620ec9450cff5e723fae0a184218fdada4` |
| original-202 | `cbdf83b3aff83ad6d5764b8abea29d7bc9190183745e464dc70099152714c026` | `cbdf83b3aff83ad6d5764b8abea29d7bc9190183745e464dc70099152714c026` |
| original-303 | `89f6308cd629118c98f275090590d00e231369a867d0507519c90b8cc7fa1374` | `89f6308cd629118c98f275090590d00e231369a867d0507519c90b8cc7fa1374` |
| expanded-101 | `a799e9b2b5dbb360c0bd53f0b3b8124c7eb9dd5d43d69957aafb9e3d0960c51a` | `87872c4899eba126407d68232eac88f8d94cdafac2de836c409319ccfb484ad0` |
| expanded-202 | `b5253ec8e667f523721e83fd7fc3b492cf712cba5eb7cc2dbc4720325c22da50` | `cc4764f2aee1ec3c7ca1b674361f781b0596cc7c204ae0d4a7abd53a01d486b5` |
| expanded-303 | `22ce73e95bdbffaee1a0b7df0eb22516798836e8098a8c87a1014664c2ac465f` | `8b8bae898f9cdaeb55e24ea7c261e006c7f04070e936a3a4c68d038feebad8aa` |
