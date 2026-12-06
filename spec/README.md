# TradePlex OpenAPI

The committed P2 snapshot is spec/tradeplex-v1.json. Every generator accepts a path, defaulting to that file.

```powershell
./scripts/generate-all.ps1 -Spec spec/tradeplex-v1.json
# Or separately:
./scripts/generate-dotnet.ps1 -Spec spec/tradeplex-v1.json
./scripts/generate-typescript.ps1 -Spec spec/tradeplex-v1.json
python scripts/generate_python.py spec/tradeplex-v1.json
```

Run npm ci in typescript first; Python 3.10+ and the pinned dotnet tool are needed. Commit source spec and all generated outputs together. The daily drift job compares https://api.tradeplex.io/openapi/v1.json; drift is expected until TradePlex deploys P2.
