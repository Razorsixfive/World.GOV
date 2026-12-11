# Historical Time Travel

Open **Explore historical government** from a country page or the historical timeline at `/history`. Select a registered country and enter a year or date. A comparison date adds a second projection and shows differences in which period records apply. Dates in the constitutional transition list open their own historical state. You can bookmark or share a selection such as `history/state?country=DK&at=1849-06-05&compare=1850`. Public controls and the reviewed examples are available in English and Danish. Developer view includes an English checkout command and the IDs behind the projection.

The selected route reads its country's incidents, sources and constitutional sidecar. Use the incident pager to see additional records for a long selection. An older publication can report available incidents with unknown constitutional coverage. If an advertised file fails to load, use **Try again** on the current selection. [Publication architecture](architecture/ADR-007-route-specific-static-publication.md)

The Territorial Registry links to the same as-of view and shows reviewed incident locations in the selected date window. Its overview uses modern reference geography. [Territorial Registry](territorial-registry.md)

The historical graph links from each recorded constitutional period to its documented relationships. Graph paths and date projections have separate coverage. [Historical relationships](historical-relationships.md)

## CLI

```text
worldgov history DK --at 1849-06-05
worldgov historical compare DK --from 1848 --to 1850
worldgov historical checkout DE --at 1990-10-03
worldgov history DK --year 1849
```

`--at` and comparison accept `YYYY` and `YYYY-MM-DD`. Prefix BCE years with a minus sign, as in `-0600` or `-0600-05-01`. There is no year zero. `--year` continues to filter the original fictional virtual timeline. Historical checkout displays the same evidence-backed state as `history --at`. It reads authored data and has no Git or government state operation.

## Reading the result

- An exact start day includes the new period. An exclusive end excludes the old period from that day onward. A year is the whole calendar year. The year of an exact transition can therefore show both periods as possible at different times. An open end is an authored claim with no closing boundary. Use an explicit coverage cutoff whenever review only supports a bounded interval.
- A month, year or range for a boundary is treated as a window. With an explicit range, its first and last dates bound the uncertainty. A nominal approximate date gives no fixed tolerance. Dates in calendars without a supported Gregorian conversion stay unordered. These records can appear as possibilities with their original date and evidence.
- An exact transition link selects its date. A transition with a wider date window links to the year at the start of that window. Unordered dates have no date link.
- Overlapping or disputed records remain visible. Missing periods, gaps in coverage and unrecorded leadership are expected outcomes. Institutions and leaders reflect the individual claims entered for a period. The source and evidence label accompany each claim.
- An incident that could have happened by the selected time but cannot be placed entirely on or before its first day is shown as possible. Related incident links can also point to sources of context after a selected day. The comparison shows changes in projected period records and the evidence at each date.

## Contributing a period

Place an optional `history.json` next to `country.json`. Use `schemas/historical-periods-v1.schema.json` and the Denmark and Germany sidecars as examples. Keep a stable `COUNTRY-HIST-…` ID for each period and transition. Record each row's dates, factual summary, editorial evidence label and source IDs from that country's registry. For non-documented evidence or an unorderable or approximate date, explain the uncertainty. Add institution or leadership claims only when their evidence supports them within the recorded scope.

Transitions can name either or both linked periods. A known transition date must overlap a linked start or end boundary. Related incident IDs must resolve to a record whose country membership includes this country. Leave an unknown bound explicit by using date precision `unknown`. Use a null `endExclusive` for an explicitly open period.

Add English source keys for public text and corresponding Danish translations under `locales/`. Existing source titles, identifiers and languages are preserved. Run the full catalog validator and test the transition day, a year spanning it and an uncovered date. Use the seed 4202 minimal fixture for synthetic data. [Editorial policy](editorial-policy.md) · [Development checks](development.md) · [Architecture decision](architecture/ADR-006-evidence-backed-historical-projection.md)
