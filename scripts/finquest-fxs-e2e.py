"""FinQuest member-JWT route runner. Defaults to a complete, network-free plan."""

from __future__ import annotations

import argparse
import json
import os
import re
from urllib.parse import quote, urlencode

from conformance import CASES, ROOT, PythonAdapter, assert_reply

MAP = json.loads((ROOT / "scripts/finquest-route-map.json").read_text(encoding="utf-8"))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--run", action="store_true")
    parser.add_argument("--dry-run", action="store_true")
    parser.add_argument("--route", action="append", help="VERB API.Group.Action; repeat to select routes")
    args = parser.parse_args()
    if args.run and args.dry_run:
        parser.error("--run and --dry-run are mutually exclusive")
    selected = [r for r in MAP if not args.route or r["verb"] + " " + r["route"] in args.route]
    if args.route and len(selected) != len(set(args.route)):
        parser.error("Unknown or duplicate route")
    for row in selected:
        upstream = ", ".join(
            f"{method} => {case}" for method, case in zip(row["clientMethods"], row["cases"], strict=True)
        )
        print(f"{row['verb']} {row['path']} -> {upstream or 'LOCAL: no synchronous SDK call'}")
        print(f"  {row['trace']}")
    if not args.run:
        print(f"DRY RUN: {len(selected)} routes; no network")
        return
    required = [
        "FINQUEST_BASE_URL",
        "FINQUEST_JWT",
        "FINQUEST_CONTEXT",
        "FINQUEST_CASE_INPUTS",
        "TRADEPLEX_BASE_URL",
        "TRADEPLEX_API_KEY",
        "TRADEPLEX_DEMO_ACNO",
    ]
    missing = [n for n in required if not os.getenv(n)]
    if missing:
        raise RuntimeError("Missing environment variables: " + ", ".join(missing))
    if os.getenv("TRADEPLEX_ALLOW_DEMO_WRITES") != "1":
        raise RuntimeError("--run requires TRADEPLEX_ALLOW_DEMO_WRITES=1, including POST read/refresh routes")
    context = json.loads(os.environ["FINQUEST_CONTEXT"])
    acno = int(os.environ["TRADEPLEX_DEMO_ACNO"])
    if int(context.get("acno", 0)) != acno:
        raise RuntimeError("FinQuest context must name the verified demo ACNO")
    view = next(c for c in CASES if c["id"] == "AccountView")
    adapter = PythonAdapter()
    account = assert_reply(view, adapter.call(view, {"acno": acno}))
    if account.get("Fleet", {}).get("Account", {}).get("Kind") != "Demo":
        raise RuntimeError("Refusing FinQuest run: upstream account is not Demo")
    fixtures = json.loads(os.environ["FINQUEST_CASE_INPUTS"])
    missing = [r["verb"] + " " + r["route"] for r in selected if r["verb"] + " " + r["route"] not in fixtures]
    if missing:
        raise RuntimeError("FINQUEST_CASE_INPUTS is missing: " + ", ".join(missing))
    # Verify FinQuest's portfolio really points at the same upstream account before any write.
    portfolio = request("GET", f"/mem/fxspfol/view/{int(context['pfno'])}", None, {}, 200)
    if portfolio.get("FinCopyAcno") != acno:
        raise RuntimeError("FinQuest PFNO does not map to the verified TradePlex demo ACNO")
    for row in selected:
        fixture = fixtures[row["verb"] + " " + row["route"]]
        steps = fixture if isinstance(fixture, list) else [fixture]
        for step in steps:
            body = step.get("body")
            check_scope(body, context, account)
            if "SigQue" in row["route"]:
                ids = body.get("Ids", [body.get("Id")]) if isinstance(body, dict) else []
                if not ids or not all(ids):
                    raise RuntimeError("DCA decisions require explicit queue row IDs")
                for queue_id in ids:
                    queue = request("GET", "/mem/sque/view/" + quote(str(queue_id), safe=""), None, {}, 200)
                    if queue.get("PFNO") != context["pfno"]:
                        raise RuntimeError("DCA queue row is outside the verified demo portfolio")
            path = re.sub(r"\{(\w+)\}", lambda m: quote(str(context[m[1]]), safe=""), row["path"])
            try:
                request(row["verb"], path, body, step.get("query", {}), step.get("expectedStatus", 200), step)
                print("PASS " + row["verb"] + " " + row["route"])
            finally:
                for cleanup in step.get("restore", []):
                    target = next(r for r in MAP if r["verb"] + " " + r["route"] == cleanup["route"])
                    check_scope(cleanup.get("body"), context, account)
                    target_path = re.sub(r"\{(\w+)\}", lambda m: quote(str(context[m[1]]), safe=""), target["path"])
                    request(target["verb"], target_path, cleanup.get("body"), cleanup.get("query", {}), 200)
    print(f"PASS {len(selected)} FinQuest route cases (execution is queued; confirm terminal state separately)")


def check_scope(body, context, account):
    if not isinstance(body, dict):
        return
    for name, expected in [
        ("ACNO", context["acno"]),
        ("PFNO", context["pfno"]),
        ("PSNO", context.get("psno")),
        ("OID", context.get("oid")),
    ]:
        if name in body and str(body[name]) != str(expected):
            raise RuntimeError(f"Body {name} is outside the verified demo context")
    if "ACCTID" in body and str(body["ACCTID"]) != str(account["Fleet"]["Account"].get("Login")):
        raise RuntimeError("Body ACCTID differs from demo context")
    if "BrokerServerId" in body and body["BrokerServerId"] != account["Fleet"]["Account"].get("BrokerServerId"):
        raise RuntimeError("Body broker server differs from the verified demo")
    if "SVRNAME" in body and body["SVRNAME"] != (account["Fleet"].get("BrokerServer") or {}).get("ServerName"):
        raise RuntimeError("Body SVRNAME differs from the verified demo broker server")
    if "Login" in body and body["Login"] != account["Fleet"]["Account"].get("Login"):
        raise RuntimeError("Provisioning may only reuse the verified demo login")


def request(verb, path, body, query, expected, fixture=None):
    from tradeplexclient._transport import HttpRequest, UrllibTransport

    fixture = fixture or {}
    jwt = os.environ["FINQUEST_NO_KEY_JWT"] if fixture.get("noSavedKey") else os.environ["FINQUEST_JWT"]
    headers = {"Authorization": "Bearer " + jwt, "Content-Type": "application/json"}
    if not fixture.get("missingIdempotency"):
        import uuid

        headers["Idempotency-Key"] = str(uuid.uuid4())
    url = os.environ["FINQUEST_BASE_URL"].rstrip("/") + path
    if query:
        url += "?" + urlencode(query, doseq=True)
    response = UrllibTransport().send(
        HttpRequest(verb, url, headers, json.dumps(body).encode() if body is not None else None)
    )
    if response.status != expected:
        raise RuntimeError(f"{verb} {path}: expected HTTP {expected}, got {response.status}")
    reply = json.loads(response.body)
    if not isinstance(reply.get("code"), int) or not isinstance(reply.get("isOk"), bool):
        raise TypeError(f"{verb} {path}: missing response envelope fields")
    if reply["isOk"] != (expected == 200):
        raise RuntimeError(f"{verb} {path}: unexpected isOk")
    if fixture.get("messageContains") and fixture["messageContains"] not in (reply.get("message") or ""):
        raise RuntimeError(f"{verb} {path}: expected refusal reason is missing")
    return reply.get("data")


if __name__ == "__main__":
    main()
