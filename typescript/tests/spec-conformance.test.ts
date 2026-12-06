import { readFileSync } from "node:fs";
import ts from "typescript";
import { expect, it } from "vitest";
import * as resources from "../src/resources.js";

const spec = JSON.parse(readFileSync(new URL("../../spec/tradeplex-v1.json", import.meta.url), "utf8"));
const source = ts.createSourceFile("resources.ts", readFileSync(new URL("../src/resources.ts", import.meta.url), "utf8"), ts.ScriptTarget.Latest, true);
const operations = Object.entries(spec.paths).flatMap(([path, item]: [string, any]) =>
  Object.entries(item).filter(([verb]) => /^(get|post|patch|put|delete)$/.test(verb)).map(([verb, op]) => ({ path, verb: verb.toUpperCase(), op: op as any })));
const covered = new Set<string>();
const ref = (s: any): string | undefined => (s?.$ref ?? s?.allOf?.[0]?.$ref)?.split("/").pop();

for (const cls of source.statements.filter(ts.isClassDeclaration)) {
  const name = cls.name!.text;
  if (!(name in resources)) continue;
  for (const member of cls.members.filter(ts.isMethodDeclaration)) {
    if (!member.body) continue;
    if (member.modifiers?.some(m => m.kind === ts.SyntaxKind.PrivateKeyword)) continue;
    const method = member.name.getText(source);
    if (["readPages", "readAll"].includes(method)) continue;
    it(`${name}.${method} matches the spec method, path, body and reply`, async () => {
      let seen: { verb: string; path: string; body: unknown } | undefined;
      const record = (verb: string, path: string, body?: unknown) => { seen = { verb, path: path.split("?")[0]!, body }; return {}; };
      const http = {
        request: record,
        requestPage: (verb: string, path: string) => record(verb, path),
        requestEvents: (path: string) => record("GET", path),
      };
      const args = member.parameters.map(p => {
        const n = p.name.getText(source), type = p.type?.getText(source) ?? "";
        if (n === "command" || n === "commandOrOptions") return { TrPin: "test" };
        if (p.initializer || p.questionToken) return undefined;
        if (type === "number") return 1;
        if (type === "string") return "test";
        if (type === "boolean") return false;
        return {};
      });
      const instance = new (resources as any)[name](http);
      await instance[method](...args);
      expect(seen, `${name}.${method} sent no operation`).toBeDefined();
      const matches = operations.filter(o => o.verb === seen!.verb && new RegExp("^" + o.path.replace(/\{[^}]+\}/g, "[^/]+") + "$").test("/" + seen!.path));
      const exact = matches.filter(o => o.path === "/" + seen!.path);
      const candidates = exact.length ? exact : matches;
      expect(candidates).toHaveLength(1);
      const { path, verb, op } = candidates[0]!;
      covered.add(`${verb} ${path}`);
      const expectedBody = ref(op.requestBody?.content?.["application/json"]?.schema);
      const command = member.parameters.find(p => ["command", "commandOrOptions"].includes(p.name.getText(source)));
      const actualBody = command?.type?.getText(source).match(/CopyDto<"([^"]+)">/)?.[1];
      expect(actualBody).toBe(expectedBody);
      expect(seen!.body !== undefined).toBe(Boolean(expectedBody));
      const response = op.responses["200"]?.content?.["application/json"]?.schema;
      const declared = member.type!.getText(source);
      if (!response) expect(declared).toContain("FinStreamEvent");
      else if (declared.includes("FinPage<")) {
        const envelope = spec.components.schemas[ref(response)!];
        expect(ref(envelope.properties.data.items)).toBe(declared.match(/CopyDto<"([^"]+)">/)?.[1]);
        expect(envelope.properties.paging).toBeDefined();
      } else expect(declared.match(/D<"([^"]+)">/)?.[1]).toBe(ref(response));
    });
  }
}
it("every spec operation has a hand-written method", () => {
  expect([...covered].sort()).toEqual(operations.map(o => `${o.verb} ${o.path}`).sort());
});
