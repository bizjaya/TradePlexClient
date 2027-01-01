"""Shared native-SDK conformance runner. Default: dry run; --run alone permits network."""

from __future__ import annotations

import argparse
import inspect
import json
import os
import re
import subprocess
import sys
import uuid
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "python"))
SPEC = json.loads((ROOT / "spec/tradeplex-v1.json").read_text(encoding="utf-8"))
CASES = json.loads((ROOT / "scripts/conformance-cases.json").read_text(encoding="utf-8-sig"))
OPS = {
    o["operationId"]: o
    for p in SPEC["paths"].values()
    for m, o in p.items()
    if m in {"get", "post", "patch", "put", "delete"}
}
ERRORS = {e["id"]: e for e in json.loads((ROOT / "scripts/conformance-errors.json").read_text(encoding="utf-8"))}


def validate(value, schema, path="reply"):
    """Check wire values before SDK coercion, against the generated types' OpenAPI source."""
    if value is None:
        if schema.get("nullable") or not schema.get("type") and not schema.get("$ref"):
            return
        raise AssertionError(f"{path}: unexpected null")
    if "$ref" in schema:
        return validate(value, SPEC["components"]["schemas"][schema["$ref"].split("/")[-1]], path)
    for part in schema.get("allOf", []):
        validate(value, part, path)
    if "enum" in schema:
        assert value in schema["enum"], f"{path}: unknown enum value"
    kind = schema.get("type")
    types = {"object": dict, "array": list, "string": str, "integer": int, "number": (int, float), "boolean": bool}
    if kind in types:
        assert isinstance(value, types[kind]), f"{path}: expected {kind}"
        if kind in {"integer", "number"}:
            assert not isinstance(value, bool), f"{path}: boolean used as number"
    if isinstance(value, dict) and kind == "object":
        props = schema.get("properties", {})
        for field in schema.get("required", []):
            assert field in value, f"{path}.{field}: required"
        for field, item in value.items():
            if field in props:
                validate(item, props[field], f"{path}.{field}")
            elif schema.get("additionalProperties") is False:
                raise AssertionError(f"{path}.{field}: undocumented field")
            elif isinstance(schema.get("additionalProperties"), dict):
                validate(item, schema["additionalProperties"], f"{path}.{field}")
    if isinstance(value, list) and kind == "array":
        for index, item in enumerate(value):
            validate(item, schema["items"], f"{path}[{index}]")


def sample(schema, depth=0):
    if depth > 15:
        return None
    if "$ref" in schema:
        return sample(SPEC["components"]["schemas"][schema["$ref"].split("/")[-1]], depth + 1)
    if "enum" in schema:
        return schema["enum"][0]
    kind = schema.get("type")
    if kind == "object":
        return {
            k: sample(v, depth + 1)
            for k, v in schema.get("properties", {}).items()
            if (not v.get("nullable") or k == "data") and k != "chksum"
        }
    if kind == "array":
        return []
    return {
        "integer": 1,
        "number": 0.01,
        "string": "2026-12-15T00:00:00Z" if schema.get("format") == "date-time" else "test",
        "boolean": True,
    }.get(kind)


class Recorder:
    seen = None

    def data(self, verb, path, **kwargs):
        self.seen = (verb, "/" + path.split("?")[0])
        return {}

    page = data

    def stream(self, path):
        self.seen = ("GET", "/" + path)
        return type("Stream", (), {"lines": []})()


def python_inventory():
    from tradeplexclient.copy import (
        AccountsResource,
        ChangesResource,
        FxResource,
        OrdersResource,
        WebhooksResource,
    )

    result = {}
    recorder = Recorder()
    for cls in [AccountsResource, OrdersResource, FxResource, ChangesResource, WebhooksResource]:
        for name, fn in inspect.getmembers(cls, inspect.isfunction):
            if name.startswith("_") or name.endswith(("_pages", "_items")) or name in {"read_pages", "read_all"}:
                continue
            params = inspect.signature(fn).parameters
            args = {
                p.name: {} if p.name == "command" else 1 if str(p.annotation) == "int" else "test"
                for p in params.values()
                if p.name != "self" and p.default is inspect.Parameter.empty
            }
            recorder.seen = None
            value = getattr(cls(recorder), name)(**args)
            if inspect.isgenerator(value):
                list(value)
            verb, path = recorder.seen
            matches = [
                c for c in CASES if c["method"] == verb and re.fullmatch(re.sub(r"\{[^}]+\}", "[^/]+", c["path"]), path)
            ]
            exact = [c for c in matches if c["path"] == path]
            (case,) = exact or matches
            result[case["id"]] = {"resource": cls.__name__.replace("Resource", "").lower(), "method": name}
    return result


