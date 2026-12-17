import json
import os
import re
from pathlib import Path

import conformance as c

root = Path(os.getenv("FINQUEST_SOURCE", r"C:\Users\VEJAY\Desktop\ABIZ\FINQ"))
api = (root / "XAPI/FQ/Misc/API.cs").read_text(encoding="utf-8-sig")
rows = []
for p in sorted((root / "XAPI/FQ/Areas/Mem").glob("*.cs")):
    if not re.match(r"Mem_(FinCopy|Fxs)", p.name):
        continue
    text = p.read_text(encoding="utf-8-sig")
    attrs = list(re.finditer(r"\[Http(Get|Post|Put|Patch|Delete)\((API\.(\w+)\.(\w+))([^\]]*)\)\]", text))
    for i, m in enumerate(attrs):
        verb, ref, group, field, suffix = m.groups()
        block = text[m.end() : attrs[i + 1].start() if i + 1 < len(attrs) else len(text)]
        section = re.search(r"public static class " + group + r"\s*\{(.*?)\n    \}", api, re.S).group(1)
        consts = dict(re.findall(r'public const string (\w+)\s*=\s*"([^"]*)"', section))
        base = consts.get("Route") or consts.get("Area", "mem") + "/" + consts["Base"]
        path = "/" + base + "/" + consts[field]
        extra = re.search(r'\+\s*"([^"]*)"', suffix)
        if extra:
            path += extra.group(1)
        path = re.sub(r":long(?=\})", "", path)
        methods = re.findall(r"\.Copy\.(Accounts|Orders|Fx|Changes|Webhooks)\.(\w+)\(", block)
        # Last action's trailing private helpers must not be attributed to that action.
        if field == "AcnoAdopt":
            methods = [("Accounts", "AdoptOpenTradesAsync")]
        if field == "Sync":
            methods = []
        native = [f"{r}.{n}" for r, n in methods]
        trace = "controller -> TradePlexClient"
        if group == "Mem_FinCopyAccount":
            if field in ["AcnoStart", "AcnoStop", "AcnoRestart"]:
                native = ["Accounts." + field[4:] + "Async"]
                trace = "controller -> TerminalAction -> TradePlexClient"
            if field == "Sync":
                native = [
                    "Accounts.ListAsync",
                    "Accounts.ListPairsAsync",
                    "Accounts.OrdersAsync",
                    "Accounts.HistoryAsync",
                    "Changes.GetAsync",
                ]
                trace = (
                    "Sync -> FinCopyChangeFeedQueue -> FinCopyChangeFeedWorker.Backfill/Drain "
                    "-> TradePlexClient (asynchronous)"
                )
            if field not in ["List", "Make", "Waitlist", "Sync"]:
                native = ["Accounts.GetAsync"] + native
                trace = "AccountClientAsync/TradeClientAsync (Accounts.GetAsync ownership check) -> " + trace
        if group == "Mem_FxsOrd":
            if field == "PreInfo":
                native = ["Orders.PreInfoAsync"]
                trace = "OrdPreInfoGet -> FinCopyTrading.Client -> Orders.PreInfoAsync"
            elif field == "Make":
                native = [
                    "Orders.MakeAsync",
                    "Accounts.OrderAsync",
                    "Accounts.OrdersAsync",
                ]
                trace = (
                    "AdmFxsOrdrMake -> FinCopyTrading.Make -> Orders.MakeAsync; close resolution "
                    "-> FinCopyClose.Resolve/Ticket -> Accounts.OrderAsync/OrdersAsync"
                )
            elif field == "HdgMake":
                native = ["Orders.HedgeAsync"]
                trace = "FxsOrdrHdgMake -> HostedHedge -> Orders.HedgeAsync"
            else:
                native = []
                trace = "FxsOrdSvc -> local mirrored order/history collection; refreshed by change-feed worker"
        if group in ["Mem_FxsPerf", "Mem_FxsPfol", "Mem_FxsPosn"]:
            native = []
            trace = group.replace("Mem_", "") + "Svc -> local persisted mirror; no synchronous SDK call"
        if group == "Mem_FxsBar":
            native = []
            trace = "BarSrch -> market bar service; no TradePlexClient call"
        if group == "Mem_FinCopyTrade":
            trace = "Account/FinCopyTrading.Client -> " + trace
        if group == "Mem_FxsBar":
            pass
        rows.append(
            dict(
                controller=p.name,
                verb=verb.upper(),
                route=ref,
                path=path,
                clientMethods=list(dict.fromkeys(native)),
                trace=trace,
            )
        )
