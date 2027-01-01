# FinClient core drift gate (Q318-A)

`manifest.json` pins the full public FinClient SHA and SHA-256 of every vendored source file in `finclient/`.
The initial pin is FinClient 0.19.0, the source of the split; it includes transport, errors, paging, query, options,
envelope, SSE and webhook plumbing in all three languages. Source is vendored so offline CI needs no credentials.

`node scripts/check-core-drift.mjs` validates each vendored hash, applies the fixed namespace/package/host renames below,
then the explicit, reviewable `portChanges` hunks (line indexes and full before/after text), and compares the WHOLE result
with this repository's core. Unexpected edits fail. The hunks are data, never regexes that ignore retry/error logic.

Allowed mechanical renames: Fin.Copy and namespace/using Fin -> TradePlex; FinClient/finclient ->
TradePlexClient/tradeplexclient; FinCopy -> TradePlex; api.fincopy.io -> api.tradeplex.io.

Additional documented port changes: options remove Graph/News/Social blocks and validate only TradePlex key/host;
Python strict-envelope defaults true because only TradePlex remains; wording/line wrapping changes after brand renaming.
The TradePlex port also preserves response-envelope data on API errors so callers can inspect typed refusal details. Transport retry, timeout, cancellation, idempotency and paging algorithms are unchanged.

When fixing either client core, update both repositories. Advance this pin to the reviewed public FinClient commit,
vendor its exact source, and revise only the reviewed port hunks. Review manifest changes as code. A pinned baseline
cannot discover later upstream commits by itself; the deliberate pin update is part of every shared-core change.
The FinClient 0.20.0 split removes its TradePlex envelope/SSE paths; keep those TradePlex-specific paths here.