def group_of(case):
    """Partner routes (x-partner-only) need a key an admin granted partner pool reading, so they run on their own."""
    if OPS[case["id"]].get("x-partner-only"):
        return "partner"
    return "read-only" if case["method"] == "GET" else "write"


def check_inventory():
    assert len(CASES) == len(OPS) == 89
    assert {c["id"] for c in CASES} == set(OPS) == set(python_inventory())
    for c in CASES:
        assert c["group"] == group_of(c)
    print("PASS inventory: 89 public operations")


class PythonAdapter:
    def __init__(self):
        self.inventory = python_inventory()

    def call(self, case, context, body=None, **flags):
        from tradeplexclient import TradePlexClient
        from tradeplexclient._transport import (
            HttpResponse,
            StreamResponse,
            UrllibTransport,
        )

        item = self.inventory[case["id"]]
        captured = {}

        class Transport:
            def send(self, request):
                if flags.get("missingIdempotency"):
                    from dataclasses import replace

                    request = replace(
                        request, headers={k: v for k, v in request.headers.items() if k.lower() != "idempotency-key"}
                    )
                captured.update(verb=request.method, path=request.url.split(".invalid")[-1])
                captured["hasIdempotency"] = any(k.lower() == "idempotency-key" for k in request.headers)
                if flags.get("mock"):
                    response = HttpResponse(flags.get("status", 200), {}, json.dumps(flags["reply"]).encode())
                else:
                    response = UrllibTransport().send(request)
                captured.update(status=response.status, reply=json.loads(response.body))
                return response

            def stream(self, request):
                if flags.get("mock"):
                    response = StreamResponse(200, {}, iter([b"event: ready\n", b"data: {}\n", b"\n"]))
                else:
                    response = UrllibTransport().stream(request)
                captured.update(status=response.status, stream=True)
                return response

        api = TradePlexClient(
            api_key="invalid-conformance-key" if flags.get("badKey") else os.getenv("TRADEPLEX_API_KEY", "offline"),
            base_url="https://offline.invalid" if flags.get("mock") else os.environ["TRADEPLEX_BASE_URL"],
            max_retries=0,
            transport=Transport(),
        )
        method = getattr(getattr(api.copy, item["resource"]), item["method"])
        args = {}
        for p in inspect.signature(method).parameters.values():
            if p.name == "command":
                args[p.name] = body or {}
            elif p.name == "idempotency_key":
                args[p.name] = None if flags.get("missingIdempotency") else str(uuid.uuid4())
            elif p.name in context:
                args[p.name] = context[p.name]
            elif p.default is inspect.Parameter.empty:
                raise ValueError(f"{case['id']}: missing context {p.name}")
        try:
            value = method(**args)
            if inspect.isgenerator(value):
                try:
                    next(value)
                finally:
                    value.close()
            captured["sdkOk"] = True
        except Exception as error:  # noqa: BLE001 - preserve only typed error metadata, never secret response text
            captured["sdkOk"] = False
            captured["sdkStatus"] = getattr(error, "status_code", None)
            captured["sdkCode"] = getattr(error, "code", None)
            captured["sdkErrors"] = list(getattr(error, "errors", []))
            if "status" not in captured:
                raise RuntimeError(f"{case['id']}: SDK failed before receiving HTTP response") from None
        return captured


class ProcessAdapter:
    def __init__(self, command):
        self.process = subprocess.Popen(
            command, cwd=ROOT, stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True, encoding="utf-8"
        )

    def call(self, case, context, body=None, **flags):
        self.process.stdin.write(json.dumps(dict(case=case, context=context, body=body, **flags)) + "\n")
        self.process.stdin.flush()
        line = self.process.stdout.readline()
        if not line:
            raise RuntimeError("Native adapter stopped before returning a result")
        result = json.loads(line)
        if "fatal" in result:
            raise RuntimeError(f"{case['id']}: native adapter failed before HTTP response")
        return result

    def close(self):
        self.process.stdin.close()
        try:
            self.process.wait(timeout=5)
        except subprocess.TimeoutExpired:
            self.process.kill()
            self.process.wait()


