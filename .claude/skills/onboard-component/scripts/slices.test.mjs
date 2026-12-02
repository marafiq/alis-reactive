import assert from "node:assert/strict";
import { existsSync, readdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import { pathToFileURL } from "node:url";
import { generate } from "./generate.mjs";
import { emptyProbe, readProbe } from "./observed.mjs";
import { render } from "./render.mjs";
import { fusion, fusionTable, readTable, sliceFolder } from "./table.mjs";

const onboarded = readdirSync(path.join(fusion, "FusionComponents")).filter((slice) => existsSync(path.join(sliceFolder(slice), slice + ".probe.mjs")));
const model = readTable(fusionTable());

for (const slice of onboarded) {
  test(slice + " is what the generator writes from its probe", async () => {
    const folder = sliceFolder(slice);
    const config = { ...(await import(pathToFileURL(path.join(folder, slice + ".probe.mjs")).href)).default, slice };
    const observed = path.join(folder, slice + ".probe.tsv");
    const result = generate(model, config, existsSync(observed) ? readProbe(readFileSync(observed, "utf8")) : emptyProbe());
    assert.equal(render(result, config), readFileSync(path.join(folder, slice + ".cs"), "utf8"));
    assert.equal(["coverage\t1", ...result.coverage.map((row) => row.join("\t"))].join("\n") + "\n", readFileSync(path.join(folder, slice + ".coverage.tsv"), "utf8"));
  });
}
