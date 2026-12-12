import { readFileSync, writeFileSync } from "node:fs";
import { execFileSync } from "node:child_process";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { sharedEnums } from "./shared-enums.mjs";

const root = resolve(dirname(fileURLToPath(import.meta.url)), "..");
const output = resolve(root, "typescript/src/generated/schema.d.ts");
execFileSync(process.execPath, [resolve(root, "typescript/node_modules/openapi-typescript/bin/cli.js"),
  resolve(process.argv[2] ?? resolve(root, "spec/tradeplex-v1.json")), "--output", output], { stdio: "inherit" });
let text = readFileSync(output, "utf8");
for (const name of sharedEnums) {
  const pattern = new RegExp(`^(        ${name}: )[^;]+;`, "gm");
  const matches = [...text.matchAll(pattern)];
  if (matches.length !== 1) throw new Error(`Expected one generated ${name}, found ${matches.length}.`);
  text = text.replace(pattern, `$1${name};`);
}
text = `import type { ${sharedEnums.join(", ")} } from "../trading-enums.js";\n\n` + text;
writeFileSync(output, text);
