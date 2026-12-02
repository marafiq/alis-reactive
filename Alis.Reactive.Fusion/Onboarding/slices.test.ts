import assert from "node:assert/strict";
import { existsSync, readdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import { pathToFileURL } from "node:url";
import { contractTable } from "./contract.ts";
import { scriptEnding, sliceOf, type SliceFacts } from "./facts.ts";
import { generate } from "./generate.mjs";
import { readProbe } from "./observed.mjs";
import { coverage, render } from "./render.mjs";
import { components } from "./repository.ts";

const model = contractTable();
const folders = readdirSync(components, { withFileTypes: true })
  .filter((entry) => entry.isDirectory())
  .map((entry) => entry.name)
  .sort();

for (const folder of folders.filter((name) => existsSync(path.join(components, name, name + scriptEnding)))) {
  test(folder + " is what the generator writes from its record", async () => {
    const script = path.join(components, folder, folder + scriptEnding);
    const loaded: unknown = await import(pathToFileURL(script).href);
    const slice = sliceOf(script, (loaded as { readonly default: SliceFacts }).default);
    if (slice.kind === "refused") assert.fail(slice.reason);
    const config = { ...slice.facts, slice: slice.name };
    const result = generate(model, config, readProbe(readFileSync(path.join(slice.folder, slice.name + ".probe.tsv"), "utf8")));
    assert.equal(render(result, config), readFileSync(path.join(slice.folder, slice.name + ".cs"), "utf8"));
    assert.equal(coverage(result), readFileSync(path.join(slice.folder, slice.name + ".coverage.tsv"), "utf8"));
  });
}
