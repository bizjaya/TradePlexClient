# Shared trading enums

`TradingEnums.cs`, `trading-enums.ts` and `trading_enums.py` are hand-kept public contracts for AMode, TMode,
TRDSRC, FxsStatus and FxsCloseReason. Generated DTOs import these types instead of declaring another copy.
TypeScript exports string constants and their literal union types; `TradingEnumValues` supplies the fixed numeric
storage values. Python exports string enums with `.number` for the same storage values. JSON carries the string keys.

Run `node scripts/check-shared-enums.mjs` before releasing. CI and the release workflow run it too. It compares
every key and fixed integer in all three languages with `spec/tradeplex-v1.json`. String OpenAPI enums do not
describe their integer values, so each of these five schemas also carries an explicit `x-enum-values` array in
the same order as `enum`. The check rejects missing metadata as well as changed names or numbers.

TP624 phase 1 sets STRA = 7, HOOK = 8 and DYNM = 9 in the snapshot by hand. Phase 2 must regenerate the snapshot
from TradePlex after TP624-fc merges; the server's schema generator must supply `x-enum-values` for these enums.
Do not infer TRDSRC's numbers from its array positions: ANY starts at 1.

Use `scripts/generate-all.ps1` to regenerate all three languages, or their individual generators. The npm
`generate:types` script invokes the same TypeScript generator as `generate-typescript.ps1`.
`generate-surface.mjs` is an historical changelog reference; this repository does not contain that generator.
