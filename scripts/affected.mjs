#!/usr/bin/env node
import { execFileSync } from "node:child_process";
import { existsSync, readFileSync, writeFileSync } from "node:fs";

const usage = `usage: node scripts/affected.mjs --out <plan.json> --promises <promises.txt> [--landings <landings.tsv>]

Reads the change staged against HEAD and writes what its landing runs. Every landing runs the build, the architecture
tests and the spec checks. A file no map narrows (the framework, Native, the onboarding tool, the harness, a build file,
a file of the world contract that changes more than its constants) adds the full check and every browser test. Else a
file of the world contract reaches the tests whose files name a constant it adds, edits or removes, or one built from
such a constant, and every test when the harness names one; a test file reaches its own tests, a view the tests whose
pages render it (spec/Reference/page-doors.json), a file of an app area the tests whose pages lie in that area, a file
of a Fusion or Native slice the tests of its own test folder and of every page whose views name a type or a public
static method the slice declares under its package's prefix (Fusion, Native), a slice named by another file of an app
area the tests whose pages lie in that area, and any other Fusion file every Fusion test; --promises lists them. A slice
named by an app file outside an area reaches what its package reaches: every Fusion test, or for Native every test.
--landings reads the spec's tests from a file instead of python3 spec/tools/landings.py. Each promise constant a staged test
file names needs a row in a mutants.jsonl (scripts/mutants.sh), or it is printed as having no plant; --plant-rows writes
the rows of those constants and every row the change adds.`;

