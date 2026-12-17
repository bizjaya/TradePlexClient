# FinQuest FXS end-to-end plan (TP593 Q320-A / TP640 P4)

Read-only source scan: FINQ `303092569a7dd563ead9e1e959390e9e3c9d4a5e`, XAPI/FQ and apps; no FinQuest file was changed and no server was called.

The original scope is **53 member FXS routes**: 29 account routes (including the six in the partial Fadv controller),
3 trade extras, 8 order routes, 6 performance routes, 3 portfolios, 3 positions and 1 bars route.
35 reach TradePlexClient synchronously or through a queued worker; 18 read local mirrors or market bars.
The previous 47-row list missed the six Fadv partial-controller routes.

The complete map adds **five related entry points**, for **58 total**: saved-key webhook registration, admin adoption,
member DCA decision, admin DCA decision, and admin bulk DCA approval. `scripts/finquest-client-calls.json` records all
70 direct SDK call sites with file/line and suite operation ID, including background jobs; none is unmapped.
`scripts/finquest-frontend-calls.json` records 49 FAPI member-FXS references in apps. Frontends call FinQuest routes,
not TradePlexClient directly. The route map gives concrete HTTP paths, helper/service chains and SDK case IDs.

The background change-feed worker re-reads accounts/settings/pairs/orders/history, sets external references and may
patch pair mappings. The hosted poll also reads the DCA queue; the daily performance job reads account lists and
performance; Advisor notices read asks and settings. Their individual SDK calls are covered in the 80-operation
suite. They run across members and are not account-scoped HTTP scenarios: do not invoke a generic job-run endpoint
as a demo test. `Sync` queues the worker; its HTTP success does not prove the later upstream work completed.

## Run c0's harness

```powershell
py -3 scripts/finquest-fxs-e2e.py --dry-run
# Equivalent Windows wrapper:
powershell -NoProfile -File scripts/finquest-fxs-e2e.ps1 -DryRun
# Live demo invocation; this task session did not run it:
py -3 scripts/finquest-fxs-e2e.py --run
# Or one route by its exact map identifier:
py -3 scripts/finquest-fxs-e2e.py --run --route 'POST API.Mem_FxsOrd.Make'
```

Every value is supplied through environment variables: `FINQUEST_BASE_URL`, `FINQUEST_JWT`, `FINQUEST_CONTEXT`,
`FINQUEST_CASE_INPUTS`, `TRADEPLEX_BASE_URL`, `TRADEPLEX_API_KEY`, `TRADEPLEX_DEMO_ACNO`, and
`TRADEPLEX_ALLOW_DEMO_WRITES=1`. Context is JSON with `acno`, `pfno`, `psno`, `oid`, `id`, `acctid` as needed by selected
routes. The upstream AccountView must return Fleet.Account.Kind=Demo, context ACNO must match, and FinQuest's portfolio
view must return that FinCopyAcno before any route scenario executes. Body ACNO/PFNO/PSNO/OID/ACCTID are restricted to
that context; provisioning may only reuse its demo login. Use an isolated demo-only key and owner.

`FINQUEST_CASE_INPUTS` is an environment JSON object keyed by `VERB API.Group.Action`. A value is one request or an
ordered array of requests, so NEW, AVG and CLA can exercise the same Make route. Each request accepts `body`, `query`,
`expectedStatus` (default 200), `messageContains`, `missingIdempotency`, `noSavedKey`, and optional `restore` requests.
A restore request names its `route` as `VERB API.Group.Action`, with body/query; cleanup runs in finally.
For missing-saved-key tests, set `FINQUEST_NO_KEY_JWT` to a separate member with no saved TradePlex key. No key is cleared
or changed by the harness. Expected errors must have the FinQuest envelope and match the expected status/reason.
No raw response, JWT, key, broker password or PIN is printed.

Required scenario preparation and order:

1. Run each SDK's read-only conformance first; prepare valid existing view IDs and run its full write group on isolated
   demo fixtures. The focused SDK trade scenario reads MinLot and waits for fills/closure itself (root README).
2. Run FinQuest reads with a JWT for that same owner and demo portfolio. Local mirrors can lag: run the Sync route and
   wait for the portfolio/order views to show the matching upstream account and request IDs before comparing them.
3. For Make, supply three ordered requests with ACT NEW / AVG / CLA, OTY OP_BUY and LOT equal to the upstream quote's
   MinLot, plus owner USNO, ACCTID, SVRNAME and a fresh RequestId. Put the CLA cleanup in NEW's restore list for an
   interrupted run. Poll upstream orders separately between fills; the generic route runner reports acceptance only.
   Run routes with `--route` in phase order when terminal-dependent fixtures need refreshing.
4. For settings/pair rules, snapshot the FinQuest Settings response in memory, submit a deliberate edit and supply the
   exact original values as restore requests; read back to compare. Password, terminal-stop, webhook and strategy
   operations require their own restoration inputs. The SDK focused settings case restores and checks EN automatically.
