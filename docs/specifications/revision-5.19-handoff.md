# Revision 5.19 handoff to Revision 6

13 December 2026 · [Implementation and measurements](revision-5.19-implementation.md) · [Decision](../architecture/ADR-031-portal-navigation.md) · [Route map](../development.md#portal-navigation)

## Baseline for maintainers

The local candidate extends c31385d15b44e7d102a3188a8d24c8589e3b61d5. This working tree has no new source pin. The existing Revision 6 discovery notes describe the earlier inspection. For the B1 review, compare the eventual approved pin with this report, ADR-031 and the portal changes before treating that dependency as closed. Preserve the earlier observations. No Revision 6 functionality has been started here.

## Extension procedure

1. Confirm the page has approved public data, a useful primary action and a bounded reader. Decide whether it presents historical evidence, fictional outcomes, technical documentation or another independently justified category. Reuse an existing group first.
2. Keep the public path and use a single owner in PortalNavigation. Add a section only with a real landing page. Derive conditional visibility from published capabilities. Avoid speculative links. Never infer a public feature from a CLI command or local transfer.
3. For details, map the public collection and a localized record type. Keep values from the URL out of the trail. Keep search state, evidence and links to related views in the page. Put new public copy in en-US and da-DK with English fallback. Preserve technical English and the Engineering source pin.
4. Exercise direct Pages entry, old data, keyboard escape and focus, both locales, narrow screens and the matched scale sample. Review the new link count and data requests. Keep publication checks and earlier archive comparisons.

## Outstanding owner actions

- Maintainer to select the source pin and reconcile the earlier discovery tracker when approved. Release and production changes require separate authorization. Carry forward the [5.18 maintainer actions](revision-5.18-implementation.md#maintainer-handoff).
- Accessibility review on a physical phone, with spoken assistive technology and an independent engine is still outstanding. Check long translated links, nested navigation landmarks, zoom and keyboard return from the scroll area.
- Repeat constrained search and timeline timings on a quiet machine before attributing changes to navigation. Keep the same seed, fixture bytes and browser profile. No changes to runtime limits, storage or public contracts are needed for this handoff.