# SDK methods have equivalent names; explicit names only where the SDK idiom differs.
pairs = {
    "Accounts.GetAsync": "AccountView",
    "Accounts.ListAsync": "AccountList",
    "Accounts.MakeAsync": "AccountMake",
    "Accounts.GetSettingsAsync": "AccountFxs",
    "Accounts.GetPairAsync": "AccountPair",
    "Accounts.ListPairsAsync": "AccountPairs",
    "Accounts.PatchSettingsAsync": "AccountSettings",
    "Accounts.PatchPairAsync": "AccountPairSettings",
    "Accounts.OrdersAsync": "AccountOrders",
    "Accounts.OrderAsync": "AccountOrder",
    "Accounts.HistoryAsync": "AccountOrderHistory",
    "Accounts.HistoryItemAsync": "AccountOrderHistoryView",
    "Accounts.GetFtrdAsync": "FtrdView",
    "Accounts.GetFadvSettingsAsync": "FadvStgView",
    "Accounts.SaveFadvSettingsAsync": "FadvStgEdit",
    "Accounts.PreviewFadvAsync": "FadvAskSrch",
    "Accounts.SendFadvAsync": "FadvAskMake",
    "Accounts.FadvHistoryAsync": "FadvAskList",
    "Accounts.FadvHistoryViewAsync": "FadvAskView",
    "Accounts.DecideFadvAsync": "FadvAskPtch",
    "Accounts.UndoFadvAsync": "FadvAskRset",
    "Accounts.SetFtrdStateAsync": "FtrdState",
    "Accounts.RetuneFtrdAsync": "FtrdRetune",
    "Accounts.SaveFtrdSettingsAsync": "FtrdSettings",
    "Accounts.SetFtrdPairModeAsync": "FtrdPairMode",
    "Accounts.SaveFtrdPairRulesAsync": "FtrdPairRules",
    "Accounts.FtrdTicketsAsync": "FtrdTickets",
    "Accounts.FtrdAdviceAsync": "FtrdAdvice",
    "Accounts.FtrdDecisionsAsync": "FtrdDecisions",
    "Accounts.ChangePasswordAsync": "AccountPassword",
    "Accounts.StartAsync": "AccountStart",
    "Accounts.StopAsync": "AccountStop",
    "Accounts.RestartAsync": "AccountRestart",
    "Accounts.AdoptOpenTradesAsync": "AdoptOpenTrades",
    "Orders.PreInfoAsync": "AccountTradePreInfo",
    "Orders.MakeAsync": "AccountTradeMake",
    "Orders.HedgeAsync": "AccountTradeHedgeMake",
    "Orders.ModifyAsync": "AccountTradeModify",
    "Orders.CancelWaitingAsync": "AccountTradeCancelWaiting",
    "Fx.StrategyAsync": "Strategy",
    "Fx.JoinWaitlistAsync": "WaitlistJoin",
    "Changes.GetAsync": "Changes",
}
pairs.update(
    {
        "Orders.AnswerDcaAsync": "AccountDcaAnswer",
        "Accounts.DcaQueueAsync": "AccountDcaQueue",
        "Webhooks.SetAsync": "WebhookSet",
        "Accounts.PerformanceAsync": "AccountPerformance",
        "Accounts.SetExternalRefAsync": "AccountExternalRef",
    }
)
for row in rows:
    row["family"] = "FXS member"
    row["cases"] = [pairs[n] for n in row["clientMethods"]]
    row["group"] = (
        "read-only"
        if row["verb"] == "GET" or row["route"].endswith((".PreInfo", ".OrdrOpenList", ".Sync"))
        else "write"
    )
    assert all(x in c.OPS for x in row["cases"])
