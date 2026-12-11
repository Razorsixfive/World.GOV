# Historical relationships

The Historical Compiler applies the reviewed relationship periods to a selected date. For explicitly reviewed historical metaphors, the optional `virtualOperation` annotation supports virtual fork, merge, revert and cherry-pick listings. Each annotation requires a compatible relationship and specific evidence for the metaphor. [Dating and CLI guide](historical-compiler.md) · [Operation annotation rules](architecture/ADR-015-historical-compiler.md#virtual-relationship-annotations)

Open **Historical relationships** from an incident, country, constitutional period or the historical timeline. Follow a source or target to make it the next starting record. Each row gives the original direction, how many steps led to the edge, and its evidence where available. Record selections and filters can be shared as URLs.

```text
worldgov graph Incident:DE-1990-001
worldgov graph Incident:DE-1990-001 --direction incoming --depth 2 --json
worldgov graph Institution:QAA-ENTITY-FIXTURE-OFFICE --root <minimal-fixture> --evidence Disputed --reviewed-only
```

Direction, type, evidence status, cross-country scope and reviewed-only filters apply at each step. Transitive navigation follows the matching edges and displays the actual recorded statements along those paths. A transitive path does not create an additional relationship claim. Cross-country scope looks at the union of the endpoints' registered countries, so a link involving a shared event can have more than one country in scope.

A record can have unknown or incomplete coverage. Missing records, missing pages, older publications without graph support, unavailable files, empty filter results and traversal limits have distinct outcomes. Direct pages contain up to 32 edges per direction before filtering. The next page advances the starting record's page. Traversal at every other record uses its first page. A return path can form a legitimate directed cycle. The cycle indicator describes the displayed edges, and coverage outside the view may include other cycles.

Legacy incident links preserve their authored label, type, source and target. Their generated keys use the endpoints, exact type and occurrence within that endpoint and type pair. These keys support display and deduplication. Use authored relationship IDs for durable references.

## Contributing sourced relationships

Add `relationships.json` beside the owning `country.json` and use the [version 1 schema](../schemas/historical-relationships-v1.schema.json). A typed reference is a case-sensitive `Kind:ID` pair. Existing countries, incidents and constitutional periods resolve from their current records. Define other historical entities in the sidecar with stable `COUNTRY-ENTITY-…` IDs, a name and separate evidence. Historical administrative patterns require their own historical records. Fictional patterns, government state, satirical memos, staged drafts and virtual commits are outside the graph's inputs.

Use a stable `COUNTRY-REL-…` ID, two distinct endpoints, and an owning country associated with at least one endpoint. References and source IDs may cross countries. Preserve stable IDs when correcting labels, evidence or translations. Record an attributed summary, exact source IDs and a `reviewReference` to a dated maintainer decision under `docs/…md#section`. Keep source titles intact. The validator checks structure, resolution and compatible semantics. The maintainer verifies the cited passages and the scope of each claim before admitting a sidecar. [Editorial policy](editorial-policy.md)

| Basis | Use |
| --- | --- |
| `DocumentedRelationship` | Sources directly support a relationship, such as a treaty's legal effect or an institutional successor. |
| `ScholarlyInterpretation` | Attribute the interpretation, state its limits and identify competing accounts when disputed. |
| `ChronologicalAssociation` | Use `Preceded` for dated ordering and `SharedContext` for shared chronological context. The evidence supports sequence or context. |

Use explicit evidence status. `Interpretive`, `Uncertain` and `Disputed` need an explanation. Disputed claims need at least two distinct registered sources with the disagreement explained. A period applies to the relationship itself. Use a year range for a span supported by evidence, and describe uncertainty separately. An approximate or unordered period needs an uncertainty note, including when a source establishes the relationship but leaves its duration unknown.

The generated development profiles contain invented examples with a documented edge, uncertainty, a dispute, a cross-country source, and a cycle. Run the full validator and the graph queries after changing the schema or the catalog. [Development profiles](development.md) · [Publication and traversal decision](architecture/ADR-014-historical-graph-delivery.md)
