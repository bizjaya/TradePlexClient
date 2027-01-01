import { it, expect } from "vitest";
import { readFileSync } from "node:fs";
// npm test never makes live calls, even when a developer has credentials in the environment.
it("shared live inventory contains all 89 operations with separate read/write/partner groups", () => {
  const cases = JSON.parse(readFileSync(new URL("../../scripts/conformance-cases.json", import.meta.url), "utf8").replace(/^\uFEFF/, ""));
  const spec = JSON.parse(readFileSync(new URL("../../spec/tradeplex-v1.json", import.meta.url), "utf8"));
  // Partner routes (x-partner-only) need a key an admin granted partner pool reading, so they are a group of their own.
  const partner = new Set(Object.values(spec.paths).flatMap((item: any) => Object.values(item)).filter((op: any) => op?.["x-partner-only"]).map((op: any) => op.operationId));
  expect(cases).toHaveLength(89);
  expect(new Set(cases.map((c: any) => c.id)).size).toBe(89);
  expect([...partner].sort()).toEqual(["ReadingView", "ReadingWatchEdit", "ReadingWatchList"]);
  for (const c of cases) expect(c.group).toBe(partner.has(c.id) ? "partner" : c.method === "GET" ? "read-only" : "write");
});
