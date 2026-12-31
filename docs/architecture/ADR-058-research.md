# ADR 058 · Trusted research publication

Revision 6.27 extends ADR 052 and ADR 057. It supersedes the signature requirement for routine new research under ADR 055. The legacy signed path keeps its signatures, expiry, replay and revocation checks. The two research paths are mutually exclusive.

## Source and admission

The release policy allows only Razorsixfive/World.GOV.Experiments main. Resolve a fresh bare Git fetch once, reject pins outside main history and read regular mode 100644 blobs by object ID. No checkout, submodule, submitted instructions, code or models participate. The engine checks the MIT notice and includes it in the site. The three-minute integration deadline includes Content. Invalid input stops the candidate before upload. See [operations](../ecosystem-release.md).

The sole pre-manifest exception is commit `04f08f8ee3898e1821f1e85d8a25cab008c6b7a1`. Its [migration inventory](../../release/research-bootstrap.json) selects the exact projection and RESEARCH.md from that commit. Every later revision requires research/manifest.json. There is no fallback to another commit or recursive JSON discovery. Preserve the observed and selected commit even when only guidance changed.

The [source manifest](../../schemas/research-manifest-v1.schema.json) is at most 16 KiB with zero to 16 unique lowercase IDs. Order defines presentation and deterministic pairing. Each entry binds ID, numeric three-part version, contract, exact byte length and lowercase SHA-256 for the artifact and evidence. Resolve only research/ID-VERSION.json (up to 64 KiB) and research/ID-VERSION.md (up to 32 KiB). The council evidence path is RESEARCH.md. Evidence is verified and withheld from the bundle. No other dependencies are supported. Keep public evidence free of secrets.

The maintainer checks attribution and reuse terms, safe disclosure, methods, actual replay and negative results before including a projection. Each flag must be true. They describe the source review. Validation checks structure, selected bytes and declaration consistency. It cannot certify independent reproduction. Preserve original evidence under its custody rules. Never refresh a digest in response to a mismatch.

## Capabilities

* [research-v1](../../schemas/research-v1.schema.json) remains closed to the original council bytes. Its fixed policy, model, registration, legal decision, ballot, seed and final audit rules remain in the council reader and view. Existing deep links and private previews work.
* [comparison-v1](../../schemas/comparison-v1.schema.json) records typed outcomes with optional metrics, one row per distinct trial. Use explicit null for absent environment, algorithm or seed across all rows. Use empty metric and value arrays for qualitative outcomes. Values follow the declared metric order and units, fixed-point JSON numbers up to 28 characters without exponents. Metric names are unique ignoring case. Trial names are unique. Preserve failures and describe limitations. SourceCommit identifies study code in Experiments, separate from the publication commit. Neither code nor weights are loaded. Authored study text is plain data. Interface controls use the portal locale.
* Both readers reject duplicate and unknown fields and limit JSON nesting to 12. New capabilities require a new reviewed contract. Compatible studies only change Experiments.

## Publication identity

The static research-index-v1.json contains base64 manifest bytes and the ordered array of exact base64 artifact bytes. The production browser requests this only for Laboratory, bounds the response at 1,600,000 bytes, checks the bundle and source manifest digests, then validates every artifact before showing any result. The public manifest records the bundle SHA-256 and source manifest SHA-256 (lockSha256), observed and selected commits and discovery mode. All enter the publication ID. Engineering verifies the final bytes independently of the web client. The exporter never feeds research into a government, catalog, reward or history computation.

Local launcher selections use the same validated index. The `local-commit` mode reads the checked-out main commit. The `local-tree` mode reads the manifest and declared files from the working tree and records HEAD as the base. Neither mode establishes remote trust or deployment. For these modes Engineering also validates the index before listing study IDs, versions and artifact digests.
