import { createHmac } from "node:crypto";
import { describe, expect, it, vi } from "vitest";
import { FinApiError, TradePlexClient } from "../src/index.js";
import { FinWebhook } from "../src/webhook.js";

function json(data: unknown, status = 200, extra: Record<string, string> = {}): Response {
  return new Response(JSON.stringify({ data, code: status, isOk: status >= 200 && status < 300, message: null, errors: null, chksum: null }), {
    status,
    headers: { "Content-Type": "application/json", ...extra },
  });
}

describe("TradePlexClient", () => {
  it("uses the broker search query parameter expected by the API", async () => {
    let requested = "";
    const fetch = vi.fn<typeof globalThis.fetch>(async input => {
      requested = String(input);
      return json([]);
    });
    const client = new TradePlexClient({ apiKey: "example-key", fetch });

    await client.copy.fx.brokers("MetaTrader 5", "MT5", true);

    const search = new URL(requested).searchParams;
    expect(search.get("query")).toBe("MetaTrader 5");
    expect(search.get("Q")).toBeNull();
    expect(search.get("Platform")).toBe("MT5");
    expect(search.get("DemosOnly")).toBe("true");
  });

  it("sends the API key and preserves PascalCase payload fields", async () => {
    const fetch = vi.fn<typeof globalThis.fetch>(async (_input, init) => {
      const headers = new Headers(init?.headers);
      expect(headers.get("X-Api-Key")).toBe("example-key");
      return json([{ Fleet: { Account: { ACNO: 52014125, Login: "52014125" } }, State: { ACNO: 52014125, Snapshot: { Balance: 100.5 } } }]);
    });
    const client = new TradePlexClient({ apiKey: "example-key", fetch });
    const accounts = await client.copy.accounts.list();

    expect(accounts.items[0]?.Fleet?.Account?.Login).toBe("52014125");
    expect(accounts.items[0]?.State?.ACNO).toBe(52014125);
    expect(accounts.items[0]?.State?.Snapshot?.Balance).toBe(100.5);
  });

  it("keeps the same Idempotency-Key and PascalCase body across a retry", async () => {
    const requests: RequestInit[] = [];
    const urls: string[] = [];
    const delays: number[] = [];
    const fetch = vi.fn<typeof globalThis.fetch>(async (input, init) => {
      urls.push(String(input));
      requests.push(init ?? {});
      return requests.length === 1
        ? new Response("{}", { status: 503, headers: { "Retry-After": "2" } })
        : json({ queued: true });
    });
    const client = new TradePlexClient({ apiKey: "example-key", fetch, retryDelay: async ms => { delays.push(ms); }, random: () => 0.5 });

    await client.copy.orders.make(52014125, { SYM: "EURUSD", ACT: "NEW", OTY: "OP_BUY", LOT: 0.05 }, { idempotencyKey: "stable-write" });

    expect(requests).toHaveLength(2);
    expect(new Headers(requests[0]?.headers).get("Idempotency-Key")).toBe("stable-write");
    expect(new Headers(requests[1]?.headers).get("Idempotency-Key")).toBe("stable-write");
    expect(new URL(urls[1]!).pathname).toBe("/v1/fxs/accounts/52014125/trade");
    expect(JSON.parse(String(requests[1]?.body))).toEqual({ SYM: "EURUSD", ACT: "NEW", OTY: "OP_BUY", LOT: 0.05 });
    expect(delays).toEqual([2000]);
  });

  it("adds a key to writes when the caller does not supply one", async () => {
    let idempotencyKey: string | null = null;
    const fetch = vi.fn<typeof globalThis.fetch>(async (_input, init) => {
      idempotencyKey = new Headers(init?.headers).get("Idempotency-Key");
      return json({ queued: true });
    });
    const client = new TradePlexClient({ apiKey: "example-key", fetch });

    await client.copy.accounts.start(52014125);
    expect(idempotencyKey).toMatch(/^[0-9a-f-]{36}$/i);
  });

  it("maps API error envelopes to FinApiError", async () => {
    const fetch = vi.fn<typeof globalThis.fetch>(async () => new Response(JSON.stringify({
      data: null, code: 403, isOk: false, message: "Trade permission is required.", errors: ["Trade"], chksum: null,
    }), { status: 403 }));
    const client = new TradePlexClient({ apiKey: "example-key", fetch, maxRetries: 0 });

    await expect(client.copy.accounts.list()).rejects.toMatchObject({
      name: "FinApiError", statusCode: 403, code: 403, message: "Trade permission is required.", errors: ["Trade"],
    });
    await expect(client.copy.accounts.list()).rejects.toBeInstanceOf(FinApiError);
  });

  it("keeps DtoFxsSlCheck data from a 409 so the caller can confirm the same save", async () => {
    const pairs = [{ PRNO: 7, SYM: "EURUSD", Sides: [{ Side: "BUY", Trades: 2 }] }];
    const sent: unknown[] = [];
    const fetch = vi.fn<typeof globalThis.fetch>(async (_input, init) => {
      sent.push(init?.body ? JSON.parse(String(init.body)) : undefined);
      if (sent.length > 1) return json({});
      return new Response(JSON.stringify({ data: { Pairs: pairs }, code: 409, isOk: false,
        message: "Confirm closing trades.", errors: [] }), { status: 409 });
    });
    const client = new TradePlexClient({ apiKey: "test", fetch });
    const command: { ConfirmClose: boolean; TrPin?: string; PairChoices: { PRNO: number; Side: string; Unticked: string[]; Ticked: string[] }[] } = {
      ConfirmClose: false, PairChoices: [{ PRNO: 7, Side: "BUY", Unticked: ["TPP"], Ticked: ["SLP"] }],
    };

    await expect(client.copy.accounts.patchSettings(41, command)).rejects.toMatchObject({
      statusCode: 409, data: { Pairs: pairs },
    });
    command.ConfirmClose = true;
    command.TrPin = "1234";
    await client.copy.accounts.patchSettings(41, command);
    expect(sent[1]).toMatchObject({ ConfirmClose: true, TrPin: "1234", PairChoices: command.PairChoices });
  });

  it("retries 429 using Retry-After", async () => {
    let calls = 0;
    const delays: number[] = [];
    const fetch = vi.fn<typeof globalThis.fetch>(async () => ++calls === 1
      ? new Response("{}", { status: 429, headers: { "Retry-After": "1" } })
      : json([]));
    const client = new TradePlexClient({ apiKey: "example-key", fetch, retryDelay: async ms => { delays.push(ms); } });

    await client.copy.accounts.list();
    expect(calls).toBe(2);
    expect(delays).toEqual([1000]);
  });

  it("returns page rows and paging metadata", async () => {
    let requested = "";
    const fetch = vi.fn<typeof globalThis.fetch>(async input => {
      requested = String(input);
      return new Response(JSON.stringify({
        data: [{ PRNO: 9, SYM: "EURUSD" }], paging: { pageNo: 2, pageSize: 1, pageCount: 4, resCount: 4 },
        code: 200, isOk: true, message: null, errors: null, chksum: null,
      }), { status: 200 });
    });
    const client = new TradePlexClient({ apiKey: "example-key", fetch });

    const page = await client.copy.accounts.pairs(52014125, { PageNo: 2, PageSize: 1, Search: "EUR USD" });
    expect(new URL(requested).searchParams.get("PageNo")).toBe("2");
    expect(new URL(requested).searchParams.get("search")).toBe("EUR USD");
    expect(page.items[0]?.PRNO).toBe(9);
    expect(page.paging?.resCount).toBe(4);
  });

  it("uses the member session with a caller-supplied fetch", async () => {
    let requestInit: RequestInit | undefined;
    const fetch = vi.fn<typeof globalThis.fetch>(async (_input, init) => { requestInit = init; return json({ State: { ACNO: 52014125 } }); });
    const client = new TradePlexClient({ fetch });
    await client.copy.accounts.get(52014125);

    expect(new Headers(requestInit?.headers).has("X-Api-Key")).toBe(false);
    expect(requestInit?.credentials).toBe("include");
  });

  it("follows change-feed cursors until More is false", async () => {
    const urls: string[] = [];
    const fetch = vi.fn<typeof globalThis.fetch>(async input => {
      const url = String(input);
      urls.push(url);
      const cursor = new URL(url).searchParams.get("cursor");
      return cursor === null
        ? json({ Changes: [{ Entity: "Account", ACNO: 1 }], Cursor: "next/1", More: true })
        : json({ Changes: [{ Entity: "Order", OID: 22 }], Cursor: "next/2", More: false });
    });
    const client = new TradePlexClient({ apiKey: "example-key", fetch });
    const changes = [];
    for await (const change of client.copy.changes.readAll()) changes.push(change);

    expect(changes.map(x => x.Entity)).toEqual(["Account", "Order"]);
    expect(new URL(urls[1]!).searchParams.get("cursor")).toBe("next/1");
  });
});

