import { describe, expect, it } from "vitest";
import { TradePlexClient } from "../src/client.js";

const enabled = Boolean(process.env.TRADEPLEX_BASE_URL && process.env.TRADEPLEX_API_KEY && process.env.TRADEPLEX_DEMO_ACNO);
describe("TradePlex live read-only conformance", () => {
  it.skipIf(!enabled)("reads typed account, FXS and market resources", async () => {
    const api = new TradePlexClient({ apiKey: process.env.TRADEPLEX_API_KEY!, baseUrl: process.env.TRADEPLEX_BASE_URL! });
    const acno = Number(process.env.TRADEPLEX_DEMO_ACNO);
    const account = await api.copy.accounts.get(acno);
    const accounts = await api.copy.accounts.list({ PageNo: 1, PageSize: 10 });
    const settings = await api.copy.accounts.getSettings(acno);
    const pairs = await api.copy.accounts.pairs(acno, { PageNo: 1, PageSize: 10 });
    const orders = await api.copy.accounts.orders(acno, { PageNo: 1, PageSize: 10 });
    const history = await api.copy.accounts.history(acno, { PageNo: 1, PageSize: 10 });
    const dca = await api.copy.accounts.dcaQueue(acno);
    expect(account).toBeDefined(); expect(accounts.items).toBeInstanceOf(Array); expect(settings).toBeDefined();
    expect(pairs.items).toBeInstanceOf(Array); expect(orders.items).toBeInstanceOf(Array); expect(history.items).toBeInstanceOf(Array); expect(dca).toBeInstanceOf(Array);
  });
});

describe("TradePlex write guard", () => {
  it.skipIf(!enabled)("requires explicit opt-in and a demo account before writing", async () => {
    if (process.env.TRADEPLEX_ALLOW_DEMO_WRITES !== "1") throw new Error("Writes require TRADEPLEX_ALLOW_DEMO_WRITES=1");
    const api = new TradePlexClient({ apiKey: process.env.TRADEPLEX_API_KEY!, baseUrl: process.env.TRADEPLEX_BASE_URL! });
    const account = await api.copy.accounts.get(Number(process.env.TRADEPLEX_DEMO_ACNO));
    if (account.Fleet?.Account?.Kind !== "Demo") throw new Error("Refusing writes: account read did not report Kind=Demo");
    throw new Error("No mutation is sent by this guard-only test; write scenarios require controlled order fixtures.");
  });
});