const testsRoot = "tests/Alis.Reactive.Conformance.PlaywrightTests/";
const worldRoot = "tests/Alis.Reactive.Conformance.World/";
const appRoot = "tests/Alis.Reactive.Conformance.App/";
const fusionModules = ["FusionComponents", "FusionTemplates", "FusionAppLevelObjects"];
const derived = new Set(["tests/Alis.Reactive.Conformance.World/Promises.g.cs", "tests/Alis.Reactive.Conformance.World/Gates.g.cs", "spec/Reference/page-doors.json", "spec/STATE.json"]);
const everyTestRoots = [
  "Alis.Reactive/", "Alis.Reactive.Assets/", "Alis.Reactive.Analyzers/", "Alis.Reactive.Native/", "Alis.Reactive.OpenTelemetry/",
  "Alis.Reactive.Fusion/Onboarding/", "tools/", "build/", testsRoot + "Harness/", "tests/Alis.Reactive.Consumer.",
];
const everyTestFiles = /^(Directory\.[A-Za-z.]+|global\.json|Alis\.Reactive\.slnx|build\.mjs|package(-lock)?\.json|tsconfig[A-Za-z.]*\.json|eslint\.config\.js|vitest\.config\.[a-z]+|nuget\.config|\.editorconfig|scripts\/(check|delivery|pack)\.sh)$/;
const onboardingCode = /^(Alis\.Reactive\.Fusion\/Onboarding\/|scripts\/onboard-fresh\.sh$)|\.onboard\.ts$/;
const onboardingPins = /^(Directory\.Packages\.props|package(-lock)?\.json)$/;
const appArea = /^(Care|Bench|Refusals)\/[^/]+\//;
const sliceFolder = /^Alis\.Reactive\.(Fusion|Native)\/((?:Fusion|Native)(?:Components|AppLevelObjects|Templates))\/([A-Za-z0-9]+)\//;
const declaredName = /\b(?:class|record|struct|interface|enum)\s+([A-Z][A-Za-z0-9]*)|\bpublic\s+static\s+[^=;{(]*?\b([A-Z][A-Za-z0-9]*)\s*(?:<[^>()]*>)?\s*\(/g;
const publicSurface = /\/PublicAPI\/[^/]+\/PublicAPI\.(Shipped|Unshipped)\.txt$/;
const constantLine = /^\s*(?:public|internal|private)\s+const\s+[A-Za-z.?]+\s+([A-Z][A-Za-z0-9]*)\s*=\s*(.+);\s*$/;
const staticClassLine = /^\s*public\s+static\s+(?:partial\s+)?class\s+([A-Z][A-Za-z0-9]*)\s*$/;
const worldNamespaceLine = /^\s*namespace\s+Alis\.Reactive\.Conformance\.World;\s*$/;
const constantName = /(?<![A-Za-z0-9_.])([A-Z][A-Za-z0-9_]*)(?:\.([A-Z][A-Za-z0-9_]*))?/g;

function constantsOf(text) {
  const declared = new Map();
  const rest = [];
  let depth = 0;
  let owner = "";
  for (const line of text.split("\n")) {
    const trimmed = line.trim();
    if (trimmed === "{") { depth += 1; continue; }
    if (trimmed === "}") { depth -= 1; if (depth === 0) owner = ""; continue; }
    if (trimmed === "" || worldNamespaceLine.test(line)) continue;
    const opened = staticClassLine.exec(line);
    if (opened !== null && depth === 0) { owner = opened[1]; continue; }
    const constant = constantLine.exec(line);
    if (constant !== null && depth === 1 && owner !== "") { declared.set(`${owner}.${constant[1]}`, { owner, value: constant[2], line: trimmed }); continue; }
    rest.push(line);
  }
  return { declared, rest: rest.join("\n") };
}

function editedConstants(before, after) {
  const was = constantsOf(before);
  const is = constantsOf(after);
  if (was.rest !== is.rest) return null;
  return [...new Set([...was.declared.keys(), ...is.declared.keys()])].filter(key => was.declared.get(key)?.line !== is.declared.get(key)?.line);
}

function namesOf(owner, value) {
  return [...value.matchAll(constantName)].map(found => (found[2] === undefined ? `${owner}.${found[1]}` : `${found[1]}.${found[2]}`));
}

function plantSetsEditing(changed) {
  const sets = [];
  for (const path of git("ls-files", "--", "spec/plants/*.json").split("\n").filter(line => line !== "")) {
    const edited = new Set();
    const walk = value => {
      if (Array.isArray(value)) value.forEach(walk);
      else if (value !== null && typeof value === "object") {
        for (const [key, inner] of Object.entries(value)) {
          if (key === "file" && typeof inner === "string") edited.add(inner);
          else walk(inner);
        }
      }
    };
    walk(JSON.parse(readFileSync(path, "utf8")));
    if (changed.some(file => edited.has(file))) sets.push(path.slice("spec/plants/".length, -".json".length));
  }
  return sets.sort();
}

function refuse(message) {
  console.error(`[affected] ${message}`);
  process.exit(2);
}

function option(name, needed) {
  const at = process.argv.indexOf(name);
  if (at === -1 && !needed) return undefined;
  if (at === -1 || at + 1 >= process.argv.length) refuse(`${name} takes a value.\n${usage}`);
  return process.argv[at + 1];
}

function git(...args) {
  return execFileSync("git", args, { encoding: "utf8", maxBuffer: 64 * 1024 * 1024 });
}

const out = option("--out", true);
const promisesFile = option("--promises", true);
const landingsFile = option("--landings", false);
const plantRowsFile = option("--plant-rows", false);
const changes = git("diff", "--cached", "--name-status", "--no-renames", "HEAD").split("\n").filter(line => line !== "").map(line => {
  const [status, file] = line.split("\t");
  return { file, kept: status !== "D", added: status === "A" };
});
if (changes.length === 0) refuse("nothing is staged.");

const plan = {
  files: changes.length, areas: {}, everyTest: [], format: [], typescript: [], markdown: false, fusion: false, slices: false, plants: [],
  lint: false, pages: false, ruleCases: false, onboardFresh: false, spec: "fast", browser: "none", reached: 0, twin: false,
};
const areas = new Map();
const views = new Set();
const prefixes = new Set();
const testFiles = [];
const worldFiles = [];
const slices = new Map();
let runner = false;

function count(area) {
  areas.set(area, (areas.get(area) ?? 0) + 1);
}

for (const { file, kept, added } of changes) {
  if (derived.has(file)) { count("derived"); continue; }
  if (onboardingCode.test(file)) plan.onboardFresh = true;
  if (onboardingPins.test(file) && /syncfusion|typescript/i.test(git("diff", "--cached", "-U0", "HEAD", "--", file))) plan.onboardFresh = true;
  if (kept && file.endsWith(".cs")) plan.format.push(file);
  if (kept && file.endsWith(".ts") && !file.endsWith(".d.ts")) plan.typescript.push(file);
  if (publicSurface.test(file) && plan.spec === "fast") plan.spec = "fluent";
  if (file.endsWith(".md")) plan.markdown = true;
  if (/^Alis\.Reactive\.(Fusion|Native)\//.test(file) && publicSurface.test(file)) { count("public surface"); continue; }
  const slice = sliceFolder.exec(file);
  if (slice !== null) {
    count(slice[1]);
    if (slice[1] === "Fusion") plan.slices = true;
    slices.set(slice[0], { owner: slice[1], group: slice[2], name: slice[3] });
    continue;
  }
  if (everyTestRoots.some(root => file.startsWith(root)) || everyTestFiles.test(file)) { count("shared"); plan.everyTest.push(file); continue; }
  if (file.startsWith(worldRoot)) { count("world contract"); worldFiles.push({ file, kept, added }); continue; }
  if (file.startsWith("Alis.Reactive.Fusion/")) { count("Fusion"); plan.slices = plan.fusion = true; continue; }
  if (file.startsWith(testsRoot)) {
    count("browser tests");
    if (kept && file.endsWith(".cs")) testFiles.push(file);
    continue;
  }
  if (file.startsWith(appRoot)) {
    count("app");
    plan.pages = true;
    const inside = file.slice(appRoot.length);
    const area = appArea.exec(inside);
    if (inside.endsWith(".cshtml") && kept) views.add("/" + inside);
    else if (area !== null) prefixes.add("/" + area[0]);
    else plan.everyTest.push(file);
    continue;
  }
  if (file.startsWith("tests/Alis.Reactive.Conformance.App.Net48/")) { count("net48 twin"); plan.twin = true; continue; }
  if (file.startsWith("tests/Alis.Reactive.TestRules")) { count("test rules"); plan.ruleCases = true; continue; }
  if (file.startsWith("tests/Alis.Reactive.ArchitectureTests/")) { count("architecture tests"); plan.lint = plan.pages = true; continue; }
  if (file.startsWith("tests/")) { count("shared"); plan.everyTest.push(file); continue; }
  if (file.startsWith("spec/tools/") || file.startsWith("spec/plants/") || /\.(tla|cfg)$/.test(file)) { count("spec"); plan.spec = "full"; continue; }
  if (file.startsWith("spec/api/") || file.startsWith("spec/Fluent/")) { count("spec"); if (plan.spec === "fast") plan.spec = "fluent"; continue; }
  if (file.startsWith("spec/")) { count("spec"); continue; }
  if (file.startsWith("scripts/") || file.startsWith(".claude/") || file.startsWith(".github/")) {
    count("tooling");
    runner ||= file.startsWith("scripts/playwright");
    continue;
  }
  if (file.endsWith(".md")) { count("Markdown"); continue; }
  count("shared");
  plan.everyTest.push(file);
}
const changedTests = [...testFiles];
plan.areas = Object.fromEntries([...areas].sort());
plan.plants = plantSetsEditing(changes.map(({ file }) => file));

const changedConstants = new Map();
for (const { file, kept, added } of worldFiles) {
  const edited = file.endsWith(".cs") ? editedConstants(added ? "" : git("show", `HEAD:${file}`), kept ? git("show", `:${file}`) : "") : null;
  if (edited === null) plan.everyTest.push(file);
  else for (const key of edited) changedConstants.set(key, file);
}
if (plan.everyTest.length === 0 && changedConstants.size > 0) {
  const builtFrom = new Map();
  for (const file of git("ls-files", "--", worldRoot).split("\n")) {
    if (!file.endsWith(".cs") || derived.has(file) || !existsSync(file)) continue;
    for (const [key, { owner, value }] of constantsOf(readFileSync(file, "utf8")).declared) builtFrom.set(key, namesOf(owner, value));
  }
  for (let grown = true; grown;) {
    grown = false;
    for (const [key, names] of builtFrom) {
      const source = names.find(name => changedConstants.has(name));
      if (source !== undefined && !changedConstants.has(key)) { changedConstants.set(key, changedConstants.get(source)); grown = true; }
    }
  }
  const named = new RegExp(`\\b(?:${[...changedConstants.keys()].map(key => key.replace(".", "\\.")).join("|")})\\b`);
  for (const file of git("ls-files", "--", testsRoot).split("\n")) {
    if (!file.endsWith(".cs") || !existsSync(file)) continue;
    const found = named.exec(readFileSync(file, "utf8"));
    if (found === null) continue;
    if (file.startsWith(testsRoot + "Harness/")) plan.everyTest.push(changedConstants.get(found[0]));
    else testFiles.push(file);
  }
}
const reached = new Set();
if (plan.everyTest.length === 0 && slices.size > 0) {
  const appFiles = git("ls-files", "--", appRoot).split("\n").filter(line => line !== "");
  for (const [folder, { owner, group, name }] of slices) {
    const declared = git("ls-files", "--", folder).split("\n").filter(line => line.endsWith(".cs") && existsSync(line));
    const terms = new Set([name]);
    for (const source of declared) {
      for (const found of readFileSync(source, "utf8").matchAll(declaredName)) if ((found[1] ?? found[2]).startsWith(owner)) terms.add(found[1] ?? found[2]);
    }
    const named = new RegExp(`\\b(${[...terms].join("|")})\\b`);
    const wide = () => (owner === "Fusion" ? (plan.fusion = true) : plan.everyTest.push(folder));
    if (declared.length === 0) { wide(); continue; }
    for (const file of appFiles) {
      if (!named.test(readFileSync(file, "utf8"))) continue;
      const inside = file.slice(appRoot.length);
      const area = appArea.exec(inside);
      if (file.endsWith(".cshtml")) views.add("/" + inside);
      else if (area !== null) prefixes.add("/" + area[0]);
      else wide();
    }
    for (const file of git("ls-files", "--", `${testsRoot}${group}/${name}/`).split("\n")) if (file.endsWith(".cs")) testFiles.push(file);
  }
}
if (plan.everyTest.length > 0) {
  plan.lint = plan.pages = plan.ruleCases = true;
  plan.format = [];
  plan.typescript = [];
  plan.markdown = plan.slices = false;
  if (plan.spec !== "full") plan.spec = "ci";
  plan.browser = "all";
} else if (plan.fusion || testFiles.length > 0 || views.size > 0 || prefixes.size > 0) {
  const landingsText = landingsFile === undefined
    ? execFileSync("python3", ["-B", "spec/tools/landings.py"], { encoding: "utf8", stdio: ["ignore", "pipe", "inherit"] })
    : readFileSync(landingsFile, "utf8");
  const landed = landingsText.split("\n").filter(line => line !== "").map(line => line.split("\t"));
  const servedHere = new Set(landed.filter(row => row[5] === "pool").map(row => row[0]));
  const ofConstant = new Map(landed.map(row => [row[1], row[0]]));
  if (plan.fusion) {
    const features = new Set(fusionModules.filter(module => existsSync(`spec/${module}/features.json`))
      .flatMap(module => JSON.parse(readFileSync(`spec/${module}/features.json`, "utf8")).features.map(feature => feature.id)));
    for (const [promise] of landed) if (features.has(promise.split(" ")[0])) reached.add(promise);
  }
  if (views.size > 0 || prefixes.size > 0) {
    const doors = JSON.parse(readFileSync("spec/Reference/page-doors.json", "utf8"));
    for (const [promise, entry] of Object.entries(doors)) {
      if (entry.views.some(view => views.has(view) || [...prefixes].some(prefix => view.startsWith(prefix)))) reached.add(promise);
    }
  }
  for (const file of testFiles) {
    for (const found of readFileSync(file, "utf8").matchAll(/\[FailsFor\(Promises\.([A-Za-z0-9_]+\.[A-Za-z0-9_]+)\)\]/g)) {
      const promise = ofConstant.get(found[1]);
      if (promise === undefined) refuse(`${file} names ${found[1]}, a constant the spec lands no test for.`);
      reached.add(promise);
    }
  }
  for (const promise of [...reached]) if (!servedHere.has(promise)) reached.delete(promise);
  if (reached.size > 0) plan.browser = "listed";
}
function promiseConstantsIn(text) {
  const found = [];
  for (const opening of ["[FailsFor(Promises.", "[TestCase(Promises."]) {
    for (let at = text.indexOf(opening); at !== -1; at = text.indexOf(opening, at + 1)) {
      let end = at + opening.length;
      while (end < text.length && (text[end] === "_" || text[end] === "." || (text[end] >= "0" && text[end] <= "9") || (text[end].toLowerCase() !== text[end].toUpperCase()))) end += 1;
      found.push(text.slice(at + opening.length, end));
    }
  }
  return found;
}

function rowsIn(text) {
  return text.split("\n").filter(line => line.trim() !== "").map(line => ({ line, test: JSON.parse(line).test }));
}

const named = new Set(changedTests.flatMap(file => promiseConstantsIn(readFileSync(file, "utf8"))));
const rows = [];
const addedRows = [];
for (const file of git("ls-files", "--", ":(glob)" + testsRoot + "**/mutants.jsonl").split("\n").filter(line => line !== "")) {
  const staged = rowsIn(git("show", `:${file}`));
  rows.push(...staged);
  let before = new Set();
  try { before = new Set(rowsIn(git("show", `HEAD:${file}`)).map(row => row.line)); } catch { before = new Set(); }
  addedRows.push(...staged.filter(row => !before.has(row.line)));
}
plan.noPlant = [...named].filter(constant => !rows.some(row => row.test === constant)).sort();
plan.plantConstants = [...new Set([...[...named].filter(constant => rows.some(row => row.test === constant)), ...addedRows.map(row => row.test)])].sort();
const plantRows = [...new Set([...rows.filter(row => named.has(row.test)), ...addedRows].map(row => row.line))];
if (plantRowsFile !== undefined) writeFileSync(plantRowsFile, plantRows.map(line => line + "\n").join(""));

if (plan.browser === "none" && runner) plan.browser = "harness";
if (plan.spec === "ci" || plan.spec === "full") plan.plants = [];
plan.reached = reached.size;
writeFileSync(promisesFile, [...reached].sort().map(promise => promise + "\n").join(""));
writeFileSync(out, JSON.stringify(plan, null, 2) + "\n");

console.log(`[affected] ${plan.files} ${plan.files === 1 ? "file" : "files"}: ${[...areas].map(([area, n]) => `${area} ${n}`).join(", ")}`);
for (const constant of plan.noPlant) console.log(`[affected] no plant for ${constant}`);
if (plan.everyTest.length > 0) {
  const distinct = [...new Set(plan.everyTest)];
  const named = distinct.slice(0, 2).join(", ") + (distinct.length > 2 ? ` and ${distinct.length - 2} more` : "");
  console.log(`[affected] the full check and every browser test, since ${named} ${distinct.length > 1 ? "reach" : "reaches"} every test`);
}
const browser = { none: "no browser test", all: "every browser test", harness: "the harness's browser tests", listed: `the ${plan.reached} browser ${plan.reached === 1 ? "test" : "tests"} it reaches` }[plan.browser];
const steps = [
  "build",
  `spec checks (${plan.spec})`,
  plan.plants.length > 0 ? `the plants of ${plan.plants.join(", ")}` : "",
  plan.typescript.length > 0 ? `tsc and eslint of ${plan.typescript.length} .ts files` : "",
  plan.slices ? "the slice tests" : "",
  plan.markdown ? "the tests that read Markdown" : "",
  plan.onboardFresh ? "every slice onboarded fresh" : "",
  "page doors",
  plan.everyTest.length > 0 ? "scripts/check.sh" : "",
  plan.format.length > 0 ? `format of ${plan.format.length} C# files` : "",
  plan.everyTest.length > 0 ? "" : "architecture tests",
  plan.ruleCases && plan.everyTest.length === 0 ? "the test rules' cases" : "",
  browser,
  plan.plantConstants.length > 0 ? `the planted defects of ${plan.plantConstants.length} promise ${plan.plantConstants.length === 1 ? "constant" : "constants"}` : "",
];
console.log(`[affected] runs: ${steps.filter(Boolean).join(", ")}`);
if (plan.twin) console.log("[affected] not run here: the net48 twin's browser tests, which run on Windows");
