# TradePlexClient

TradePlex's half of FinClient, 0.1.0-0.19.0, continues here. Version 0.24.0 uses TradePlex's P2 OpenAPI contract as deployed on 2026-12-13 (EA 2.51 units; Remove account).

Install `TradePlexClient` from NuGet, `@bizjaya/tradeplexclient` from npm, or `tradeplexclient` from PyPI.
The default host is `https://api.tradeplex.io`. Each language exposes one `TradePlexClient`; its resources are grouped
under `Copy` (.NET) / `copy` (TypeScript and Python): accounts, orders, fx, changes and webhooks.

```csharp
using TradePlex;
using var client = new TradePlexClient(new TradePlexClientOptions(Environment.GetEnvironmentVariable("TRADEPLEX_API_KEY")!));
var accounts = await client.Copy.Accounts.ListAsync();
```

```typescript
import { TradePlexClient } from "@bizjaya/tradeplexclient";
const client = new TradePlexClient({ apiKey: process.env.TRADEPLEX_API_KEY! });
const accounts = await client.copy.accounts.list();
```

```python
import os
from tradeplexclient import TradePlexClient
client = TradePlexClient(api_key=os.environ["TRADEPLEX_API_KEY"])
accounts = client.copy.accounts.list()
```

DTO members keep PascalCase and enums use string keys. Unknown enum keys are tolerated by .NET. Lists return a page with
items and paging. Writes carry an Idempotency-Key; supply a stable key when retrying at the application level.
Retries cover 429/502/503/504 when safe, respect Retry-After up to 60 seconds, and use capped jittered backoff otherwise.
Timeout applies per attempt (30 seconds by default); maximum retries defaults to three.

API keys belong in trusted server code. .NET can use a caller-owned authenticated HttpClient; TypeScript accepts a custom
fetch for the member session (credentials include by default without a key). The session cookie and trade PIN remain
TradePlex's responsibility. FinAdvisor requires an API key. Streams do not reconnect automatically: loop and retain your
change-feed cursor. Verify webhook signatures with `FinWebhook` (.NET/Python) or the npm `/webhook` export (Node only).

P2 adds RS chosen/trading levels, per-side BMode with its catastrophe stop, FinAdvisor protection, profit targets and DCA
off. The retired Camp/Dyn/Tilt types leave. Current AMode values include DYNM (7) and HOOK (8). Read CHANGELOG.md before upgrading. Generated DTOs/types come from spec/tradeplex-v1.json; resources are
hand-written and checked against all spec operations by tests. See spec/README.md for regeneration and core/README.md
for the pinned shared-core drift policy. No FinClient dependency is installed.
# TradePlexClient conformance

The opt-in live conformance runners use environment variables only: `TRADEPLEX_BASE_URL`, `TRADEPLEX_API_KEY`, and `TRADEPLEX_DEMO_ACNO`. Never place credentials in files or command arguments. CI runs the read-only subset only when `TRADEPLEX_BASE_URL`, `TRADEPLEX_API_KEY`, and `TRADEPLEX_DEMO_ACNO` repository secrets are configured; otherwise it reports a clean skip. Writes require `TRADEPLEX_ALLOW_DEMO_WRITES=1` and verify the selected account is demo before any mutation. They are intended for isolated demo accounts only.

The shared inventory is `scripts/conformance-cases.json`; it mirrors every OpenAPI operation. Run language suites from their directories using the instructions in their README. A live run contacts the configured endpoint. Do not run against production or a real account. `scripts/finquest-fxs-e2e.ps1 -DryRun` prints the FinQuest routes and case mapping without making requests.

Per-language live read-only smoke tests are opt-in: the .NET conformance console, TypeScript Vitest suite, and Python pytest suite use TRADEPLEX_BASE_URL, TRADEPLEX_API_KEY, and TRADEPLEX_DEMO_ACNO. They skip when values are absent. Writes require TRADEPLEX_ALLOW_DEMO_WRITES=1 and a verified Demo account; no mutation is sent by these preliminary guard tests. FinQuest route inventory: scripts/finquest-route-map.json; dry-run: pwsh scripts/finquest-fxs-e2e.ps1 -DryRun.
