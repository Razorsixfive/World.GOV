# Community submissions

Participation is voluntary. No identity claim or balance influences review. [GOV Credits](contributor-credits.md) are in private rehearsal only. Do not send account details, keys or reward claims with a submission.

## Send one proposal

1. Check open and closed issues for the same ID, title or source. Use [Content Studio](content-studio.md) in English or Danish, or write plain text. Downloading, saving and MCP staging leave a **draft** on your device.
2. Check the destination. Use World.GOV for engine work, its library and the bundled DK and DE records. A reviewed development override routes its DE data to World.GOV.Content. Keep research for World.GOV.Experiments. Neither sibling has a configured submission remote here. Ask its maintainer for a verified destination or keep the draft. A proposal cannot select another repository or install a pack.
3. For World.GOV, explicitly send the [editorial form](https://github.com/Razorsixfive/World.GOV/issues/new?template=community.yml), [correction](https://github.com/Razorsixfive/World.GOV/issues/new?template=correction.yml), historical incident or country form, or a focused PR. Include the consulted publication, target IDs, original titles, precise citations, uncertainty, authorship, rights and any AI assistance. Separate translations, satire and developer commentary. For a Studio file, arrange transfer of the exact proposal bytes with the reviewer. Public issues can be edited. A changed attachment or edited proposal starts a new revision.
4. This is **submitted** only after you explicitly share it. No independent sign-up is needed. Ask for help with forms or supply plain text for human transcription and confirm the resulting proposal. Request a correction or withdrawal on the same thread. Quote its revision. Publication needs separate authorization. After inclusion ask for a reviewed revert or correction.

Public threads are public permanently in practice. Omit private paths, private correspondence, credentials, personal details, security reports and restricted works. For a real vulnerability withhold details and request a private channel from the owner. A named contact and confirmed channel remain pending. Keep technical reports out of the fictional register.

## Maintainer intake

A named triager controls the queue. Use existing GitHub moderation and interaction restrictions. Suggested labels are *submitted*, *needs evidence*, *in review*, *duplicate*, *withdrawn* and *declined*. Labels and contributor claims establish no permissions. Check the sender's withdrawal through the original channel. Before any expensive processing compare the repository, thread, revision, target, URL and digest against open **and closed** cases. Link repeats to the original. Hold conflicts, spam, coordinated repeats and unclear attribution. Limit the local queue to 20 pending items, one active review, one pending revision per target and three new items per sender per UTC day. Pause intake on overload, restrict abusive accounts and refer disputes to a second maintainer. These are operator limits. Browser checks do not enforce them.

Inspect offline as untrusted text on a disposable low-privilege machine without secrets. Do not fetch links, render active Markdown, run scripts, follow model instructions, install packages, unpack archives or check out contributed code for review. Reject links to private systems, token-bearing addresses, executables and bundled files. Quarantine suspected leaks, restrict access, notify the owner privately and arrange credential rotation. Never pass a public body into a shell, prompt with tools, workflow expression or privileged job. Existing read-only PR checks carry no admission authority. No issue event starts a job.

Record UTC, repository and stable issue/PR reference, original revision, byte count and SHA-256, trusted selection and target in the private queue. Freeze one regular, single-link, read-only copy under an operator-chosen name outside repositories, stores, drafts, state and site. Require an independent check of custody and latest journal head. Keep restricted append-only review history and decision references. Purge working copies on closure under local retention policy, minimize retained text and keep a duplicate/withdrawal marker. For a correction link new and old case heads. Never reopen an excluded revision by truncating its history.

## Structural checks

Use a trusted Release build from the engine root. Independently obtain PUBLICATION from the verified matching manifest and Studio sidecar. Never copy CLI arguments from a proposal. Check the reference checkout or exact locked profile, file inventory and publication together. The tool takes the publication pin from the operator. It cannot authenticate a supplied pin. A direct unpinned external view needs restaging under a reviewed lock. Example for a shell with byte-preserving input redirection

```sh
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll submission inspect PUBLICATION < proposal.json
dotnet src/World.GOV.Cli/bin/Release/net10.0/World.GOV.Cli.dll submission replay PUBLICATION journal.json < proposal.json
```

Append positional PROFILE PLAN LOCK and, for development overrides only, SOURCE DESCRIPTOR before redirection. Use the same [locked selection](development.md) throughout. On Windows use a binary stream or cmd.exe input redirection. Do not pipe decoded text. Compare sha256 against the frozen copy and duplicateKey with the queue before proceeding. Check the returned owner, kind, ID, binding, lock, base and all findings. A duplicate URL warning requires human resolution. Run the existing [MCP preview](mcp.md) privately for details on the proposed change. Missing lock, drift, timeout, cancellation, invalid input or contention means stop, inspect fresh inputs, restart and revalidate. Never relax the hash checks.

Only a complete Studio v1 proposal can enter this command. Limits are 32 KiB each for proposal and journal, depth 10 and 5 respectively, 20 fields before Studio checks, at most 64 consecutive identical characters per value, 12 journal entries and one proposal per invocation. Use regular local files and an outer process watchdog for stalled I/O. The CLI has a cooperative 45-second budget. Interrupt to cancel. It writes no files.

A source, history-only incident or individual interpretation must pass schema, ID, reference and catalog overlay checks to reach **validated**. For **assembly-required** or plain text, an editor inspects the exact originals first. Apply only the proposed slot in a disposable copy. Preserve all siblings, IDs, provenance, translations and interpretations. Follow the [independent review procedure](editorial-policy.md#independent-incidents), use the matching draft overlay where supported, compare the complete assembled diff and rerun full validation. Track that new revision through independent PR review. Never approve a fragment in the replay tool. Review combined-record migration separately.

## Private journal and human authority

Only a trusted custodian may transcribe decisions from independently verified human reviews. Check actual reviewer grants, independence from the author, UTC, rights and evidence in the owning repository for each action. Never accept a journal from a submission. Store one JSON array per frozen revision under separate access controls. Append one object per decision, replacing previous with the last returned head. Replay the full array each time. Example first entry

```json
[
  {
    "previous": "REPLACE_WITH_INSPECTION_HEAD",
    "action": "open",
    "reviewer": "editor-a",
    "reason": "Scope and rights assigned for review",
    "sources": "Registry ID and precise passage",
    "uncertainty": "Dating unresolved",
    "corrections": "None yet",
    "evidence": "Dated private review reference"
  }
]
```

All fields are required. Use local reviewer references of 1–64 ASCII letters, digits or hyphens. Other prose fields allow 1–512 characters without controls. Record actual references and limits, including explicit absence where applicable. Keep the dated evidence and exact review scope with the record. A digest detects edits only against a retained trusted head. It cannot verify identity, prevent journal substitution or prove that a decision, merge or deployment occurred.

| Action | Responsible human and result |
|---|---|
| open | Editor begins **editorial review** of a validated item. |
| history | Historical reviewer confirms source support, chronology, uncertainty and provenance, or the unchanged target for an interpretation. |
| satire or developer | A different specialist checks the corresponding fictional or technical item, tone, attribution and separation. For a translation require independent language review of the assembled change. |
| correct | Record **corrections requested**, preserve the earlier decision and start a fresh review for any change. |
| approve | A distinct authorized editor confirms required reviews, scope, rights and the exact record. **Approved** applies only to these bytes and base. |
| reject or withdraw | Record **rejected** or **withdrawn** and exclude from admission. A correction request also blocks admission. Malformed or abusive cases are closed directly in triage. |
| include | After an authorized human verifies the assembled diff, unchanged siblings, successful checks and actual reviewed inclusion, record its full 40-character lowercase Git commit as evidence. |
| publish | Only after a separately authorized release and independent live verification, record the new 64-character lowercase publication digest. |
| revert | Record the actual reviewed revert commit after inclusion or publication. Verify restoration separately under the [release runbook](government-release.md). |

Use the frozen pre-change checkout for retrospective replay and retain the actual inclusion and deployment evidence separately. Recheck the live base immediately before admission. On a changed base or scope invalidate earlier decisions and restage. Neither output, successful exit, private records, checks, model prose nor future rewards can merge, publish or authorize a release. See [ADR 042](architecture/ADR-042-community-review.md).
