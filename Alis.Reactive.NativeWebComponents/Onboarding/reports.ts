import { createHash } from "node:crypto";
import { existsSync, mkdirSync, readFileSync, renameSync, unlinkSync, writeFileSync } from "node:fs";
import path from "node:path";
import { object } from "./contract.ts";

type Mode = "write" | "check";

export function reports(mode: Mode, folder: string, entries: ReadonlyMap<string, string>, active: ReadonlySet<string>): void {
  const index = path.join(folder, "index.json");
  const previous = existsSync(index) ? object(JSON.parse(readFileSync(index, "utf8"))) : {};
  const next = new Map<string, string>();
  const digest = (source: string) => createHash("sha256").update(source).digest("hex");
  for (const [name, recorded] of Object.entries(previous)) {
    if (!/^[a-z][a-z0-9-]*$/.test(name) || typeof recorded !== "string" || !/^[a-f0-9]{64}$/.test(recorded)) throw new Error("Invalid coverage receipt: " + name);
    const file = path.join(folder, name + ".tsv");
    if (active.has(name)) { next.set(name, recorded); continue; }
    if (mode === "check" || !existsSync(file) || digest(readFileSync(file, "utf8")) !== recorded) throw new Error("Obsolete or edited coverage report " + file);
    unlinkSync(file);
  }
  if (mode === "write") mkdirSync(folder, { recursive: true });
  for (const [name, source] of entries) {
    const file = path.join(folder, name + ".tsv");
    if (!existsSync(file) || readFileSync(file, "utf8") !== source) {
      if (mode === "check") throw new Error("Coverage drift in " + file);
      writeFileSync(file, source);
    }
    next.set(name, digest(source));
  }
  const content = JSON.stringify(Object.fromEntries([...next].sort(([left], [right]) => left.localeCompare(right, "en"))), null, 2) + "\n";
  if (existsSync(index) && readFileSync(index, "utf8") === content) return;
  if (mode === "check") throw new Error("Coverage receipt drift: " + index);
  const temporary = index + "." + String(process.pid);
  writeFileSync(temporary, content);
  renameSync(temporary, index);
}
