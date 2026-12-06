import { readFileSync } from "node:fs";
import { createHash } from "node:crypto";
import { dirname, resolve } from "node:path";
import { fileURLToPath } from "node:url";

const root = resolve(dirname(fileURLToPath(import.meta.url)), "..");
const manifest = JSON.parse(readFileSync(resolve(root, "core/manifest.json"), "utf8"));
const renames = [
  ["Fin.Copy", "TradePlex"], ["FinClient", "TradePlexClient"], ["finclient", "tradeplexclient"],
  ["FinCopy", "TradePlex"], ["api.fincopy.io", "api.tradeplex.io"], ["namespace Fin", "namespace TradePlex"],
  ["using Fin;", "using TradePlex;"], ["global::Fin.", "global::TradePlex."], ["using static Fin.", "using static TradePlex."],
];
for (const file of manifest.files) {
  const source = readFileSync(resolve(root, "core/finclient", file.source), "utf8").replace(/\r\n/g, "\n");
  if (createHash("sha256").update(source).digest("hex") !== file.sha256) throw new Error(`Vendored source hash changed: ${file.source}`);
  let expected = source;
  for (const [from, to] of renames) expected = expected.replaceAll(from, to);
  let lines = expected.match(/[^\n]*\n|[^\n]+$/g) ?? [];
  for (const patch of [...file.portChanges].reverse()) {
    const old = patch.before.match(/[^\n]*\n|[^\n]+$/g) ?? [];
    if (lines.slice(patch.at, patch.at + old.length).join("") !== patch.before) throw new Error(`Port hunk no longer applies: ${file.target}:${patch.at}`);
    lines.splice(patch.at, old.length, patch.after);
  }
  expected = lines.join("");
  const actual = readFileSync(resolve(root, file.target), "utf8").replace(/\r\n/g, "\n");
  if (actual !== expected) throw new Error(`Core drift: ${file.target}. Update both clients and review the pin/port changes (core/README.md).`);
}
console.log(`${manifest.files.length} core files match FinClient ${manifest.ref} plus the documented port changes.`);
