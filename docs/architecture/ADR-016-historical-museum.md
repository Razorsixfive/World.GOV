# ADR-016 · Historical Museum

**Status** · Accepted for Revision 5.4. [Master specification](../specifications/revision-5.0.md#9-revision-54--interactive-historical-museum)

## Decision

Expose `/museum` as a historical-first view over the version 1 compiler inputs. A selection uses the compiler's country and date parameters, with an optional event ID scoped to the compiled records. A short exhibit ID resolves to a fixed selection of reviewed records. The curated links live in the visitor interface and carry no new historical assertions.

The museum calls `HistoricalCompiler.Compile` or `Compare` through the same bounded input reader as the existing browser compiler. Existing period, event, transition, graph and place identities determine every display. The institutional diagram groups the authored institution and leadership claims under each period through semantic headings and lists. Its lines express grouping only. Constitutional evolution uses explicit transition pointers and incident links. The graph route retains responsibility for traversal. Comparison evidence is indexed and displayed per input snapshot.

The compiler's incident-location projection provides the historical geography list. It retains the incident's date, source and timing. A place can link to the corresponding area in the Territorial Registry at the incident date. The registry continues to label its geometry as modern reference geography. The museum presents historical territorial boundaries as unknown.

The optional `view=history` entry to an existing incident starts with factual material and sources. Its explicitly selected Developer and Satire views use the original incident fields and components. Related incidents retain historical-first presentation when reached from this view. The ordinary incident URL retains its established presentation. All views are read-only.

## Delivery and limits

The overview continues to use its existing three data requests. The museum landing reads the country directory. A single selection or same-country comparison reads one compiler file. A cross-country comparison reads at most two. Each file retains the compiler's 2 MiB limit and record ceilings. Sections and comparison differences display up to ten top-level records per page. Section switching and paging operate on loaded records. Source, incident, relationship and registry destinations keep their own loading rules.

Publication-scoped requests, cancellation, validation and retry use the existing readers. The compiler reader checks transition and incident references against the loaded country records before the museum uses them for navigation. Absent compiler capability yields an explicit availability message. Advertised inputs that fail to load use the normal retry control. Compiler resource cutoffs remain visible and suppress differences. Public strings use the locale catalog. Source titles retain their original text and language.

The museum introduces no publication datasets, authored schema changes, persisted state, external rendering services or production workflow changes. [Data authority](ADR-013-revision-5-data-authority.md) · [Compiler contract](ADR-015-historical-compiler.md)
