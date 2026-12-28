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
## TradePlexClient conformance (TP640 / TP593 P4)

The shared `scripts/conformance-cases.json` contains **85 operation cases: 45 READ-ONLY, 37 WRITE and 3 PARTNER**.
PARTNER cases are the partner pool routes (`x-partner-only`), which only a key an admin granted partner pool reading
may call; they run as their own group (`--group partner`), so a member key's live run never meets them.
`scripts/conformance.py` executes the same cases through .NET, TypeScript, or Python's actual public SDK methods.
Native adapters discover their methods against that inventory; they do not replace SDK calls with raw HTTP.
Raw replies are checked recursively against the OpenAPI source of the generated types (properties, arrays, enums,
primitive types, required fields, nullability, extra fields), alongside SDK deserialization and typed error metadata.
SSE consumes one event with a 30-second bound. Synthetic coverage proves the harness and wire contracts, not a broker fill.

Run from this repository's root with Python 3.10+ (`py -3` on this PC). All commands default to no network.
Ordinary `pytest` and `npm test` never contact a server, even if credentials are present.

```powershell
$work = 'D:\Users\VEJAY\AppData\Local\Temp\TP640-p4'
dotnet build dotnet/tests/TradePlexClient.Conformance/TradePlexClient.Conformance.csproj -c Release -o "$work/dotnet-adapter" -p:UseSharedCompilation=false --disable-build-servers
Push-Location typescript
.\node_modules\.bin\tsup.cmd tests/conformance-adapter.ts --format esm --out-dir "$work/ts-adapter" --no-splitting
Pop-Location
$env:TRADEPLEX_DOTNET_ADAPTER = "$work/dotnet-adapter/TradePlexClient.Conformance.dll"
$env:TRADEPLEX_TS_ADAPTER = "$work/ts-adapter/conformance-adapter.js"
py -3 scripts/conformance.py --language dotnet
py -3 scripts/conformance.py --language typescript --group write --offline
py -3 scripts/conformance.py --language python --group read-only --offline
```

Use `--language dotnet|typescript|python` with either group. `--offline` runs all cases with synthetic replies through
an injected transport and cannot make network calls. Without `--offline` or `--run`, it only prints the selected cases.
A real run needs **all three environment variables**, with no default server:
`TRADEPLEX_BASE_URL`, `TRADEPLEX_API_KEY`, `TRADEPLEX_DEMO_ACNO`. Missing values produce a clean SKIP.
Never put a key, JWT, cookie, PIN or broker password in a file, command argument, fixture committed to Git, or report.
Optional `TRADEPLEX_SYMBOL` selects the broker symbol (default EURUSD).

```powershell
# c0 runs these only after configuring an isolated demo through the environment.
py -3 scripts/conformance.py --language dotnet --group read-only --ci --run
py -3 scripts/conformance.py --language typescript --group read-only --ci --run
py -3 scripts/conformance.py --language python --group read-only --ci --run
# Explicit opt-in plus an upstream AccountView reporting Fleet.Account.Kind=Demo is mandatory.
$env:TRADEPLEX_ALLOW_DEMO_WRITES = '1'
py -3 scripts/conformance.py --language python --group write --case AccountSettings --case AccountTradeMake --run
```

The focused WRITE scenario toggles `Enabled`, restores the original `EN` in `finally`, and reads it back; opens NEW
at the quote's `MinLot`, waits for a BUY market ticket, sends AVG (a DCA order), waits for a second market ticket,
and closes the BUY side with CLA in `finally`, waiting for no remaining live orders. It requires an empty isolated
demo account, hedging support, an enabled symbol, working terminal, sufficient API credits, and DCA permitted by its
settings. Terminal waits expire after 120 seconds. A queued HTTP success alone does not count as a fill.

For the full live inventory, supply `TRADEPLEX_CONTEXT` as an environment JSON object with real existing
`prno`, `oid`, `isno`, `id` and `ask_id` (same ask ID in both SDK spellings). Views require existing pair, order,
history, strategy and Advisor ask records. Supply `TRADEPLEX_CASE_INPUTS` as an environment JSON object keyed by
operation ID. Each entry has `body`, optional `context` overrides, optional `expectedStatus` (default 200), and
`restore: [{"id":"AccountSettings","body":{"Enabled":true}}]` cleanup requests. Context override names are SDK
parameter names. The inventory names each generated request schema. The complete WRITE group checks all fixtures
before any mutation; missing fixtures are an error, never a passing skip. Restoration requests run in `finally`.
Every write target and cleanup target is re-read as Demo immediately before dispatch, and body ACNO must agree.
Settings, symbols, pair rules/modes, password, webhook and terminal-stop cases require explicit restoration requests.
Use a dedicated demo-only API key: webhook and strategy operations act on the key owner rather than just one account.

Lifecycle cases need separate preparation: AccountRemove requires a **different disposable Demo ACNO**, is last,
and never removes the primary test account. AccountMake/DemoMake may only submit the verified demo's login and
broker server; this runner will not provision unverified broker credentials. DemoMake offers **one free demo**;
for an owner who already has it, use the documented conflict response (`expectedStatus:409`), or a separately
prepared owner/account. Do not count that refusal as successful new-account provisioning.

Error cases are in `scripts/conformance-errors.json`. Every adapter checks bad-key HTTP 401 and the 17 operations
whose spec summaries explicitly require idempotency (HTTP 400), including envelope shape and preservation of
status/code/errors by the SDK. Adapters strip the SDK's automatically generated header at the transport boundary.
**Wrong PIN is a spec gap:** key calls explicitly bypass PIN; OpenAPI does not document member-session authentication
or a PIN-specific status/code. The runner prints this gap, not a fabricated pass. FinQuest's JWT harness accepts
wrong-PIN fixtures on a fresh PIN-enabled member session, plus missing-key 409 and missing-idempotency fixtures.

CI runs all 85 synthetic cases in every language. It also runs a short, seven-operation READ-ONLY subset and bad-key
check in all three when repository secrets `TRADEPLEX_BASE_URL`, `TRADEPLEX_API_KEY`, `TRADEPLEX_DEMO_ACNO` exist;
otherwise each reports SKIP. CI never runs WRITE and needs no additional secrets. No secrets were added by TP640.

FinQuest mapping and the executable JWT plan are in [docs-finquest-fxs-e2e.md](docs-finquest-fxs-e2e.md).
`py -3 scripts/finquest-fxs-e2e.py --dry-run` (or `powershell -NoProfile -File scripts/finquest-fxs-e2e.ps1 -DryRun`) lists every mapped route
and upstream client case without a server. Live demo execution belongs to c0; this change has not contacted one.