def adapter_for(language):
    if language == "python":
        return PythonAdapter()
    if language == "typescript":
        return ProcessAdapter(["node", os.environ["TRADEPLEX_TS_ADAPTER"]])
    return ProcessAdapter(["dotnet", os.environ["TRADEPLEX_DOTNET_ADAPTER"], "--adapter"])


def assert_reply(case, result, status=200):
    assert result["status"] == status, f"{case['id']}: expected HTTP {status}, got {result['status']}"
    assert result["sdkOk"] == (status == 200), f"{case['id']}: SDK success/error disagrees with HTTP"
    if case["id"] == "Stream" and status == 200:
        assert result.get("stream"), "SSE was not consumed"
        return None
    schema = OPS[case["id"]]["responses"][str(status)]["content"]["application/json"]["schema"]
    reply = result["reply"]
    validate(reply, schema)
    assert isinstance(reply.get("code"), int) and isinstance(reply.get("isOk"), bool)
    assert reply["isOk"] == (status == 200)
    if status != 200:
        assert isinstance(reply.get("message"), str) and reply["message"].strip()
        assert result.get("sdkStatus") == status, "SDK did not preserve error status"
        assert result.get("sdkCode") == reply["code"], "SDK did not preserve envelope code"
        assert result.get("sdkErrors") == (reply.get("errors") or []), "SDK did not preserve errors"
    else:
        assert "data" in reply
    return reply.get("data")


def requires_idempotency(op):
    text = op.get("summary", "").lower()
    return "idempotency" in text and ("required" in text or "send an idempotency" in text or "idempotency-key:" in text)


def require_demo(account):
    fleet = account.get("Fleet") if isinstance(account, dict) else None
    details = fleet.get("Account") if isinstance(fleet, dict) else None
    if not isinstance(details, dict) or details.get("Kind") != "Demo":
        raise RuntimeError("Refusing WRITE: account read did not report Kind=Demo")


def demo_trade(call, context):
    """Smallest market lot, one AVG DCA order, finally close the BUY side."""
    import time

    quote = call("AccountQuote")
    lot = quote.get("MinLot", 0)
    if lot <= 0 or quote.get("LotStep", 0) <= 0:
        raise RuntimeError("Quote must supply positive MinLot/LotStep")
    if call("AccountOrders"):
        raise RuntimeError("Use an isolated demo with no existing open orders")
    body = {"SYM": context["symbol"], "OTY": "OP_BUY", "LOT": lot}
    try:
        call("AccountTradeMake", dict(body, ACT="NEW"))
        deadline = time.monotonic() + 120

        def filled():
            return [
                o
                for o in call("AccountOrders")
                if o.get("SYM") == context["symbol"]
                and o.get("DIR") == "BUY"
                and o.get("OKI") == "MO"
                and o.get("TID", 0) > 0
            ]

        while not filled():
            if time.monotonic() > deadline:
                raise RuntimeError("NEW did not reach the terminal within 120 seconds")
            time.sleep(2)
        call("AccountTradeMake", dict(body, ACT="AVG"))
        deadline = time.monotonic() + 120
        while len(filled()) < 2:
            if time.monotonic() > deadline:
                raise RuntimeError("DCA order did not appear within 120 seconds")
            time.sleep(2)
    finally:
        call("AccountTradeMake", dict(body, ACT="CLA"))
        deadline = time.monotonic() + 120
        while call("AccountOrders"):
            if time.monotonic() > deadline:
                raise RuntimeError("BUY side did not close within 120 seconds")
            time.sleep(2)


