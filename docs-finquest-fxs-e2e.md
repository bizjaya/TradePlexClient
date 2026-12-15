# FinQuest FXS API end-to-end plan

Scanned FINQ `XAPI/FQ/Areas/Mem` controllers and the `apps/` call sites. The route map is generated from route attributes in the seven FXS member controllers. Where a controller proxies directly to TradePlexClient, `clientMethods` names that exact SDK method. `apps/` uses generated FinQuest HTTP route clients; it does not import TradePlexClient directly.

| FinQuest controller | Verb | Route constant | TradePlexClient case |
|---|---|---|---|
| Mem_FinCopyAccountController.cs | GET | `API.Mem_FinCopyAccount.Ftrd` | GetFtrdAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.FtrdState` | SetFtrdStateAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.FtrdRetune` | RetuneFtrdAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.FtrdSettings` | SaveFtrdSettingsAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.FtrdPairMode` | SetFtrdPairModeAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.FtrdPairRules` | SaveFtrdPairRulesAsync |
| Mem_FinCopyAccountController.cs | GET | `API.Mem_FinCopyAccount.FtrdTickets` | FtrdTicketsAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.FtrdAdvise` | SendFadvAsync |
| Mem_FinCopyAccountController.cs | GET | `API.Mem_FinCopyAccount.FtrdAdvice` | FtrdAdviceAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.FadvAskDecide` | DecideFadvAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.FadvAskUndo` | UndoFadvAsync |
| Mem_FinCopyAccountController.cs | GET | `API.Mem_FinCopyAccount.FtrdDecisions` | FtrdDecisionsAsync |
| Mem_FinCopyAccountController.cs | GET | `API.Mem_FinCopyAccount.List` | ListAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.Sync` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.Make` | MakeAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.Waitlist` | JoinWaitlistAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.AcnoPassword` | ChangePasswordAsync |
| Mem_FinCopyAccountController.cs | GET | `API.Mem_FinCopyAccount.AcnoSettings` | GetSettingsAsync, GetPairAsync, StrategyAsync |
| Mem_FinCopyAccountController.cs | PATCH | `API.Mem_FinCopyAccount.AcnoSettings` | PatchSettingsAsync |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.AcnoStart` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.AcnoStop` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.AcnoRestart` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FinCopyAccountController.cs | POST | `API.Mem_FinCopyAccount.AcnoAdopt` | AdoptOpenTradesAsync |
| Mem_FinCopyTradeController.cs | POST | `API.Mem_FinCopyTrade.Modify` | OrderAsync, ModifyAsync |
| Mem_FinCopyTradeController.cs | POST | `API.Mem_FinCopyTrade.Cancel` | OrderAsync, CancelWaitingAsync |
| Mem_FinCopyTradeController.cs | PATCH | `API.Mem_FinCopyTrade.PairSettings` | PatchPairAsync |
| Mem_FxsBarController.cs | GET | `API.Mem_FxsBar.BarSrch` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsOrdController.cs | GET | `API.Mem_FxsOrd.List` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsOrdController.cs | POST | `API.Mem_FxsOrd.OrdrOpenList` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsOrdController.cs | POST | `API.Mem_FxsOrd.PreInfo` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsOrdController.cs | GET | `API.Mem_FxsOrd.View` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsOrdController.cs | GET | `API.Mem_FxsOrd.HistList` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsOrdController.cs | GET | `API.Mem_FxsOrd.HistView` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsOrdController.cs | POST | `API.Mem_FxsOrd.Make` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsOrdController.cs | POST | `API.Mem_FxsOrd.HdgMake` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPerfController.cs | GET | `API.Mem_FxsPerf.List` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPerfController.cs | GET | `API.Mem_FxsPerf.ViewId` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPerfController.cs | GET | `API.Mem_FxsPerf.Series` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPerfController.cs | GET | `API.Mem_FxsPerf.Bars` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPerfController.cs | GET | `API.Mem_FxsPerf.Contrib` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPerfController.cs | GET | `API.Mem_FxsPerf.Window` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPfolController.cs | GET | `API.Mem_FxsPfol.List` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPfolController.cs | GET | `API.Mem_FxsPfol.Summ` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPfolController.cs | GET | `API.Mem_FxsPfol.View + "/{pfno}"` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPosnController.cs | GET | `API.Mem_FxsPosn.List` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPosnController.cs | GET | `API.Mem_FxsPosn.Summ` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |
| Mem_FxsPosnController.cs | GET | `API.Mem_FxsPosn.ViewPsno` | Indirect through FinQuest domain service / local FXS data; upstream SDK call requires tracing in implementation |

Run `pwsh scripts/finquest-fxs-e2e.ps1 -DryRun` to print this route matrix. It sends no requests. c0 runs the live route set against a demo account through a signed-in FinQuest member session. Required sequence: verify member owns the demo account; save settings; open minimum permitted BUY and SELL separately; create a DCA order; verify list/view/history/performance/bar reads; close each side; restore settings; verify wrong PIN and missing Idempotency-Key errors, and the 409 key-not-configured response. The FXS positions and orders are independent BUY and SELL books.