describe("partner pool reading", () => {
  it("reads one symbol's pooled reading by its SYM6 name", async () => {
    const urls: string[] = [];
    const fetch = vi.fn<typeof globalThis.fetch>(async input => {
      urls.push(String(input));
      return json({ Status: "Fresh", Reading: { SYM6: "XAUUSD", Bull: 62, Bear: 25, None: 13, Fresh: true }, ValidUntil: "2026-12-29T10:00:00Z" });
    });
    const client = new TradePlexClient({ apiKey: "example-key", fetch });

    const view = await client.copy.fx.readingView(" xauusd ");

    expect(urls).toEqual(["https://api.tradeplex.io/v1/fxs/readings/view?SYM6=XAUUSD"]);
    expect(view.Status).toBe("Fresh");
    expect(view.Reading?.Bull).toBe(62);
    expect(view.ValidUntil).toBe("2026-12-29T10:00:00Z");
    expect(() => client.copy.fx.readingView(" ")).toThrow(TypeError);
    expect(fetch).toHaveBeenCalledTimes(1);
  });

  it("says why there is no reading", async () => {
    const fetch = vi.fn<typeof globalThis.fetch>(async () => json({ Status: "Missing", Reading: null, ValidUntil: null }));
    const client = new TradePlexClient({ apiKey: "example-key", fetch });

    const view = await client.copy.fx.readingView("EURUSD");

    expect(view.Status).toBe("Missing");
    expect(view.Reading).toBeNull();
    expect(view.ValidUntil).toBeNull();
  });

  it("reads the watch list and replaces it with an idempotency key", async () => {
    const calls: { method: string; url: string; key: string | null; body: unknown }[] = [];
    const fetch = vi.fn<typeof globalThis.fetch>(async (input, init) => {
      calls.push({ method: init?.method ?? "GET", url: String(input), key: new Headers(init?.headers).get("Idempotency-Key"), body: init?.body });
      return json({ Symbols: ["XAUUSD", "EURUSD"], Cap: 50 });
    });
    const client = new TradePlexClient({ apiKey: "example-key", fetch });

    const watch = await client.copy.fx.watchList();
    await client.copy.fx.watchEdit({ Symbols: ["XAUUSD", "EURUSD"] }, { idempotencyKey: "watch-once" });

    expect(watch.Symbols).toEqual(["XAUUSD", "EURUSD"]);
    expect(watch.Cap).toBe(50);
    expect(calls.map(c => `${c.method} ${c.url}`)).toEqual([
      "GET https://api.tradeplex.io/v1/fxs/readings/watch",
      "PUT https://api.tradeplex.io/v1/fxs/readings/watch",
    ]);
    expect(calls[1]?.key).toBe("watch-once");
    expect(JSON.parse(String(calls[1]?.body))).toEqual({ Symbols: ["XAUUSD", "EURUSD"] });
  });
});

describe("FinWebhook", () => {
  it("accepts a valid signature and refuses a changed body", () => {
    const timestamp = "1792430400";
    vi.useFakeTimers();
    vi.setSystemTime(new Date(Number(timestamp) * 1000));
    const body = "{\"Order\":{\"OID\":42}}";
    const signature = createHmac("sha256", "webhook-secret").update(`${timestamp}.${body}`).digest("hex");
    try {
      expect(FinWebhook.verify("webhook-secret", timestamp, body, `sha256=${signature}`)).toBe(true);
      expect(FinWebhook.verify("webhook-secret", timestamp, `${body} `, signature)).toBe(false);
    } finally {
      vi.useRealTimers();
    }
  });

  it("refuses a signature older than five minutes", () => {
    const now = 1_792_430_400;
    vi.useFakeTimers();
    vi.setSystemTime(new Date(now * 1000));
    const timestamp = String(now - 301);
    const body = "{}";
    const signature = createHmac("sha256", "webhook-secret").update(`${timestamp}.${body}`).digest("hex");
    try {
      expect(FinWebhook.verify("webhook-secret", timestamp, body, signature)).toBe(false);
    } finally {
      vi.useRealTimers();
    }
  });
});
