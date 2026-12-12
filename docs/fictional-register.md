# Government bug tracker and institutional vulnerability database

Open **Government bug tracker** from Administrative patterns, or use the fictional register link in Historical postmortems. The directory at `government/bugs` is read-only. Share a ticket with `government/bugs?id=GOV-BUG-0001` or follow its classification to `government/bugs?id=GOV-VULN-0001`.

The Calendar Office keeps reopening a deadline ticket even though the linked airport report records the actual opening. The electoral ticket closes one specific fictional exclusion. The Danish report documents who gained rights and where the evidence stops. Neither ticket describes an official institutional assessment. English entries appear with a language notice in the Danish interface.

## Authoring checks

1. Search [existing entries](../government/fictional-register.json) and [administrative patterns](../government/patterns). Deadline Migration (ADP-002) describes moving the date. GOV-VULN-0001 explains why the clerk could treat the date as acceptance. Legacy Preservation (ADP-010) supplies the broader mechanism for GOV-VULN-0002.
2. Edit the version 1 file under `government` against its [schema](../schemas/fictional-register-v1.schema.json). Allocate a permanent four-digit GOV-BUG or GOV-VULN number. Keep titles distinct, use invented institutions and components, and omit external identifiers, scores and real-world vulnerability claims.
3. Record the attempt, recurrence, regression and reform in the ticket. Use an explicit unknown when needed. A successful solution can coexist with a later regression. Actually resolved requires the successful solution. Administrative closure alone makes no claim of success.
4. Link each ticket to one or more classifications. Each classification inherits the examples and GOV diagnostics of its linked tickets. Describe a mitigation and a working practice in the fictional model. Use existing ADP identifiers for related mechanisms.
5. For each example copy the exact [postmortem](historical-postmortems.md) ID, primary incident ID, incident satire diagnostic and complete summary source ID set. Check the original attribution, place, dates, uncertainty and outcomes. Submit historical corrections separately under the [editorial policy](editorial-policy.md).
6. Run full validation, the [targeted tests](development.md) and a local export. Review both languages and direct links. Reviewers check conceptual overlap, misleading names and the appropriateness of each analogy.

[Architecture and limits](architecture/ADR-018-fictional-register.md)
