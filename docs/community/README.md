# Community contribution opportunities

Pick a country to research, or start with a smaller task such as translating a few labels. The 16 issues below were open on 1 December 2026. Check the issue before you start. [Open country issues](https://github.com/Razorsixfive/World.GOV/issues?q=is%3Aissue%20is%3Aopen%20label%3Acountry-module) · [Good first issues](https://github.com/Razorsixfive/World.GOV/issues?q=is%3Aissue%20is%3Aopen%20label%3A%22good%20first%20issue%22) · [All issues](https://github.com/Razorsixfive/World.GOV/issues)

Start with one sourced historical event, the [data-only guide](../contributing/country-module.md) and the [Germany example](../../countries/germany/country.json). Denmark.NET demonstrates optional executable extensions.

## Pick an issue

The links in the first column open GitHub. The second column has the original Markdown for each issue. Country proposals use `help wanted`, `country-module`, `data-only`, `historical-content` and `community-expansion`. Look for `good first issue` on the smaller research and translation tasks. [Issue manifest](issues.json)

| Title | Complete body |
| --- | --- |
| [Egypt: Legacy infrastructure requires documentation](https://github.com/Razorsixfive/World.GOV/issues/5) | [Review](issues/country-egypt.md) |
| [Italy: Roman Empire migration remains incomplete](https://github.com/Razorsixfive/World.GOV/issues/6) | [Review](issues/country-italy.md) |
| [France: Revolution handling requires regression tests](https://github.com/Razorsixfive/World.GOV/issues/7) | [Review](issues/country-france.md) |
| [United Kingdom: Institutional dependencies require historical documentation](https://github.com/Razorsixfive/World.GOV/issues/8) | [Review](issues/country-united-kingdom.md) |
| [Greece: Investigate original implementation of democracy](https://github.com/Razorsixfive/World.GOV/issues/9) | [Review](issues/country-greece.md) |
| [United States: Independent fork requires historical documentation](https://github.com/Razorsixfive/World.GOV/issues/10) | [Review](issues/country-united-states.md) |
| [Spain: Historical distributed infrastructure awaits documentation](https://github.com/Razorsixfive/World.GOV/issues/11) | [Review](issues/country-spain.md) |
| [Japan: Historical modernization requires migration documentation](https://github.com/Razorsixfive/World.GOV/issues/12) | [Review](issues/country-japan.md) |
| [Sweden: Nordic compatibility module requested](https://github.com/Razorsixfive/World.GOV/issues/13) | [Review](issues/country-sweden.md) |
| [Norway: Historical independence requires dependency analysis](https://github.com/Razorsixfive/World.GOV/issues/14) | [Review](issues/country-norway.md) |
| [Poland: Historical state restoration requires documentation](https://github.com/Razorsixfive/World.GOV/issues/15) | [Review](issues/country-poland.md) |
| [Netherlands: Historical water management infrastructure needs documentation](https://github.com/Razorsixfive/World.GOV/issues/16) | [Review](issues/country-netherlands.md) |
| [Historical research: Successful government operations require investigation](https://github.com/Razorsixfive/World.GOV/issues/17) | [Review](issues/historical-achievement.md) |
| [Cross-country contracts: One international relationship needs review](https://github.com/Razorsixfive/World.GOV/issues/18) | [Review](issues/cross-country.md) |
| [Translations: Expand internationally approved confusion](https://github.com/Razorsixfive/World.GOV/issues/19) | [Review](issues/translation.md) |
| [Administrative patterns: One undocumented procedure requests recognition](https://github.com/Razorsixfive/World.GOV/issues/20) | [Review](issues/pattern-review.md) |

## Label conventions

Read-only inspection confirmed `good first issue` (`7057ff`), `help wanted` (`008672`) and `documentation` (`0075ca`). Existing descriptions/colors are retained. The other existing labels (`.NET`, accessibility, bug, dependencies, duplicate, enhancement, invalid, question, wontfix) are untouched.

The registered label descriptions and colors are in `issues.json`:

| Label | Color | Meaning |
| --- | --- | --- |
| country-module | 1d76db | Historical country proposals and contributions |
| data-only | c5def5 | Structured history without a C# extension |
| historical-content | 0e8a16 | Sourced accounts and editorial review |
| translation | bfd4f2 | Public interface and historical translations |
| cross-country | 5319e7 | Sourced relationships across countries |
| community-expansion | 006b75 | Voluntary recruitment and country proposals |

The existing historical-incident form already names `historical-content`; the new country proposal form does not depend on newly created labels to work.

## Publishing a future batch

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

Run one publisher at a time. Two runs can both check for an issue before either creates it. A later run skips open or closed issues that match the community marker, exact title or a recognized country name in the title. Check the skipped links in case a title matched an unrelated issue. The script only writes new issues and any missing labels.

Writes are never automatically retried. After a lost response, inspect GitHub and rerun: the next complete read can recover a created issue via its marker. Authentication/read/creation/verification failures stop the batch. A partial batch is safe to resume sequentially. Results print created and skipped URLs. No new token, App, workflow, repository variable or permission setting is introduced; use an already authorized account. Commit/merge the linked documentation and template before publishing the invitations.

## Before opening a pull request

Include at least one sourced incident. CI checks the files against the country, incident and source schemas. A reviewer still needs to read the sources and check that they support the account.