extras = [
    (
        "Mem_SelfController.Accounts.cs",
        "PUT",
        "API.Mem_Self.AccountsKeysEdit",
        "/mem/self/accountskeysedit",
        ["Webhooks.SetAsync"],
        "InvAccKeysEdit -> BuildFinCopyKey -> Webhooks.SetAsync (registers the saved key webhook)",
    ),
    (
        "Adm_FxsAdoptController.cs",
        "POST",
        "API.Adm_FxsAdopt.Adopt",
        "/adm/fxsadopt/adopt",
        ["Accounts.AdoptOpenTradesAsync"],
        "FxsAdopt -> FinCopyTrading.Client -> Accounts.AdoptOpenTradesAsync",
    ),
    (
        "Mem_SigQueController.cs",
        "PATCH",
        "API.Mem_SigQue.ActMode",
        "/mem/sque/actmode",
        ["Accounts.GetAsync", "Orders.AnswerDcaAsync"],
        (
            "SigQueActMode -> FinCopyDcaApprovalSvc.AnswerAsync -> Accounts.GetAsync + Orders.AnswerDcaAsync "
            "(FXS HOT DCA rows only)"
        ),
    ),
    (
        "Adm_SigQueController.cs",
        "PATCH",
        "API.Adm_SigQue.SigQueActMode",
        "/adm/sque/sigqueactmode",
        ["Accounts.GetAsync", "Orders.AnswerDcaAsync"],
        "SigQueActMode -> FinCopyDcaApprovalSvc.AnswerAsync (FXS HOT DCA rows only)",
    ),
    (
        "Adm_SigQueController.cs",
        "POST",
        "API.Adm_SigQue.SigQueBulkApprove",
        "/adm/sque/sigquebulkapprove",
        ["Accounts.GetAsync", "Orders.AnswerDcaAsync"],
        "SigQueBulkApprove -> SigQueActMode -> FinCopyDcaApprovalSvc.AnswerAsync (each selected FXS HOT DCA row)",
    ),
]
for controller, verb, ref, path, methods, trace in extras:
    rows.append(
        dict(
            controller=controller,
            verb=verb,
            route=ref,
            path=path,
            clientMethods=methods,
            cases=[pairs[n] for n in methods],
            trace=trace,
            group="write",
            family="Related entry point",
        )
    )
Path("scripts/finquest-route-map.json").write_text(json.dumps(rows, indent=2) + "\n", encoding="utf-8")
print("routes", len(rows), "with upstream", sum(bool(x["cases"]) for x in rows))
# All direct call sites, including background and non-FXS entry points; exclude outputs before descending.
calls = []
for folder, dirs, files in os.walk(root / "XAPI/FQ"):
    dirs[:] = [d for d in dirs if d not in ["bin", "obj", "node_modules", ".git"]]
    for f in files:
        if not f.endswith(".cs"):
            continue
        p = Path(folder) / f
        for i, line in enumerate(p.read_text(encoding="utf-8-sig").splitlines(), 1):
            for r, n in re.findall(r"\.Copy\.(Accounts|Orders|Fx|Changes|Webhooks)\.(\w+)\(", line):
                calls.append(
                    dict(
                        file=str(p.relative_to(root)).replace("\\", "/"),
                        line=i,
                        client=f"{r}.{n}",
                        case=pairs.get(f"{r}.{n}"),
                    )
                )
Path("scripts/finquest-client-calls.json").write_text(json.dumps(calls, indent=2) + "\n", encoding="utf-8")
print(
    "calls",
    len(calls),
    "unmapped",
    list({x["client"] for x in calls if x["case"] is None}),
)
assert all(x["case"] for x in calls), "Every upstream call must map to a conformance case"
# Scan apps without descending into caches; record source references, never source text or values.
uses = []
for folder, dirs, files in os.walk(root / "apps"):
    dirs[:] = [d for d in dirs if d not in ["node_modules", ".next", ".next-testloc", "dist", ".turbo", ".git"]]
    for f in files:
        if not f.endswith((".ts", ".tsx")):
            continue
        p = Path(folder) / f
        for i, line in enumerate(p.read_text(encoding="utf-8-sig").splitlines(), 1):
            for match in re.finditer(
                r"FAPI\.mem\.(?:fincopy|fxsord|fxsperf|fxspfol|fxsposn|fxsbar)[\w.]*",
                line,
            ):
                uses.append(
                    dict(
                        file=str(p.relative_to(root)).replace("\\", "/"),
                        line=i,
                        routeReference=match.group(),
                    )
                )
Path("scripts/finquest-frontend-calls.json").write_text(json.dumps(uses, indent=2) + "\n", encoding="utf-8")
print("frontend route references", len(uses))
