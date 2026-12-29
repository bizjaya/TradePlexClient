# Contributing

Issues and pull requests are welcome. Please keep changes focused, include tests for behavior changes, and run the
checks for the affected language before opening a pull request.

- .NET: `dotnet build dotnet/TradePlexClient.slnx -c Release` and `dotnet test dotnet/TradePlexClient.slnx -c Release`
- TypeScript: `npm run typecheck`, `npm test`, and `npm run build` from `typescript/`
- Python: from `python/`, `pip install -e .[dev]`, then `ruff check .`, `mypy` and `pytest`; regenerate the types with
  `python scripts/generate_python.py` (CI fails if the generated files differ from the specs)
- Generated API types must be regenerated from the snapshots in `spec/` (TradePlex) with `powershell -File scripts/generate-all.ps1`; do not hand-edit generated files. See `spec/README.md`.
- EA wire constants live in `dotnet/src/TradePlexClient/Fxs/FxsWire*.cs`. After changing them, run
  `node scripts/generate-fxs-wire.mjs` to regenerate the TypeScript and Python mirrors;
  `node scripts/generate-fxs-wire.mjs --check` checks freshness. TypeScript exports them under `FxsWire`,
  Python under `fxs_wire` (Python keywords such as `None` use a trailing underscore).

Do not commit API keys, tokens, connection strings, webhook secrets, customer data, or internal URLs. Keep credentials in
local environment variables or a secret manager.