5. Use a fresh PIN-enabled FinQuest member JWT without an active PIN-session skip for the wrong-PIN FtrdState case;
   expect the status and refusal text from FINQ's MemTrade gate, not from TradePlex's API-key contract. Supply an invalid
   PIN only through the request's environment body. Reuse neither a cached PIN skip nor a staff/system principal.
6. Test absent Idempotency-Key on Ftrd/Fadv routes using `missingIdempotency:true`; test 409 and
   `messageContains:fincopy_key_not_configured` with `noSavedKey:true`. A bad saved TradePlex key needs a separately
   prepared owner; the harness never edits a member's stored key to create that condition.
7. Confirm terminal orders/history and restored settings after all routes. HTTP 200 from an order route is acceptance,
   not fill evidence. The harness checks route responses; c0 records the later worker and terminal observations.

Known contract gap: WrongTradingPin in `scripts/conformance-errors.json`. TradePlex API keys bypass PIN, and the
committed OpenAPI does not define session authentication or a PIN-specific HTTP status/error code. No SDK suite
claims a key-only wrong-PIN refusal. DemoMake's one-free-demo rule also means an existing owner's case can return
409; configure that explicit expected response or prepare a separate eligible owner. These are not silent skips.

## Route ledger

| Verb | FinQuest path | SDK operation cases | Source / chain |
|---|---|---|---|
| GET | `/mem/fincopy/account/{acno}/ftrd` | `AccountView`, `FtrdView` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/state` | `AccountView`, `FtrdState` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/retune` | `AccountView`, `FtrdRetune` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/settings` | `AccountView`, `FtrdSettings` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/pair-mode` | `AccountView`, `FtrdPairMode` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/pair-rules` | `AccountView`, `FtrdPairRules` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/{acno}/ftrd/tickets` | `AccountView`, `FtrdTickets` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/advise` | `AccountView`, `FadvAskMake` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/{acno}/ftrd/advice` | `AccountView`, `FtrdAdvice` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/advice/decide` | `AccountView`, `FadvAskPtch` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/advice/undo` | `AccountView`, `FadvAskRset` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/{acno}/ftrd/decisions` | `AccountView`, `FtrdDecisions` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/list` | `AccountList` | Mem_FinCopyAccountController.cs; controller -> TradePlexClient |
| POST | `/mem/fincopy/account/sync` | `AccountList`, `AccountPairs`, `AccountOrders`, `AccountOrderHistory`, `Changes` | Mem_FinCopyAccountController.cs; Sync -> FinCopyChangeFeedQueue -> FinCopyChangeFeedWorker.Backfill/Drain -> TradePlexClient (asynchronous) |
| POST | `/mem/fincopy/account/make` | `AccountMake` | Mem_FinCopyAccountController.cs; controller -> TradePlexClient |
| POST | `/mem/fincopy/account/waitlist/join` | `WaitlistJoin` | Mem_FinCopyAccountController.cs; controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/password` | `AccountView`, `AccountPassword` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/{acno}/settings` | `AccountView`, `AccountFxs`, `AccountPair`, `Strategy` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| PATCH | `/mem/fincopy/account/{acno}/settings` | `AccountView`, `AccountSettings` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/start` | `AccountView`, `AccountStart` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TerminalAction -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/stop` | `AccountView`, `AccountStop` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TerminalAction -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/restart` | `AccountView`, `AccountRestart` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TerminalAction -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/adopt` | `AccountView`, `AdoptOpenTrades` | Mem_FinCopyAccountController.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/{acno}/ftrd/fadv/preview` | `AccountView`, `FadvAskSrch` | Mem_FinCopyAccountController.Fadv.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopy/account/{acno}/ftrd/fadv/send` | `AccountView`, `FadvAskMake` | Mem_FinCopyAccountController.Fadv.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/{acno}/ftrd/fadv/settings` | `AccountView`, `FadvStgView` | Mem_FinCopyAccountController.Fadv.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| PUT | `/mem/fincopy/account/{acno}/ftrd/fadv/settings` | `AccountView`, `FadvStgEdit` | Mem_FinCopyAccountController.Fadv.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/{acno}/ftrd/fadv/history` | `AccountView`, `FadvAskList` | Mem_FinCopyAccountController.Fadv.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| GET | `/mem/fincopy/account/{acno}/ftrd/fadv/history/{id}` | `AccountView`, `FadvAskView` | Mem_FinCopyAccountController.Fadv.cs; AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> controller -> TradePlexClient |
| POST | `/mem/fincopytrade/modify` | `AccountOrder`, `AccountTradeModify` | Mem_FinCopyTradeController.cs; Account/FinCopyTrading.Client -> controller -> TradePlexClient |
| POST | `/mem/fincopytrade/cancel` | `AccountOrder`, `AccountTradeCancelWaiting` | Mem_FinCopyTradeController.cs; Account/FinCopyTrading.Client -> controller -> TradePlexClient |
| PATCH | `/mem/fincopytrade/pairsettings` | `AccountPairSettings` | Mem_FinCopyTradeController.cs; Account/FinCopyTrading.Client -> controller -> TradePlexClient |
| GET | `/mem/fxsbar/barsrch` | Local mirror / market bars | Mem_FxsBarController.cs; BarSrch -> market bar service; no TradePlexClient call |
| GET | `/mem/fxsord/list` | Local mirror / market bars | Mem_FxsOrdController.cs; FxsOrdSvc -> local mirrored order/history collection; refreshed by change-feed worker |
| POST | `/mem/fxsord/ordropenlist` | Local mirror / market bars | Mem_FxsOrdController.cs; FxsOrdSvc -> local mirrored order/history collection; refreshed by change-feed worker |
| POST | `/mem/fxsord/preinfo` | `AccountTradePreInfo` | Mem_FxsOrdController.cs; OrdPreInfoGet -> FinCopyTrading.Client -> Orders.PreInfoAsync |
| GET | `/mem/fxsord/view/{oid}` | Local mirror / market bars | Mem_FxsOrdController.cs; FxsOrdSvc -> local mirrored order/history collection; refreshed by change-feed worker |
| GET | `/mem/fxsord/hist/list` | Local mirror / market bars | Mem_FxsOrdController.cs; FxsOrdSvc -> local mirrored order/history collection; refreshed by change-feed worker |
| GET | `/mem/fxsord/hist/view/{oid}` | Local mirror / market bars | Mem_FxsOrdController.cs; FxsOrdSvc -> local mirrored order/history collection; refreshed by change-feed worker |
| POST | `/mem/fxsord/make` | `AccountTradeMake`, `AccountOrder`, `AccountOrders` | Mem_FxsOrdController.cs; AdmFxsOrdrMake -> FinCopyTrading.Make -> Orders.MakeAsync; close resolution -> FinCopyClose.Resolve/Ticket -> Accounts.OrderAsync/OrdersAsync |
| POST | `/mem/fxsord/hdgmake` | `AccountTradeHedgeMake` | Mem_FxsOrdController.cs; FxsOrdrHdgMake -> HostedHedge -> Orders.HedgeAsync |
| GET | `/mem/fxsperf/list` | Local mirror / market bars | Mem_FxsPerfController.cs; FxsPerfSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxsperf/view/{id}` | Local mirror / market bars | Mem_FxsPerfController.cs; FxsPerfSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxsperf/series` | Local mirror / market bars | Mem_FxsPerfController.cs; FxsPerfSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxsperf/bars` | Local mirror / market bars | Mem_FxsPerfController.cs; FxsPerfSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxsperf/contrib` | Local mirror / market bars | Mem_FxsPerfController.cs; FxsPerfSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxsperf/window` | Local mirror / market bars | Mem_FxsPerfController.cs; FxsPerfSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxspfol/list` | Local mirror / market bars | Mem_FxsPfolController.cs; FxsPfolSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxspfol/summ` | Local mirror / market bars | Mem_FxsPfolController.cs; FxsPfolSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxspfol/view/{pfno}` | Local mirror / market bars | Mem_FxsPfolController.cs; FxsPfolSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxsposn/list` | Local mirror / market bars | Mem_FxsPosnController.cs; FxsPosnSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxsposn/summ` | Local mirror / market bars | Mem_FxsPosnController.cs; FxsPosnSvc -> local persisted mirror; no synchronous SDK call |
| GET | `/mem/fxsposn/view/{psno}` | Local mirror / market bars | Mem_FxsPosnController.cs; FxsPosnSvc -> local persisted mirror; no synchronous SDK call |
| PUT | `/mem/self/accountskeysedit` | `WebhookSet` | Mem_SelfController.Accounts.cs; InvAccKeysEdit -> BuildFinCopyKey -> Webhooks.SetAsync (registers the saved key webhook) |
| POST | `/adm/fxsadopt/adopt` | `AdoptOpenTrades` | Adm_FxsAdoptController.cs; FxsAdopt -> FinCopyTrading.Client -> Accounts.AdoptOpenTradesAsync |
| PATCH | `/mem/sque/actmode` | `AccountView`, `AccountDcaAnswer` | Mem_SigQueController.cs; SigQueActMode -> FinCopyDcaApprovalSvc.AnswerAsync -> Accounts.GetAsync + Orders.AnswerDcaAsync (FXS HOT DCA rows only) |
| PATCH | `/adm/sque/sigqueactmode` | `AccountView`, `AccountDcaAnswer` | Adm_SigQueController.cs; SigQueActMode -> FinCopyDcaApprovalSvc.AnswerAsync (FXS HOT DCA rows only) |
| POST | `/adm/sque/sigquebulkapprove` | `AccountView`, `AccountDcaAnswer` | Adm_SigQueController.cs; SigQueBulkApprove -> SigQueActMode -> FinCopyDcaApprovalSvc.AnswerAsync (each selected FXS HOT DCA row) |

