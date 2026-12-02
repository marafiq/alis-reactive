import { readFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";
import { catalog, object, verify } from "./contract.ts";
import { retireMissingRecipes, writeOrCheck } from "./outputs.ts";
import { recipes } from "./recipes.ts";
import { render } from "./render.ts";

const root = fileURLToPath(new URL("../../", import.meta.url));
const components = path.join(root, "Alis.Reactive.NativeWebComponents", "Components");
function json(file: string): unknown {
  return JSON.parse(readFileSync(path.join(root, file), "utf8"));
}

export function verifyVersion(name: string, requested: unknown, locked: unknown, installed: unknown): void {
  if (typeof requested !== "string" || !/^\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?(?:\+[0-9A-Za-z.-]+)?$/.test(requested)
    || requested !== locked || requested !== installed) {
    throw new Error(name + " version mismatch: requested " + String(requested) + ", locked " + String(locked) + ", installed " + String(installed));
  }
}

function vendorCatalog() {
  const dependencies = object(object(json("package.json"))["devDependencies"]);
  const packages = object(object(json("package-lock.json"))["packages"]);
  for (const name of ["@ui-sdk/web", "@ui-sdk/core"]) {
    const location = "node_modules/" + name;
    verifyVersion(name, dependencies[name], object(packages[location])["version"], object(json(location + "/package.json"))["version"]);
  }
  return catalog(json("node_modules/@ui-sdk/web/custom-elements.json"));
}

export function selected(name?: string) {
  if (name === undefined) return recipes;
  const recipe = recipes.find(candidate => candidate.name === name);
  if (recipe === undefined) throw new Error("No reviewed recipe for " + name + ". Use inventory to see registered elements.");
  return [recipe];
}

function run(args: readonly string[]): void {
  const [mode, name] = args;
  if (args.length > 2 || (mode !== "write" && mode !== "inventory" && mode !== "check") || (mode === "inventory" && name !== undefined)) {
    throw new Error("Usage: onboard.ts inventory | write [component] | check [component]");
  }
  const installed = vendorCatalog();
  if (mode === "inventory") {
    for (const tag of [...installed.keys()].sort()) process.stdout.write(tag + "\n");
    console.log(String(installed.size) + " installed elements; reviewed recipes: " + recipes.map(r => r.name).join(", "));
    return;
  }
  const candidates = selected(name).map(recipe => {
    verify(recipe, installed);
    return { folder: path.join(components, recipe.type, "Generated"), outputs: render(recipe) };
  });
  if (name === undefined) retireMissingRecipes(mode, components, new Set(recipes.map(recipe => recipe.type)));
  for (const candidate of candidates) writeOrCheck(mode, candidate.folder, candidate.outputs);
  console.log(mode + ": " + String(candidates.length) + " component recipes; " + String(candidates.reduce((count, c) => count + c.outputs.size, 0)) + " C# files.");
}

if (process.argv[1] !== undefined && import.meta.url === pathToFileURL(path.resolve(process.argv[1])).href) {
  try {
    run(process.argv.slice(2));
  } catch (error) {
    console.error(error instanceof Error ? error.message : String(error));
    process.exitCode = 1;
  }
}
