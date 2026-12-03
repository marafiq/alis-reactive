import { existsSync, mkdirSync, readFileSync, writeFileSync } from "node:fs";
import path from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";
import { catalog, object } from "./contract.ts";
import { retireMissingRecipes, writeOrCheck } from "./outputs.ts";
import { recipes } from "./recipes.ts";
import { choose, discover, elementName, list, word } from "./catalog.ts";
import { generate } from "./family.ts";
import { reports } from "./reports.ts";
import { publicApi } from "./public-api.ts";
import { nativeTargets } from "./composition.ts";
import { probe } from "./probe.ts";
import { sdkTypes, symbolType } from "./vendor-types.ts";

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
  const manifest = json("node_modules/@ui-sdk/web/custom-elements.json");
  const pkg = object(json("node_modules/@ui-sdk/web/package.json"));
  return { installed: catalog(manifest), families: discover(manifest, pkg["exports"]), version: String(pkg["version"]) };
}

function asset(mode: "write" | "check", file: string, content: string): void {
  if (existsSync(file) && readFileSync(file, "utf8") === content) return;
  if (mode === "check") throw new Error("Generated output drift: " + file);
  mkdirSync(path.dirname(file), { recursive: true });
  writeFileSync(file, content);
}

async function run(args: readonly string[]): Promise<void> {
  const [command = "onboard", name] = args;
  if (command === "api" && args.length === 1) { publicApi(root); return; }
  if (args.length > 2 || (command !== "onboard" && command !== "write" && command !== "check" && command !== "inventory" && command !== "coverage")) {
    throw new Error("Usage: onboard.ts onboard [entry] | api | inventory | write [entry] | check [entry] | coverage [entry]");
  }
  const { installed, families, version } = vendorCatalog();
  const selected = choose(families, name);
  if (command === "inventory") {
    for (const family of selected) console.log(family.name + "\t" + family.tags.join(" "));
    return;
  }
  const sdk = sdkTypes(root, installed);
  const members = Object.fromEntries(selected.flatMap(f => f.tags.map(tag => {
    const symbol = sdk.elements.getProperty(tag);
    if (symbol === undefined) throw new Error("No SDK declaration for " + tag);
    const declared = list(installed.get(tag)?.["members"] ?? [], tag).map(m => word(m["name"], tag));
    const properties = symbolType(sdk.checker, symbol, sdk.source).getProperties().filter(s => sdk.dom.getProperty(s.name) === undefined).map(s => s.name);
    return [tag, [...new Set([...declared, ...properties])]];
  })));
  const runtime = await probe(root, selected, members);
  const targets = nativeTargets(path.dirname(sdk.source.fileName));
  const generated = selected.map(family => ({ family, ...generate(family, installed, sdk, runtime, targets, recipes.find(r => r.name === family.name)) }));
  const mode = command === "write" || command === "onboard" ? "write" : "check";
  if (name === undefined) retireMissingRecipes(mode, components, new Set(families.map(f => elementName("ui-" + f.name))));
  const imports = families.map(f => "import " + JSON.stringify(f.entry) + ";");
  imports.push('import "./Components/event-work.ts";', 'import "./Components/listener.ts";');
  if (families.some(f => f.name === "select")) imports.push('import "./Components/NativeWebSelect/option-window.ts";');
  if (families.some(f => f.name === "tree")) imports.push('import "./Components/NativeWebTree/tree-loader.ts";');
  if (families.some(f => f.name === "toast")) imports.push('import "./Components/NativeWebToast/toast-work.ts";');
  asset(mode, path.join(components, "../components.ts"), [...imports, ""].join("\n"));
  const coverage = new Map<string, string>();
  let unresolved = 0;
  let emitted = 0;
  let absent = 0;
  let direct = 0;
  let missing = 0;
  let events = 0;
  let attributes = 0;
  for (const { family, files, rows } of generated) {
    writeOrCheck(mode, path.join(components, elementName("ui-" + family.name), "Generated"), files);
    const report = ["SDK\t" + version, "path\tstatus\tcontract", ...rows.map(row => [row.path, row.status, row.detail.replace(/\s+/g, " ")].join("\t"))];
    coverage.set(family.name, report.join("\n") + "\n");
    unresolved += rows.filter(r => r.status === "unresolved").length;
    emitted += rows.filter(r => r.status === "emitted").length;
    absent += rows.filter(r => r.status === "absent").length;
    const directMembers = rows.filter(row => /^ui-[\w-]+\.\w+$/.test(row.path));
    direct += directMembers.filter(row => row.status === "emitted").length;
    missing += directMembers.filter(row => row.status === "absent").length;
    events += rows.filter(row => /^ui-[\w-]+\.event\.\w+$/.test(row.path) && row.status === "emitted").length;
    attributes += rows.filter(row => /^ui-[\w-]+\.attribute\.[\w-]+$/.test(row.path) && row.status === "emitted").length;
  }
  reports(mode, path.join(root, "spec/NativeWebComponents/coverage"), coverage, new Set(families.map(f => f.name)));
  console.log(command + " " + version + ": " + String(selected.length) + " SDK entries, " + String(selected.reduce((sum, f) => sum + f.tags.length, 0)) + " custom elements; " + String(emitted) + " emitted rows, " + String(absent) + " absent, " + String(unresolved) + " unresolved; see spec/NativeWebComponents/coverage.");
  console.log(String(direct) + " direct properties or methods with bindings, " + String(missing) + " missing at runtime, " + String(events) + " direct events, " + String(attributes) + " SSR attributes.");
  if (command === "onboard") publicApi(root, true);
  if ((command === "onboard" || command === "coverage") && unresolved > 0) process.exitCode = 1;
}

if (process.argv[1] !== undefined && import.meta.url === pathToFileURL(path.resolve(process.argv[1])).href) {
  try {
    await run(process.argv.slice(2));
  } catch (error) {
    console.error(error instanceof Error ? error.message : String(error));
    process.exitCode = 1;
  }
}
