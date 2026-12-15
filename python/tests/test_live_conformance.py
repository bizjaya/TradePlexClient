"""Live checks run only through the explicit scripts/conformance.py --run entry point."""
import importlib.util
from pathlib import Path

import pytest

CONF_PATH = next(parent / "scripts/conformance.py" for parent in Path(__file__).resolve().parents
                 if (parent / "scripts/conformance.py").exists())


def test_shared_inventory_covers_python_sdk() -> None:
    spec = importlib.util.spec_from_file_location("conformance", CONF_PATH)
    assert spec and spec.loader
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    module.check_inventory()


@pytest.mark.parametrize("account", [None, {}, {"Fleet": None}, {"Fleet": {}},
                                  {"Fleet": {"Account": {"Kind": "Live"}}},
                                  {"Fleet": {"Account": {"Kind": "Unknown"}}}])
def test_write_guard_refuses_unproven_demo(account: object) -> None:
    spec = importlib.util.spec_from_file_location("conformance", CONF_PATH)
    assert spec and spec.loader
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    with pytest.raises(RuntimeError, match="Kind=Demo"):
        module.require_demo(account)
