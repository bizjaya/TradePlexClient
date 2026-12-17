import { it, expect } from "vitest";
import { readFileSync } from "node:fs";
// npm test never makes live calls, even when a developer has credentials in the environment.
it("shared live inventory contains all 82 operations with separate read/write groups", () => {
  const cases = JSON.parse(readFileSync(new URL("../../scripts/conformance-cases.json", import.meta.url), "utf8").replace(/^\uFEFF/, ""));
  expect(cases).toHaveLength(82);
  expect(new Set(cases.map((c: any) => c.id)).size).toBe(82);
  for (const c of cases) expect(c.group).toBe(c.method === "GET" ? "read-only" : "write");
});
