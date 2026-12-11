# Historical compiler and Virtual Git

The compiler assembles a country's contributed historical records for an exact date or calendar year. Each snapshot retains the evidence and sources used for its records. Coverage varies by country and period. Open `history/compiler` from **Historical government** to inspect a snapshot or share a comparison with another date or country.

## CLI

Run these examples from the repository root with `dotnet run --project src/World.GOV.Cli -c Release --no-build --`.

```text
compile DK --at 1850-01-01
compile DE --at 1990-10-03
diff DK@1848 DK@1850
diff DK@1850 DE@1990-10-03
dependencies DK --at 1973
```

Compiler commands write versioned JSON to standard output. Redirect it to a file to keep an artifact. `compile` returns the government arrangements, institutions and leadership described by the applicable period records, observed transitions and incidents, sourced relationships, sourced incident locations and the source excerpts used. Relationships can reference treaty, legislation and other typed entities when supported by the catalog. `dependencies` returns the direct sourced relationship section for the country and date. The existing `graph` command explores connected records and legacy links.

Use `diff` to see changes in selected records and timing. Both snapshots carry their full provenance, including the sources for a record present on only one side. A shared incident retains its stable ID across country selections. Diff compares two selections from one catalog. Record absence in a selection describes the projection's coverage.

## Reading the result

- Years are whole Gregorian calendar intervals. Use `YYYY-MM-DD` for one day or prefix a BCE year with a minus sign. The year zero is excluded.
- Constitutional period starts are inclusive and ends exclusive. Imprecise boundaries and overlapping accounts can leave more than one possible arrangement. The compilation retains that timing, the coverage-gap flag and the source-backed notes for each record.
- A relationship with an exact day or explicit non-circa range is supported throughout a selection contained by that interval. Month and year precision indicate possible applicability. A partial overlap also indicates possible applicability. An unordered date stays visible as indeterminate. A relationship outside the selected interval is excluded, even if it is recorded elsewhere in the catalog.
- Incidents are included by the cutoff, with separate timing for uncertain or unordered dates. Transitions include records before, within or indeterminate relative to the selection. Dated incident locations describe the referenced events and carry their source IDs. Historical boundary coverage is unknown.
- Evidence status, applicability and coverage are independent. A disputed record can have an exact date. A compilation can succeed with no applicable period or relationship. A country whose input exceeds the compiler budget returns a resource-limit result. Comparisons involving that result omit record-level changes.

## Virtual Git

```text
virtual log DE
virtual show DE DE-1990-001
virtual tag DE
virtual bisect DE Country:DE
virtual graph Incident:DE-1990-001 --depth 2
virtual blame DE-1990-001
virtual checkout DE --at 1990-10-03
virtual fork DE
virtual merge DE
virtual revert DE
virtual cherry-pick DE
```

`log` and `show` return historical observations with their existing `SIM-` identities and source references. `show` accepts an incident ID or a simulation ID. `tag` lists stable period and transition IDs as dated landmarks. `graph`, `blame` and `checkout` use the existing bounded graph, virtual trace and historical projection. The older CLI commands remain available.

`bisect` lists the earliest supported observation candidates for the selected typed node within the country's compiler input. It considers documented observations with orderable dates, keeps overlapping earliest candidates, and lists non-documented or unordered observations as unranked. It reports source windows and can return an empty candidate list. Each candidate describes a recorded observation.

Fork, merge, revert and cherry-pick list virtual views explicitly supported by a reviewed relationship. An empty list means no annotations of that kind are recorded in scope. Each result identifies the underlying edge, evidence, period, attribution and review reference. The virtual reads create no branches, tags, commits or state transitions. Authentic repository history still uses `real-history` and `real-blame`. Observed GitHub forks belong to the separate fictional government's repository observation intake. Counterfactual branches belong to their own future simulation model. [Compiler architecture](architecture/ADR-015-historical-compiler.md)