def execute(adapter, chosen, offline):
    context = {
        "acno": int(os.getenv("TRADEPLEX_DEMO_ACNO", "1")),
        "prno": 1,
        "oid": 1,
        "isno": 1,
        "id": "fixture",
        "ask_id": "fixture",
        "symbol": os.getenv("TRADEPLEX_SYMBOL", "EURUSD"),
        "sym6": os.getenv("TRADEPLEX_SYM6", "XAUUSD"),
    }
    context.update(json.loads(os.getenv("TRADEPLEX_CONTEXT", "{}")))
    fixtures = json.loads(os.getenv("TRADEPLEX_CASE_INPUTS", "{}"))
    by_id = {c["id"]: c for c in CASES}
    count = 0

    def call(case_id, body=None, status=200, **flags):
        nonlocal count
        case = by_id[case_id]
        ctx = dict(context, **fixtures.get(case_id, {}).get("context", {}))
        if not offline and case["group"] == "write":
            checked = adapter.call(by_id["AccountView"], dict(context, acno=ctx["acno"]))
            demo = assert_reply(by_id["AccountView"], checked)
            require_demo(demo)
            if isinstance(body, dict) and "ACNO" in body and body["ACNO"] != ctx["acno"]:
                raise RuntimeError("Body ACNO does not match the verified account")
        options = dict(flags)
        if offline:
            if case_id == "Stream":
                reply = None
            elif status == 200:
                schema = OPS[case_id]["responses"]["200"]["content"]["application/json"]["schema"]
                reply = sample(schema)
                reply.update(isOk=True, code=200)
            else:
                reply = {"isOk": False, "code": status, "message": "Conformance refusal", "errors": ["refused"]}
            options.update(mock=True, reply=reply, status=status)
        result = adapter.call(case, ctx, body, **options)
        if flags.get("missingIdempotency"):
            assert result.get("hasIdempotency") is False, case_id + ": generated header was not removed"
        if case_id != "Stream":
            expected_path = re.sub(r"\{(\w+)\}", lambda m: str(ctx[m[1]]), case["path"])
            assert result.get("verb") == case["method"], case_id + ": SDK HTTP method mismatch"
            if offline:
                assert result.get("path", "").split("?")[0] == expected_path, case_id + ": SDK path mismatch"
        data = assert_reply(case, result, status)
        count += 1
        print(f"PASS {case_id}" + (f" HTTP {status}" if status != 200 else ""))
        return data

    write = chosen[0]["group"] == "write"
    if not offline and chosen[0]["group"] == "partner":
        for case in chosen:
            if case["method"] != "GET" and not fixtures.get(case["id"], {}).get("restore"):
                raise RuntimeError(case["id"] + ": explicit restoration requests required")
    if not offline and write:
        account = call("AccountView")
        require_demo(account)
        automatic = {"AccountTradeMake", "AccountSettings"}
        missing = [c["id"] for c in chosen if c["id"] not in automatic and c["id"] not in fixtures]
        if missing:
            raise RuntimeError("TRADEPLEX_CASE_INPUTS needs body/context/restore for: " + ", ".join(missing))
        for case in chosen:
            fixture = fixtures.get(case["id"], {})
            target = fixture.get("context", {}).get("acno", context["acno"])
            if target != context["acno"]:
                checked = adapter.call(by_id["AccountView"], dict(context, acno=target))
                demo = assert_reply(by_id["AccountView"], checked)
                require_demo(demo)
            if case["id"] in {"AccountMake", "DemoMake"}:
                existing = account["Fleet"]["Account"]
                command = fixture.get("body", {})
                if (
                    not existing.get("Login")
                    or not existing.get("BrokerServerId")
                    or command.get("Login") != existing["Login"]
                    or command.get("BrokerServerId") != existing["BrokerServerId"]
                ):
                    raise RuntimeError("Provisioning may only reuse the verified demo login and broker server")
            if case["id"] == "AccountRemove":
                if target == context["acno"]:
                    raise RuntimeError("Remove requires a separate disposable demo ACNO")
            if case["id"] in {
                "AccountExternalRef",
                "WebhookSet",
                "WebhookVoid",
                "AccountPairSettings",
                "FadvStgEdit",
                "FtrdState",
                "FtrdRetune",
                "FtrdSettings",
                "FtrdPairMode",
                "FtrdPairRules",
                "AccountSymbolsEdit",
                "AccountStrategyApply",
                "PairInstrumentConfirm",
                "StrategyMake",
                "StrategyPatch",
                "AccountPassword",
                "AccountStop",
            }:
                if not fixture.get("restore"):
                    raise RuntimeError(case["id"] + ": explicit restoration requests required")
    # Negative idempotency requests precede lifecycle writes. SDKs auto-generate keys: adapters remove the wire header.
    call(ERRORS["BadApiKey"]["operation"], status=ERRORS["BadApiKey"]["status"], badKey=True)
    if write:
        for case in chosen:
            if requires_idempotency(OPS[case["id"]]):
                schema = (
                    OPS[case["id"]].get("requestBody", {}).get("content", {}).get("application/json", {}).get("schema")
                )
                body = fixtures.get(case["id"], {}).get("body", sample(schema) if schema else None)
                call(case["id"], body, status=ERRORS["MissingIdempotencyKey"]["status"], missingIdempotency=True)
    chosen = sorted(chosen, key=lambda c: c["id"] == "AccountRemove")
    for case in chosen:
        cid = case["id"]
        fixture = fixtures.get(cid, {})
        body = fixture.get("body")
        if offline:
            schema = OPS[cid].get("requestBody", {}).get("content", {}).get("application/json", {}).get("schema")
            body = sample(schema) if schema else None
        if not offline and cid == "AccountTradeMake":
            demo_trade(call, context)
            continue
        if not offline and cid == "AccountSettings":
            old = call("AccountFxs")
            assert isinstance(old.get("EN"), bool), "Settings read lacks EN"
            try:
                call(cid, {"Enabled": not old["EN"]})
            finally:
                call(cid, {"Enabled": old["EN"]})
                assert call("AccountFxs")["EN"] == old["EN"], "Settings restoration failed"
            continue
        try:
            call(cid, body, status=fixture.get("expectedStatus", 200))
        finally:
            if not offline and "restore" in fixture:
                for restore in fixture["restore"]:
                    call(restore["id"], restore.get("body"))
    if write:
        print(
            "SPEC GAP wrong-PIN: API keys bypass PIN; session authentication "
            "and a PIN error status/code are absent from OpenAPI"
        )
    print(f"PASS {count} {'synthetic' if offline else 'live'} invocations; {len(chosen)} operation cases")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--language", choices=["python", "typescript", "dotnet"], default="python")
    parser.add_argument("--group", choices=["read-only", "write", "partner"], default="read-only")
    parser.add_argument("--run", action="store_true")
    parser.add_argument("--offline", action="store_true", help="synthetic transport replies; no network")
    parser.add_argument("--case", action="append", dest="ids", help="operation ID; repeat for a focused scenario")
    parser.add_argument(
        "--ci", action="store_true", help="short read-only subset without history/strategy prerequisites"
    )
    args = parser.parse_args()
    check_inventory()
    chosen = [c for c in CASES if c["group"] == args.group]
    if args.ids:
        assert set(args.ids) <= {c["id"] for c in chosen}, "Unknown operation or incorrect group"
        chosen = [c for c in chosen if c["id"] in args.ids]
    if args.ci:
        assert args.group == "read-only", "CI only permits read-only"
        subset = {
            "AccountList",
            "AccountView",
            "AccountFxs",
            "AccountPairs",
            "AccountOrders",
            "AccountPerformanceWindow",
            "AccountSymbols",
        }
        chosen = [c for c in chosen if c["id"] in subset]
    if not args.run and not args.offline:
        for case in chosen:
            print(f"{case['group']} {case['id']} {case['method']} {case['path']}")
        print(f"DRY RUN: {len(chosen)} cases; no network")
        return
    if args.run and args.offline:
        parser.error("--run and --offline are mutually exclusive")
    if args.run and not all(os.getenv(n) for n in ["TRADEPLEX_BASE_URL", "TRADEPLEX_API_KEY", "TRADEPLEX_DEMO_ACNO"]):
        print("SKIP: set TRADEPLEX_BASE_URL, TRADEPLEX_API_KEY, TRADEPLEX_DEMO_ACNO")
        return
    if args.run and args.group == "write" and os.getenv("TRADEPLEX_ALLOW_DEMO_WRITES") != "1":
        raise RuntimeError("WRITE requires TRADEPLEX_ALLOW_DEMO_WRITES=1")
    adapter = adapter_for(args.language)
    try:
        execute(adapter, chosen, args.offline)
    finally:
        if isinstance(adapter, ProcessAdapter):
            adapter.close()


if __name__ == "__main__":
    main()
