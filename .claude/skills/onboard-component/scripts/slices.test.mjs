import assert from "node:assert/strict";
import { existsSync, readdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import { fileURLToPath, pathToFileURL } from "node:url";
import { generate } from "./generate.mjs";
import { readProbe } from "./observed.mjs";
import { render } from "./render.mjs";
import { fusion, fusionTable, readTable, sliceFolder } from "./table.mjs";

const here = path.dirname(fileURLToPath(import.meta.url));

test("every key a script reads from a probe input is a row of SKILL.md's keys table, and every row a key a script reads", () => {
  const scripts = readdirSync(here).filter((name) => name.endsWith(".mjs") && !name.endsWith(".test.mjs")).map((name) => readFileSync(path.join(here, name), "utf8")).join("\n");
  const read = new Set([...[...scripts.matchAll(/(?:^|[^A-Za-z.])config\??\.([A-Za-z]+)/g)].map((match) => match[1]), ...[...scripts.matchAll(/keyed\("([a-z]+)"/g)].map((match) => match[1])]);
  read.delete("slice");
  const rows = [...readFileSync(path.join(here, "../SKILL.md"), "utf8").matchAll(/^\| \x60([A-Za-z]+)\x60 \|/gm)].map((match) => match[1]);
  assert.deepEqual([...read].sort(), rows.slice().sort());
});

const onboarded = readdirSync(path.join(fusion, "FusionComponents")).filter((slice) => existsSync(path.join(sliceFolder(slice), slice + ".probe.mjs")));
const model = readTable(fusionTable());

for (const slice of onboarded) {
  test(slice + " is what the generator writes from its probe", async () => {
    const folder = sliceFolder(slice);
    const config = { ...(await import(pathToFileURL(path.join(folder, slice + ".probe.mjs")).href)).default, slice };
    const observed = path.join(folder, slice + ".probe.tsv");
    assert.ok(existsSync(observed), slice + " has no probe file: run probe.mjs " + slice + " first");
    const result = generate(model, config, readProbe(readFileSync(observed, "utf8")));
    assert.equal(render(result, config), readFileSync(path.join(folder, slice + ".cs"), "utf8"));
    assert.equal(["coverage\t1", ...result.coverage.map((row) => row.join("\t"))].join("\n") + "\n", readFileSync(path.join(folder, slice + ".coverage.tsv"), "utf8"));
  });
}
