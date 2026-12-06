import assert from "node:assert/strict";
import { existsSync, readdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import { pathToFileURL } from "node:url";
import { contractTable } from "./contract.ts";
import { coverage, declaration } from "./emit.ts";
import { scriptEnding, sliceOf, type SliceFacts } from "./facts.ts";
import { generate } from "./generate.ts";
import type { SliceModel } from "./ir.ts";
import { identifier } from "./names.ts";
import { pinnedEj2 } from "./onboard.ts";
import { readRecord } from "./record.ts";
import { components } from "./repository.ts";

const model = contractTable();
const pinned = pinnedEj2();
const folders = readdirSync(components, { withFileTypes: true })
  .filter((entry) => entry.isDirectory())
  .map((entry) => entry.name)
  .sort();

const scripted = folders.filter((name) => existsSync(path.join(components, name, name + scriptEnding)));

async function modelOf(folder: string): Promise<SliceModel> {
  const script = path.join(components, folder, folder + scriptEnding);
  const loaded: unknown = await import(pathToFileURL(script).href);
  const slice = sliceOf(script, (loaded as { readonly default: SliceFacts }).default);
  if (slice.kind === "refused") assert.fail(slice.reason);
  return generate(model, slice.config, readRecord(readFileSync(path.join(slice.folder, slice.name + ".probe.tsv"), "utf8"), pinned));
}

for (const folder of scripted) {
  test(folder + " is what the generator writes from its record", async () => {
    const result = await modelOf(folder);
    assert.equal(declaration(result), readFileSync(path.join(components, folder, folder + ".cs"), "utf8"));
    assert.equal(coverage(result), readFileSync(path.join(components, folder, folder + ".coverage.tsv"), "utf8"));
  });
}

test("over every slice's model each type and parameter is named by an identifier, and no field of a door but its doc holds <, ( or a space", async () => {
  const strings = (value: unknown): readonly string[] => (typeof value === "string" ? [value] : typeof value === "object" && value !== null ? Object.values(value).flatMap(strings) : []);
  const nodes = (value: unknown): readonly Readonly<Record<string, unknown>>[] =>
    typeof value === "object" && value !== null ? [value as Readonly<Record<string, unknown>>, ...Object.values(value).flatMap(nodes)] : [];
  const found: string[] = [];
  for (const folder of scripted) {
    const result = await modelOf(folder);
    const named = nodes(result).filter((node) => node["kind"] === "named" || node["kind"] === "arg" || node["kind"] === "source");
    const names = [...named.map((node) => (typeof node["name"] === "string" ? node["name"] : "")), ...result.unions];
    found.push(...names.filter((name) => !identifier(name)).map((name) => folder + " names " + name));
    for (const door of [result.root, ...result.classes].flatMap((owner) => owner.doors)) {
      for (const [field, value] of Object.entries(door)) {
        if (field === "doc") continue;
        found.push(...strings(value).filter((text) => ["<", "(", " "].some((character) => text.includes(character))).map((text) => folder + " " + door.owner + "." + door.js + " " + field + ": " + text));
      }
    }
  }
  assert.deepEqual(found, []);
});

test("no two slices' records describe one type, so the analyzers read each slice's own", () => {
  const holders = new Map<string, string[]>();
  for (const folder of scripted) {
    for (const type of readRecord(readFileSync(path.join(components, folder, folder + ".probe.tsv"), "utf8"), pinned).types) holders.set(type, [...(holders.get(type) ?? []), folder]);
  }
  assert.deepEqual([...holders].filter(([, held]) => held.length > 1).map(([type, held]) => type + " in " + held.join(", ")), []);
});
