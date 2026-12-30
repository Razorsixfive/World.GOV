# Private Workbench compute and offline replay

This follow-up sits outside the completed [Revision 7 tracker](specifications/revision-7-tracker.md). It assigns no new phase. The [Workbench guide](https://github.com/Razorsixfive/World.GOV.Experiments/blob/main/WORKBENCH.md#gpu-and-language-models) covers setup, controls, storage and recovery.

## Ownership

World.GOV supplies localized guidance behind the existing council publication gate and retains sole authority for legal actions, state transitions and snapshots. No new website permission, SDK dependency, public contract or deployment configuration is required. World.GOV.Content has no changes.

World.GOV.Experiments owns the optional local browser benchmark and private model adapter. The Workbench uses its existing verified Dispatch v2 parent, ordered legal mask, one-turn intervention, immutable store and fresh replay session. A model can propose one recipient. Its response cannot supply engine operations. A saved turn binds the chosen action and projected input to the original parent. Repeating inference creates a separate turn. The public plan, projection and publication paths carry no private results.

## Local checks

| Requirement | Evidence |
| --- | --- |
| Publication isolation and localization | Release build and trimmed publish, 555 application and 17 analyzer tests, 38 script tests, authored validation with 2 countries, 22 incidents and 48 sources. Paired exports for all four repository combinations. Edge exercised both locales in those combinations and a legacy publication. |
| Discrete agreement | Edge 159 on NVIDIA Ampere, driver 621.47. Six recorded decisions repeated 64 times per batch. All five batches agreed with CPU and recorded actions. Tested with the reference and selected local builds. `node tests/gpu.mjs` covers missing WebGPU, cancellation, ties, overflow and disagreement. |
| Local chat boundary | `test_compute.py` rejects malformed choices and illegal actions. An illegal selection left the engine at the scheduling step. The successful fixture chose DOJ for first/4311. The browser test used reduced motion and keyboard controls at 320 pixels. |
| Offline recovery | Reopened the private job store without an endpoint. All four steps matched with both model and policy calls prohibited. The original artifact remained unchanged. Edge exercised the saved-turn list and replay with exactly one chat call across the original and replay. |
| Compatibility | Existing Workbench browser journey passed. Independent direct .NET control matched the complete reference snapshot at step 12 with the original step 9 disclosure. |

The final isolated Experiments suite passed all 50 tests in 377.831 seconds. One additional transport regression passed separately for cancellation, elapsed deadlines, local authorization, redirect refusal and bounded reads. Both English and Danish references downloaded from the combined publication passed explicit Workbench confirmation and produced seven policies and 21 trial rows each.

## Limits and handoff

The local HTTP fixture implements the required Chat Completions subset. A live Ollama model and other third-party runtimes remain unverified. Operators must review and isolate the local server, pin installed weights separately and enforce its resource limits. Preserve the original source, receipts and private directories for older records. No remote endpoint, downloaded weights, stochastic re-execution guarantee or public evidence admission is included.

WebGPU measures integer selection only. No transition acceleration or performance admission follows from parity. A performance study would need independent workload measurements, driver and peak-memory accounting, transfer and setup costs, exact replay and a declared admission rule. No subsequent revision is scheduled.
