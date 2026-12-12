import { readFileSync } from "node:fs";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { sharedEnums } from "./shared-enums.mjs";

const root = resolve(dirname(fileURLToPath(import.meta.url)), "..");
const read = path => readFileSync(resolve(root, path), "utf8");
const schemas = JSON.parse(read(process.argv[2] ?? "spec/tradeplex-v1.json")).components.schemas;
const cs = read("dotnet/src/TradePlexClient/TradingEnums.cs");
const ts = read("typescript/src/trading-enums.ts");
const py = read("python/tradeplexclient/trading_enums.py");
function check(name, language, pairs, expected) {
  if (JSON.stringify(pairs) !== JSON.stringify(expected))
    throw new Error(`${name}: ${language} differs from the spec (names, order or fixed values).`);
}
for (const name of sharedEnums) {
  const schema = schemas[name];
  if (!schema || schema.type !== "string" || !Array.isArray(schema["x-enum-values"]) ||
      schema.enum.length !== schema["x-enum-values"].length ||
      !schema["x-enum-values"].every(Number.isInteger))
    throw new Error(`${name}: spec must include string enum keys and explicit integer x-enum-values.`);
  const expected = schema.enum.map((key, i) => [key, schema["x-enum-values"][i]]);
  const body = (source, pattern) => {
    const match = source.match(pattern);
    if (!match) throw new Error(`${name}: hand-kept declaration missing.`);
    return match[1];
  };
  const csBody = body(cs, new RegExp(`public enum ${name}(?: : \\w+)?\\s*\\{([^}]+)\\}`));
  check(name, "C#", [...csBody.matchAll(/(\w+)\s*=\s*(\d+)/g)].map(m => [m[1], +m[2]]), expected);
  const tsBody = body(ts, new RegExp(`export const ${name} = \\{([^}]+)\\} as const`));
  check(name, "TypeScript wire keys", [...tsBody.matchAll(/(\w+): "(\w+)"/g)].map(m => [m[1], m[2]]), schema.enum.map(k => [k, k]));
  const tsValues = body(ts.slice(ts.indexOf("export const TradingEnumValues")), new RegExp(`${name}: \\{([^}]+)\\}`));
  check(name, "TypeScript numbers", [...tsValues.matchAll(/(\w+): (\d+)/g)].map(m => [m[1], +m[2]]), expected);
  const pyBody = body(py + "\nclass ", new RegExp(`class ${name}\\(_TradingEnum\\):([\\s\\S]*?)(?=\\nclass )`));
  const pyPairs = [...pyBody.matchAll(/(\w+) = \("(\w+)", (\d+)\)/g)];
  check(name, "Python wire keys", pyPairs.map(m => [m[1], m[2]]), schema.enum.map(k => [k, k]));
  check(name, "Python numbers", pyPairs.map(m => [m[1], +m[3]]), expected);
}
console.log("All five shared enums match the spec in C#, TypeScript and Python (wire keys and fixed numbers).");
