"""Opt-in read-only smoke coverage for a TradePlex demo account."""
import os

import pytest

from tradeplexclient import TradePlexClient

LIVE = all(os.getenv(name) for name in ("TRADEPLEX_BASE_URL", "TRADEPLEX_API_KEY", "TRADEPLEX_DEMO_ACNO"))


@pytest.mark.skipif(not LIVE, reason="TradePlex demo secrets are not configured")
def test_read_only_demo_resources_have_typed_shapes() -> None:
    api = TradePlexClient(
        api_key=os.environ["TRADEPLEX_API_KEY"], base_url=os.environ["TRADEPLEX_BASE_URL"]
    )
    acno = int(os.environ["TRADEPLEX_DEMO_ACNO"])
    account = api.copy.account(acno)
    accounts = api.copy.accounts()
    settings = api.copy.settings(acno)
    pairs = api.copy.pairs(acno)
    orders = api.copy.orders(acno)
    history = api.copy.history(acno)
    dca = api.copy.dca_queue(acno)
    assert account is not None
    assert isinstance(accounts.items, list)
    assert settings is not None
    assert isinstance(pairs.items, list)
    assert isinstance(orders.items, list)
    assert isinstance(history.items, list)
    assert isinstance(dca, list)


@pytest.mark.skipif(not LIVE, reason="TradePlex demo secrets are not configured")
def test_write_gate_requires_opt_in_and_demo_account() -> None:
    if os.getenv("TRADEPLEX_ALLOW_DEMO_WRITES") != "1":
        pytest.skip("Writes require TRADEPLEX_ALLOW_DEMO_WRITES=1")
    account = TradePlexClient(
        api_key=os.environ["TRADEPLEX_API_KEY"], base_url=os.environ["TRADEPLEX_BASE_URL"]
    ).copy.account(int(os.environ["TRADEPLEX_DEMO_ACNO"]))
    fleet = account.get("Fleet")
    account_details = fleet.get("Account") if isinstance(fleet, dict) else None
    if not isinstance(account_details, dict) or account_details.get("Kind") != "Demo":
        pytest.fail("Refusing writes: account read did not report Kind=Demo")
    pytest.skip("Write guard verified; mutations are not sent by this guard-only test")
