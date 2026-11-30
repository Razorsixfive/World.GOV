# Community recruitment batch — awaiting approval

Prepared 30 November 2026. **No issues or labels have been published by this change.** These are real voluntary contribution opportunities, separate from bot-owned fictional cases. Proposed countries are not registered country modules.

The repository's all-state issue listing was reviewed: open fictional cases [#3](https://github.com/Razorsixfive/World.GOV/issues/3) and [#4](https://github.com/Razorsixfive/World.GOV/issues/4), plus two closed dependency pull requests. No matching recruitment issues were present at that checkpoint. The publisher checks again, including closed issues, before writes.

## Review the exact issues

Every title, label set and body is stored in [issues.json](issues.json) and the linked Markdown below. Countries use `help wanted`, `country-module`, `data-only`, `historical-content`, `community-expansion`. Full country introductions are not labeled `good first issue`; the two smaller research/translation tasks are.

| Title | Complete body |
| --- | --- |
| Egypt: Legacy infrastructure requires documentation | [Review](issues/country-egypt.md) |
| Italy: Roman Empire migration remains incomplete | [Review](issues/country-italy.md) |
| France: Revolution handling requires regression tests | [Review](issues/country-france.md) |
| United Kingdom: Institutional dependencies require historical documentation | [Review](issues/country-united-kingdom.md) |
| Greece: Investigate original implementation of democracy | [Review](issues/country-greece.md) |
| United States: Independent fork requires historical documentation | [Review](issues/country-united-states.md) |
| Spain: Historical distributed infrastructure awaits documentation | [Review](issues/country-spain.md) |
| Japan: Historical modernization requires migration documentation | [Review](issues/country-japan.md) |
| Sweden: Nordic compatibility module requested | [Review](issues/country-sweden.md) |
| Norway: Historical independence requires dependency analysis | [Review](issues/country-norway.md) |
| Poland: Historical state restoration requires documentation | [Review](issues/country-poland.md) |
| Netherlands: Historical water management infrastructure needs documentation | [Review](issues/country-netherlands.md) |
| Historical research: Successful government operations require investigation | [Review](issues/historical-achievement.md) |
| Cross-country contracts: One international relationship needs review | [Review](issues/cross-country.md) |
| Translations: Expand internationally approved confusion | [Review](issues/translation.md) |
| Administrative patterns: One undocumented procedure requests recognition | [Review](issues/pattern-review.md) |

## Labels

Read-only inspection confirmed `good first issue` (`7057ff`), `help wanted` (`008672`) and `documentation` (`0075ca`). Existing descriptions/colors are retained. The other existing labels (`.NET`, accessibility, bug, dependencies, duplicate, enhancement, invalid, question, wontfix) are untouched.

Proposed new labels and exact descriptions/colors are in `issues.json`:

| Label | Color | Meaning |
| --- | --- | --- |
| country-module | 1d76db | Historical country proposals and contributions |
| data-only | c5def5 | Structured history without a C# extension |
| historical-content | 0e8a16 | Sourced accounts and editorial review |
| translation | bfd4f2 | Public interface and historical translations |
| cross-country | 5319e7 | Sourced relationships across countries |
| community-expansion | 006b75 | Voluntary recruitment and country proposals |

The existing historical-incident form already names `historical-content`; the new country proposal form does not depend on newly created labels to work.

## Preview and approved publication

From the repository root, validate the entire batch locally without authentication:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Publish-CommunityIssues.ps1 -ValidateOnly
```

With GitHub CLI installed and authenticated for github.com, this default invocation verifies repository identity and previews missing labels/issues without writes:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Publish-CommunityIssues.ps1
```

After explicit approval of the titles, bodies and labels, run the following with the SHA-256 printed by validation. The digest covers exact manifest and body contents, so edits require fresh review:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Publish-CommunityIssues.ps1 -Publish -ConfirmRepository Razorsixfive/World.GOV -ApprovedDigest <approved-sha256>
```

Run only one publisher at a time. GitHub does not provide an atomic uniqueness constraint for issue creation, so simultaneous publishers can race. Repeated sequential runs skip open or closed matches by stable community marker, exact title, or conservative country-name aliases in titles. Inspect skipped URLs; an unrelated title match can require manual review. Unrelated issues, existing labels and issue state are never modified. The script does not add labels to preexisting issues.

Writes are never automatically retried. After a lost response, inspect GitHub and rerun: the next complete read can recover a created issue via its marker. Authentication/read/creation/verification failures stop the batch. A partial batch is safe to resume sequentially. Results print created and skipped URLs. No new token, App, workflow, repository variable or permission setting is introduced; use an already authorized account. Commit/merge the linked documentation and template before publishing the invitations.

## Acceptance scope

The issue criteria were checked against current country/incident/source schemas and ContentValidator. Requiring at least one sourced incident is the recruitment minimum; it does not pretend the schema alone certifies source quality or forbids every empty manifest. Source review remains human editorial work. No proposed country is implemented by this batch.
