"""Live checks run only through the explicit scripts/conformance.py --run entry point."""
import importlib.util
from pathlib import Path

import pytest


def test_shared_inventory_covers_python_sdk() -> None:
    path = Path(__file__).resolve().parents[2] / "scripts/conformance.py"
    spec = importlib.util.spec_from_file_location("conformance", path)
    assert spec and spec.loader
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    module.check_inventory()


@pytest.mark.parametrize("account", [None, {}, {"Fleet": None}, {"Fleet": {}},
                                  {"Fleet": {"Account": {"Kind": "Live"}}},
                                  {"Fleet": {"Account": {"Kind": "Unknown"}}}])
def test_write_guard_refuses_unproven_demo(account: object) -> None:
    path = Path(__file__).resolve().parents[2] / "scripts/conformance.py"
    spec = importlib.util.spec_from_file_location("conformance", path)
    assert spec and spec.loader
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    with pytest.raises(RuntimeError, match="Kind=Demo"):
        module.require_demo(account)
