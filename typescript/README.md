# TradePlexClient

TradePlex's half of FinClient, 0.1.0-0.19.0, continues here. Version 0.21.0 uses TradePlex's P2 OpenAPI contract.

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

P2 adds RS chosen/trading levels, per-side BMode, RECAP, recovery debt and installment evidence. Retired Camp/Dyn/Tilt
types leave. Read CHANGELOG.md before upgrading. Generated DTOs/types come from spec/tradeplex-v1.json; resources are
hand-written and checked against all spec operations by tests. See spec/README.md for regeneration and core/README.md
for the pinned shared-core drift policy. No FinClient dependency is installed.

### PlexAdvisor decisions (0.21.0)

Use Changes with one { SYM, Field, Decision } per choice (ACCEPT or DECLINE). Use an empty SYM for an account change. Omitted changes stay undecided. Refused changes cannot be decided. ACCEPT requires TrPin as well as the trade key and Idempotency-Key. For example: Changes: [{ SYM: "EURUSD", Field: "BTPP", Decision: "ACCEPT" }]. Undo restores only applied changes.

## Conformance

See the [shared conformance instructions](../README.md#tradeplexclient-conformance-tp640--tp593-p4). Run `scripts/conformance.py --language typescript` from the repository root; default is dry-run. Use `--offline` for synthetic native-SDK checks, and `--run` only for the explicitly configured demo.
