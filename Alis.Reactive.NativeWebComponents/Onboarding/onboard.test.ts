import assert from "node:assert/strict";
import { existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import os from "node:os";
import path from "node:path";
import test from "node:test";
import { catalog, verify } from "./contract.ts";
import { selected, verifyVersion } from "./onboard.ts";
import { retireMissingRecipes, writeOrCheck } from "./outputs.ts";
import { fill, render } from "./render.ts";
import { recipes } from "./recipes.ts";

test("the installed SDK must match both the exact project pin and lock", () => {
  verifyVersion("web", "1.0.0-beta.2", "1.0.0-beta.2", "1.0.0-beta.2");
  assert.throws(() => { verifyVersion("web", "^1", "1.0.0", "1.0.0"); }, /version mismatch/);
  assert.throws(() => { verifyVersion("web", "1.0.0", "1.0.0", "1.0.1"); }, /found|installed 1.0.1/);
});

test("each mapped member is checked on the element that owns it", () => {
  const recipe = { name: "switch", type: "NativeWebSwitch", contracts: { "ui-switch": { members: { checked: "boolean" } } } };
  const manifest = (type: string) => ({ modules: [{ declarations: [{ tagName: "ui-switch", members: [{ name: "checked", type: { text: type } }] }] }] });
  verify(recipe, catalog(manifest("boolean")));
  assert.throws(() => { verify(recipe, catalog(manifest("string"))); }, /ui-switch.members.checked expected boolean, found string/);
  assert.throws(() => { verify(recipe, catalog({ modules: [{ declarations: [{ tagName: "ui-toggle" }] }] })); }, /requires element ui-switch/);
});

test("unknown recipes and unresolved builder tokens fail with their names", () => {
  assert.throws(() => selected("missing"), /No reviewed recipe for missing/);
  assert.throws(() => fill("__MISSING__", {}), /Unknown template token MISSING/);
});

test("each recipe regenerates the same files and preserves a caller edit in check mode", () => {
  const temp = mkdtempSync(path.join(os.tmpdir(), "native-web-"));
  try {
    for (const recipe of recipes) {
      const folder = path.join(temp, recipe.type, "Generated");
      writeOrCheck("write", folder, render(recipe));
      writeOrCheck("check", folder, render(recipe));
      const file = path.join(folder, recipe.type + ".cs");
      writeFileSync(file, "drift");
      assert.throws(() => { writeOrCheck("check", folder, render(recipe)); }, /Generated source drift/);
      assert.equal(readFileSync(file, "utf8"), "drift");
      writeOrCheck("write", folder, render(recipe));
      writeOrCheck("check", folder, render(recipe));
    }
  } finally {
    rmSync(temp, { recursive: true, force: true });
  }
});

test("a retired recipe removes only its recorded outputs and preserves handwritten code", () => {
  const root = mkdtempSync(path.join(os.tmpdir(), "native-web-retired-"));
  try {
    const slice = path.join(root, "NativeWebExample");
    const folder = path.join(slice, "Generated");
    const handwritten = path.join(slice, "Other.cs");
    writeOrCheck("write", folder, new Map([["NativeWebExample.cs", "original"]]));
    writeFileSync(handwritten, "keep");
    const active = new Set<string>();
    assert.throws(() => { retireMissingRecipes("check", root, active); }, /Generated source drift/);
    writeFileSync(path.join(folder, "NativeWebExample.cs"), "edited");
    assert.throws(() => { retireMissingRecipes("write", root, active); }, /Refusing to remove unowned or edited file/);
    writeFileSync(path.join(folder, "NativeWebExample.cs"), "original");
    retireMissingRecipes("write", root, active);
    retireMissingRecipes("check", root, active);
    assert.equal(existsSync(folder), false);
    assert.equal(readFileSync(handwritten, "utf8"), "keep");
  } finally {
    rmSync(root, { recursive: true, force: true });
  }
});
