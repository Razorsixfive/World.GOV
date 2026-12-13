# ADR-031 · One portal navigation hierarchy

Accepted locally for Revision 5.19 on 13 December 2026. Related decisions [ADR-003](ADR-003-public-translations-and-english-developer-output.md), [ADR-007](ADR-007-route-specific-static-publication.md) and [ADR-029](ADR-029-engineering-portal.md).

## Context

A direct Government link led to 22 repeated section links, a separate mobile disclosure and inconsistent access from specialist pages. Country and incident pages owned individual breadcrumbs. The timeline, museum and Developer pages already provide meaningful landing content. Some tools have no dataset in older publications.

## Decision

Use [PortalNavigation](../../src/World.GOV.Web/Services/PortalNavigation.cs) for the three multi-page sections. Relative paths identify destinations and array order determines reading order. MainLayout renders the same links, buttons and named groups at all widths. Keep Overview and About as single links. Match the path independently of query and fragment. A detail activates its section and collection, with current-page semantics reserved for the detail breadcrumb. Only fixed labels can appear in the trail.

Use ordinary links and disclosure buttons with Tab order, expanded state, Escape and focus return. The desktop panel scrolls within the viewport. The hamburger owns the mobile scroll area. Avoid nested scroll areas and hover interactions. Keep contextual actions on pages and remove the second Government menu. Use existing manifest capabilities for optional datasets. No navigation request or new publication field is needed.

## Consequences

The Government dashboard takes a disclosure and a link from the header. The home shortcut remains direct. Categories without their own substantive page are plain breadcrumb text. Historical records link back to the timeline and Developer to Engineering. The experiment at history/what-if belongs to fictional governance despite its published path. Administrative patterns has one menu owner and a contextual link in Engineering. No generic route generator, external library or navigation-only intermediate pages. Adding a public page requires an explicit menu placement and tests. See [frontend guidance](../development.md#portal-navigation).
