# ADR 040. Prepare contributions in the static portal

Accepted locally on 14 December 2026. Extends [navigation](ADR-031-portal-navigation.md), [independent incidents](ADR-038-independent-incidents.md) and [engineering evidence](ADR-039-engineering-evidence.md).

## Decision

Use one Blazor publication page, shared controls, a typed selection projection and a small set of explicit record builders. [Studio format 1](../content-studio.md#studio-format-1) is a local transport. Only the trusted engine reads schemas, resolves packs and validates overlays. No browser operation selects filesystem paths, invokes MCP, stages a change, approves content or writes state.

The existing portal export option `--engineering v1` emits two independent sidecars from the validated catalog. Studio uses only `studio-v1.json`, with its own format and publication binding. The importer also compares the profile, digest, external version and owner. Retain the exact manifest owner during reference loading. External selections currently substitute DE alone. Other country data and Library records remain engine-owned. Never infer ownership from counts, browser claims, the first affected country or a repository URL.

Keep both sidecars outside publication hashes, legacy archive exports and the reviewed locale inputs. The Studio route alone fetches its index. Omit the index above 8,192 combined incidents and sources or 1 MiB serialized. A truncated inventory could falsely suggest an available ID. Missing, mismatched and old publications disable preparation. Revisit paging before larger selections. Restore the previous shell and matching data to roll back. Local drafts survive until explicitly cleared or browser data expires.

Razor renders text. Only fixed JSON download names and an exact engine repository correction template are available. The optional GitHub URL is capped at 1,800 characters, requires explicit review and uses encoded values. No issue destination is assumed for external content. The client never fetches contributor URLs. Checks on text and links are advisory. Reviewers must treat even a well-formed proposal as untrusted. Keep the existing path, link, pack, archive, CI and state protections in force. A browser file carries no admission rights.
