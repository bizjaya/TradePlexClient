import { readFileSync } from "node:fs";
import { createInterface } from "node:readline";
import { createRequire } from "node:module";
import type tsTypes from "typescript";
import * as resources from "../src/resources.js";
import { TradePlexClient } from "../src/client.js";

// Discover each public method by capturing its SDK request, just as spec-conformance.test.ts does.
const root = process.env.TRADEPLEX_REPO ?? process.cwd();
const ts: typeof tsTypes = createRequire(`${root}/typescript/package.json`)("typescript");
const cases = JSON.parse(readFileSync(`${root}/scripts/conformance-cases.json`, "utf8").replace(/^\uFEFF/, ""));
const source = ts.createSourceFile("resources.ts", readFileSync(`${root}/typescript/src/resources.ts`, "utf8"), ts.ScriptTarget.Latest, true);
const inventory = new Map<string, { resource: string; method: string; parameters: tsTypes.NodeArray<tsTypes.ParameterDeclaration> }>();
for (const cls of source.statements.filter(ts.isClassDeclaration)) {
  if (!cls.name || !(cls.name.text in resources)) continue;
  for (const method of cls.members.filter(ts.isMethodDeclaration)) {
    if (!method.body || method.modifiers?.some(m => m.kind === ts.SyntaxKind.PrivateKeyword)) continue;
    const name = method.name.getText(source);
    if (["readPages", "readAll"].includes(name)) continue;
    let seen: { verb: string; path: string } | undefined;
    const record = (verb: string, path: string) => { seen = { verb, path: "/" + path.split("?")[0] }; return {}; };
    const http = { request: record, requestPage: record, requestEvents: (path: string) => record("GET", path) };
    const args = method.parameters.map(p => {
      const n = p.name.getText(source), type = p.type?.getText(source);
      if (["command", "commandOrOptions"].includes(n)) return {};
      if (p.initializer || p.questionToken) return undefined;
      return type === "number" ? 1 : type === "string" ? "test" : {};
    });
    const instance = new (resources as any)[cls.name.text](http);
    await instance[name](...args);
    const matches = cases.filter((c: any) => c.method === seen!.verb && new RegExp("^" + c.path.replace(/\{[^}]+\}/g, "[^/]+") + "$").test(seen!.path));
    const exact = matches.filter((c: any) => c.path === seen!.path);
    const found = exact.length ? exact : matches;
    if (found.length !== 1) throw new Error(`Cannot map ${name}`);
    inventory.set(found[0].id, { resource: cls.name.text.replace("Resource", "").toLowerCase(), method: name, parameters: method.parameters });
  }
}
if (inventory.size !== 82) throw new Error("Native inventory must cover all 82 operations");
for await (const line of createInterface({ input: process.stdin })) {
  const out: Record<string, unknown> = {};
  try {
    const input = JSON.parse(line), item = inventory.get(input.case.id)!;
    const controller = new AbortController();
    const timer = setTimeout(() => controller.abort(), 30000);
    try {
      const api = new TradePlexClient({
        apiKey: input.badKey ? "invalid-conformance-key" : process.env.TRADEPLEX_API_KEY ?? "offline",
        baseUrl: input.mock ? "https://offline.invalid" : process.env.TRADEPLEX_BASE_URL,
        maxRetries: 0,
        fetch: async (url, init) => {
          if (input.missingIdempotency) {
            const headers = new Headers(init?.headers); headers.delete("Idempotency-Key");
            init = { ...init, headers };
          }
          out.hasIdempotency = new Headers(init?.headers).has("Idempotency-Key");
          out.verb = init?.method ?? "GET"; out.path = new URL(String(url)).pathname;
          const stream = input.case.id === "Stream";
          const response = input.mock ? new Response(stream ? "event: ready\ndata: {}\n\n" : JSON.stringify(input.reply), { status: input.status ?? 200, headers: { "Content-Type": stream ? "text/event-stream" : "application/json" } }) : await fetch(url, { ...init, redirect: "error" });
          out.status = response.status;
          if (stream) out.stream = true;
          else out.reply = await response.clone().json();
          return response;
        },
      });
      const args = item.parameters.map(p => {
        const name = p.name.getText(source);
        if (["command", "commandOrOptions"].includes(name)) return input.body ?? {};
        if (name === "options") return { signal: controller.signal, idempotencyKey: input.missingIdempotency ? undefined : crypto.randomUUID() };
        if (name in input.context) return input.context[name];
        return undefined;
      });
      const obj = (api.copy as any)[item.resource];
      try {
        const value = await obj[item.method](...args);
        if (value?.[Symbol.asyncIterator]) {
          let consumed = false;
          for await (const event of value) { if (!event.event || typeof event.data !== "string") throw new Error("Invalid SSE event"); consumed = true; break; }
          if (!consumed) throw new Error("No SSE event received");
        }
        out.sdkOk = true;
      } catch (error: any) {
        out.sdkOk = false; out.sdkStatus = error.statusCode; out.sdkCode = error.code; out.sdkErrors = error.errors;
        if (!out.status) out.fatal = true;
      }
    } finally { clearTimeout(timer); }
  } catch { out.fatal = true; }
  process.stdout.write(JSON.stringify(out) + "\n");
}
