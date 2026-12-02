import { createHash } from "node:crypto";
import { existsSync, lstatSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, renameSync, rmdirSync, rmSync, unlinkSync, writeFileSync } from "node:fs";
import path from "node:path";
import { object } from "./contract.ts";

const receipt = "generated.json";
type Mode = "write" | "check";

function digest(text: string): string {
  return createHash("sha256").update(text).digest("hex");
}

function ownedFiles(folder: string): ReadonlyMap<string, string> {
  const file = path.join(folder, receipt);
  if (!existsSync(file)) return new Map();
  const entries = Object.entries(object(JSON.parse(readFileSync(file, "utf8"))));
  const owned = new Map<string, string>();
  for (const [name, hash] of entries) {
    if (!/^[A-Za-z][A-Za-z0-9.]*\.cs$/.test(name) || typeof hash !== "string" || !/^[0-9a-f]{64}$/.test(hash)) {
      throw new Error("Invalid output receipt in " + folder);
    }
    owned.set(name, hash);
  }
  return owned;
}

function layout(folder: string): readonly string[] {
  const parent = path.dirname(folder);
  if (existsSync(parent) && !lstatSync(parent).isDirectory()) throw new Error("Expected a component directory at " + parent);
  if (!existsSync(folder)) return [];
  if (!lstatSync(folder).isDirectory()) throw new Error("Expected a generated directory at " + folder);
  return readdirSync(folder, { withFileTypes: true }).map(entry => {
    if (!entry.isFile()) throw new Error("Unexpected entry in " + folder + ": " + entry.name);
    return entry.name;
  }).sort();
}

export function writeOrCheck(mode: Mode, folder: string, outputs: ReadonlyMap<string, string>): void {
  const files = layout(folder);
  const owned = ownedFiles(folder);
  const obsolete = files.filter(name => name !== receipt && !outputs.has(name));
  for (const name of obsolete) {
    const hash = owned.get(name);
    if (hash === undefined || digest(readFileSync(path.join(folder, name), "utf8")) !== hash) {
      throw new Error("Refusing to remove unowned or edited file " + path.join(folder, name));
    }
  }
  const expected = new Map(outputs);
  if (expected.size > 0) {
    const hashes = Object.fromEntries([...outputs].map(([name, source]) => [name, digest(source)]));
    expected.set(receipt, JSON.stringify(hashes, null, 2) + "\n");
  }
  const changed = [...expected].filter(([file, source]) => !files.includes(file) || readFileSync(path.join(folder, file), "utf8") !== source);
  if (mode === "check") {
    if (changed.length > 0 || obsolete.length > 0 || (outputs.size === 0 && files.includes(receipt))) {
      throw new Error("Generated source drift in " + folder + ": " + [...obsolete, ...changed.map(([file]) => file)].join(", "));
    }
    return;
  }
  if (outputs.size === 0) {
    if (!files.includes(receipt)) throw new Error("Unrecognized generated directory " + folder);
    for (const name of obsolete) unlinkSync(path.join(folder, name));
    unlinkSync(path.join(folder, receipt));
    rmdirSync(folder);
    return;
  }
  if (changed.length === 0 && obsolete.length === 0) return;
  mkdirSync(folder, { recursive: true });
  const staging = mkdtempSync(path.join(path.dirname(folder), ".onboarding-"));
  try {
    for (const [file, source] of changed) writeFileSync(path.join(staging, file), source);
    for (const [file] of changed) {
      if (file !== receipt) renameSync(path.join(staging, file), path.join(folder, file));
    }
    for (const file of obsolete) unlinkSync(path.join(folder, file));
    if (existsSync(path.join(staging, receipt))) renameSync(path.join(staging, receipt), path.join(folder, receipt));
  } finally {
    rmSync(staging, { recursive: true, force: true });
  }
}

export function retireMissingRecipes(mode: Mode, components: string, active: ReadonlySet<string>): void {
  if (!existsSync(components)) return;
  for (const slice of readdirSync(components, { withFileTypes: true })) {
    if (!slice.isDirectory() || active.has(slice.name)) continue;
    const folder = path.join(components, slice.name, "Generated");
    if (existsSync(folder)) writeOrCheck(mode, folder, new Map());
  }
}
