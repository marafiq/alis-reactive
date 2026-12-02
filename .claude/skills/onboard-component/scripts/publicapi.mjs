import { execFileSync } from "node:child_process";
import { readdirSync, readFileSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fusion, sliceFolder } from "./table.mjs";

const slice = process.argv[2];
if (!slice) throw new Error("usage: node publicapi.mjs <Slice>, as FusionRating");
const file = (framework) => path.join(fusion, "PublicAPI", framework, "PublicAPI.Unshipped.txt");
const kept = new Set(readdirSync(sliceFolder(slice)).filter((name) => name.endsWith(".cs") && name !== slice + ".cs").map((name) => name.replace(/(\.Net10|\.Net48)?\.cs$/, "")));
const symbol = /^(static |override |abstract |virtual |const |readonly |~)*Alis\.Reactive\.Fusion\.FusionComponents\.([A-Za-z0-9]+)/;
const owned = { test: (line) => { const type = line.match(symbol)?.[2]; return type !== undefined && type.startsWith(slice) && !kept.has(type); } };
for (const framework of ["net48", "net10.0"]) {
  const lines = readFileSync(file(framework), "utf8").split("\n");
  writeFileSync(file(framework), lines.filter((line) => !owned.test(line)).join("\n"));
}
execFileSync("dotnet", ["format", "analyzers", path.join(fusion, "Alis.Reactive.Fusion.csproj"), "--diagnostics", "RS0016", "--severity", "error", "--no-restore"], { stdio: ["ignore", "inherit", "inherit"] });
const written = readFileSync(file("net48"), "utf8").split("\n");
if (!written.some((line) => owned.test(line))) throw new Error(slice + ": dotnet format wrote no public API line, so the analyzers did not run; restore with dotnet restore Alis.Reactive.slnx --locked-mode and run this again");
const target = readFileSync(file("net10.0"), "utf8").split("\n");
for (const [index, line] of written.entries()) {
  if (!owned.test(line) || target.includes(line)) continue;
  const before = written.slice(0, index).reverse().find((other) => target.includes(other));
  target.splice(before === undefined ? 0 : target.indexOf(before) + 1, 0, line);
}
writeFileSync(file("net10.0"), target.join("\n"));
console.log(slice + ": " + written.filter((line) => owned.test(line)).length + " public API lines on each host");
