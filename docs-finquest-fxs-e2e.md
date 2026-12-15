# FinQuest FXS API end-to-end plan

Source scan: `XAPI/FQ/Areas/Mem/Mem_FinCopyAccountController.cs` and `Mem_FinCopyTradeController.cs`; these proxy the member FinCopy/FXS surface through TradePlexClient. FinQuest `apps/` contains the generated client types/UI but no direct TradePlexClient calls. Run against a dedicated TradePlex demo ACNO and member JWT only. This script is a dry-run inventory; it deliberately sends no HTTP requests. c0 can use the FINQ localhost/demo harness to exercise each mapped member route, then compare returned status/body with the corresponding TradePlex operation in `scripts/conformance-cases.json`.

| FinQuest route family | TradePlex operation cases |
| Mem_FinCopyAccountController.cs | AccountList, AccountView, SettingsGet, PairList, OrderList, OrderMake, OrderModify, OrderCancelWaiting, OrderDcaAnswer, Performance, History, Activity, TerminalOperation |
| Mem_FinCopyTradeController.cs | AccountList, AccountView, SettingsGet, PairList, OrderList, OrderMake, OrderModify, OrderCancelWaiting, OrderDcaAnswer, Performance, History, Activity, TerminalOperation |

Write sequence on the demo account: read account/settings and preserve settings; open minimum permitted BUY then SELL separately; create a DCA order; answer/cancel if required; close each side; restore settings; verify order/history/activity/performance. Verify wrong PIN rejection, missing Idempotency-Key on required writes, and missing TradePlex key (409 `fincopy_key_not_configured`).
