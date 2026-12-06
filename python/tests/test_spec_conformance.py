"""All hand-written resource signatures and calls are checked against the committed OpenAPI document."""
from __future__ import annotations

import inspect
import json
import re
from pathlib import Path
from typing import Any

from tradeplexclient.copy import AccountsResource, ChangesResource, FxResource, OrdersResource, WebhooksResource

SPEC_PATH = Path(__file__).resolve().parents[2] / "spec/tradeplex-v1.json"
if not SPEC_PATH.exists():  # The sdist contains its own spec/ at the Python project root.
    SPEC_PATH = Path(__file__).resolve().parents[1] / "spec/tradeplex-v1.json"
SPEC = json.loads(SPEC_PATH.read_text())
OPERATIONS = {
    (verb.upper(), path): op for path, item in SPEC["paths"].items()
    for verb, op in item.items() if verb in {"get", "post", "put", "patch", "delete"}
}


def ref(schema: Any) -> Any:
    value = schema.get("$ref") or schema.get("allOf", [{}])[0].get("$ref")
    return value.rsplit("/", 1)[-1] if value else None


def typename(schema: Any) -> str:
    name = ref(schema)
    if name:
        return str(name)
    if schema["type"] == "array":
        return "[]" + typename(schema["items"])
    return {"boolean": "bool", "string": "str", "integer": "int"}[schema["type"]]


class Recorder:
    seen: Any = None

    def data(self, verb: str, path: str, **kwargs: Any) -> Any:
        self.seen = (verb, "/" + path, kwargs)
        return {}

    page = data

    def stream(self, path: str) -> Any:
        self.seen = ("GET", "/" + path, {})
        return type("Stream", (), {"lines": []})()


def test_every_method_matches_spec_and_every_spec_operation_has_a_method() -> None:
    covered = set()
    recorder = Recorder()
    count = 0
    for cls in [AccountsResource, OrdersResource, FxResource, ChangesResource, WebhooksResource]:
        obj = cls(recorder)  # type: ignore[arg-type]
        for name, fn in inspect.getmembers(cls, inspect.isfunction):
            if name.startswith("_") or name.endswith(("_pages", "_items")) or name in {"read_pages", "read_all"}:
                continue
            signature = inspect.signature(fn)
            args: dict[str, Any] = {}
            for param in signature.parameters.values():
                if param.name == "self":
                    continue
                if param.name == "command":
                    args[param.name] = {}
                elif param.default is inspect.Parameter.empty:
                    args[param.name] = 1 if str(param.annotation) == "int" else "test"
            recorder.seen = None
            result = getattr(obj, name)(**args)
            if inspect.isgenerator(result):
                list(result)
            assert recorder.seen is not None, (cls.__name__, name)
            verb, path, sent = recorder.seen
            matches = [(key, op) for key, op in OPERATIONS.items() if key[0] == verb and
                       re.fullmatch(re.sub(r"\{[^}]+\}", "[^/]+", key[1]), path)]
            exact = [(key, op) for key, op in matches if key[1] == path]
            matches = exact or matches
            assert len(matches) == 1, (name, path, matches)
            key, op = matches[0]
            covered.add(key)
            count += 1
            body = ref(op.get("requestBody", {}).get("content", {}).get("application/json", {}).get("schema", {}))
            command = signature.parameters.get("command")
            actual_body = re.search(r"t\.(\w+)", str(command.annotation)) if command else None
            assert (actual_body.group(1) if actual_body else None) == body, name
            assert ("body" in sent) == bool(body), name
            schema = op["responses"]["200"].get("content", {}).get("application/json", {}).get("schema")
            declared = str(signature.return_annotation).replace("t.", "").replace(" ", "")
            if schema:
                envelope = SPEC["components"]["schemas"][ref(schema)]
                expected = typename(envelope["properties"]["data"])
                actual = re.sub(r"^(?:Page|List)\[(.*)\]$", r"[]\1", declared)
                assert actual == expected, (name, actual, expected)
            else:
                assert declared == "Iterator[StreamEvent]", name
    assert covered == set(OPERATIONS)
    assert count == 80
