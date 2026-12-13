import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import { pathToFileURL } from "node:url";
import ts from "typescript";
import { contractTable } from "./contract.ts";
import { coverage, declaration } from "./emit.ts";
import { scriptEnding, sliceOf, type SliceFacts } from "./facts.ts";
import { generate } from "./generate.ts";
import type { Owner, SliceModel } from "./ir.ts";
import { identifier } from "./names.ts";
import { pinnedEj2 } from "./onboard.ts";
import { readRecord, type ProbeRecord } from "./record.ts";
import { components, fusion, repository, work } from "./repository.ts";
import { membersOf, parseTable, type ContractTable } from "./table.ts";

const model = contractTable();
const pinned = pinnedEj2();
const folders = readdirSync(components, { withFileTypes: true })
  .filter((entry) => entry.isDirectory())
  .map((entry) => entry.name)
  .sort();

const scripted = folders.filter((name) => existsSync(path.join(components, name, name + scriptEnding)));

async function recordedOf(folder: string, table: ContractTable = model): Promise<{ readonly record: ProbeRecord; readonly result: SliceModel }> {
  const script = path.join(components, folder, folder + scriptEnding);
  const loaded: unknown = await import(pathToFileURL(script).href);
  const slice = sliceOf(script, (loaded as { readonly default: SliceFacts }).default);
  if (slice.kind === "refused") assert.fail(slice.reason);
  const record = readRecord(readFileSync(path.join(slice.folder, slice.name + ".probe.tsv"), "utf8"), pinned);
  return { record, result: generate(table, slice.config, record) };
}

async function modelOf(folder: string): Promise<SliceModel> {
  return (await recordedOf(folder)).result;
}

for (const folder of scripted) {
  test(folder + " is what the generator writes from its record", async () => {
    const result = await modelOf(folder);
    assert.equal(declaration(result), readFileSync(path.join(components, folder, folder + ".cs"), "utf8"));
    assert.equal(coverage(result), readFileSync(path.join(components, folder, folder + ".coverage.tsv"), "utf8"));
  });
}

test("a contract that gains an import leaves every slice's coverage as it was", async () => {
  mkdirSync(work, { recursive: true });
  const grown = mkdtempSync(path.join(work, "grown-"));
  try {
    const config = readFileSync(path.join(fusion, "vendor-contract.tsconfig.json"), "utf8");
    writeFileSync(path.join(grown, "tsconfig.json"), config);
    const read = JSON.parse(config) as { readonly vendorContract?: { readonly augmentations?: readonly string[] } };
    for (const augmentation of read.vendorContract?.augmentations ?? []) {
      mkdirSync(path.dirname(path.join(grown, augmentation)), { recursive: true });
      writeFileSync(path.join(grown, augmentation), readFileSync(path.join(fusion, augmentation), "utf8"));
    }
    writeFileSync(path.join(grown, "vendor-contract.d.ts"), 'import "@syncfusion/ej2-heatmap";\n' + readFileSync(path.join(fusion, "vendor-contract.d.ts"), "utf8"));
    execFileSync(process.execPath, [path.join(repository, "Alis.Reactive.Analyzers", "Vendors", "vendor-contract.mjs"), path.join(grown, "tsconfig.json"), path.join(grown, "contract.tsv"), "--onboarding"]);
    const table = parseTable(readFileSync(path.join(grown, "contract.tsv"), "utf8"));
    for (const folder of scripted) assert.equal(coverage((await recordedOf(folder, table)).result), readFileSync(path.join(components, folder, folder + ".coverage.tsv"), "utf8"), folder);
  } finally {
    rmSync(grown, { recursive: true, force: true });
  }
});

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

const sliceEndings = [scriptEnding, ".cs", ".coverage.tsv", ".probe.tsv", "Html.cs", "Html.Net10.cs", "Html.Net48.cs"];

function strayFiles(folder: string, files: readonly string[]): readonly string[] {
  return files.filter((name) => !sliceEndings.some((ending) => name === folder + ending)).map((name) => folder + "/" + name + " is no file of a slice: its script, its declaration, its coverage, its record or its render helper");
}

const outsideTheShape: readonly string[] = [
  "FusionDropDownList/FusionDropDownListFields.cs",
  "FusionDropDownTree/FusionDropDownTreeFields.cs",
  "FusionDropDownTree/FusionDropDownTreeNames.cs",
  "FusionGrid/FusionGridColumns.cs",
  "FusionGrid/FusionGridEditTemplates.cs",
  "FusionGrid/FusionGridNames.cs",
  "FusionKanban/FusionKanbanFields.cs",
  "FusionKanban/FusionKanbanNames.cs",
  "FusionMention/fusion-mention.ts",
  "FusionMultiColumnComboBox/FusionMultiColumnComboBoxColumns.cs",
  "FusionPivotView/FusionPivotViewFields.cs",
  "FusionPivotView/FusionPivotViewNames.cs",
  "FusionSchedule/FusionScheduleFields.cs",
  "FusionSchedule/FusionScheduleNames.cs",
  "FusionSmartPasteButton/FusionSmartPasteButtonOptions.cs",
  "FusionSmartPasteButton/fusion-smart-paste-button.ts",
  "FusionSmartTextArea/FusionSmartSuggestionMode.cs",
  "FusionSmartTextArea/FusionSmartTextAreaOptions.cs",
  "FusionSmartTextArea/fusion-smart-text-area.ts",
  "FusionUploader/FusionUploader.Input.cs",
  "FusionUploader/fusion-uploader.ts",
];

test("a file in a slice folder that is not its script, declaration, coverage, record or render helper is refused by name, and a slice's own files are not", () => {
  assert.deepEqual(strayFiles("FusionRating", ["FusionRating.onboard.ts", "FusionRating.cs", "FusionRating.coverage.tsv", "FusionRating.probe.tsv", "FusionRatingHtml.cs", "FusionRatingHtml.Net10.cs", "FusionRatingHtml.Net48.cs", "FusionRatingStars.cs"]), [
    "FusionRating/FusionRatingStars.cs is no file of a slice: its script, its declaration, its coverage, its record or its render helper",
  ]);
  assert.deepEqual(strayFiles("FusionRating", ["FusionRating.onboard.ts", "FusionRating.cs", "FusionRatingHtml.Net48.cs"]), []);
});

test("every slice folder holds only a slice's files, but the ones that stood outside the shape when the rule came", () => {
  const found = folders.flatMap((folder) => strayFiles(folder, readdirSync(path.join(components, folder)).toSorted()));
  assert.deepEqual(found, outsideTheShape.map((file) => strayFiles(path.dirname(file), [path.basename(file)])).flat());
});

const typeScriptEndings = [".ts", ".mts", ".cts", ".tsx"];
const builtFolders = new Set(["bin", "obj", "node_modules"]);

function strayTypeScript(files: readonly string[]): readonly string[] {
  return files
    .filter((file) => typeScriptEndings.some((ending) => file.endsWith(ending)))
    .filter((file) => {
      const parts = file.split("/");
      const script = parts.length === 3 && parts[0] === "FusionComponents" && parts[2] === (parts[1] ?? "") + scriptEnding;
      return !script && parts[0] !== "Onboarding" && file !== "vendor-contract.d.ts";
    })
    .map((file) => "Alis.Reactive.Fusion/" + file + " is TypeScript outside the onboarding tool and the slice scripts");
}

const runtimeOutsideTheShape: readonly string[] = [
  "FusionAppLevelObjects/FusionConfirm/fusion-confirm.ts",
  "FusionAppLevelObjects/FusionToast/fusion-toast.ts",
  "FusionComponents/FusionMention/fusion-mention.ts",
  "FusionComponents/FusionSmartPasteButton/fusion-smart-paste-button.ts",
  "FusionComponents/FusionSmartTextArea/fusion-smart-text-area.ts",
  "FusionComponents/FusionUploader/fusion-uploader.ts",
  "FusionComponents/mounted.ts",
  "FusionTemplates/fusion-templates.ts",
  "fusion.ts",
];

function filesUnder(root: string): readonly string[] {
  return readdirSync(root, { recursive: true, encoding: "utf8" })
    .map((file) => file.split(path.sep).join("/"))
    .filter((file) => !file.split("/").some((part) => builtFolders.has(part)))
    .toSorted();
}

test("a TypeScript file in Alis.Reactive.Fusion outside the onboarding tool and the slice scripts is refused by name, and a slice script is not", () => {
  assert.deepEqual(strayTypeScript(["Onboarding/probe.ts", "FusionComponents/FusionRating/FusionRating.onboard.ts", "vendor-contract.d.ts", "FusionComponents/FusionRating/fusion-rating.ts", "FusionComponents/FusionRating/FusionRating.cs"]), [
    "Alis.Reactive.Fusion/FusionComponents/FusionRating/fusion-rating.ts is TypeScript outside the onboarding tool and the slice scripts",
  ]);
  assert.deepEqual(strayTypeScript(["FusionComponents/FusionRating/FusionRating.onboard.ts"]), []);
});

test("Alis.Reactive.Fusion holds no TypeScript outside the onboarding tool and the slice scripts, but the files that stood outside the shape when the rule came", () => {
  assert.deepEqual(strayTypeScript(filesUnder(fusion)), strayTypeScript(runtimeOutsideTheShape));
});

function programFiles(config: string): readonly string[] {
  const parsed = ts.getParsedCommandLineOfConfigFile(config, {}, {
    ...ts.sys,
    onUnRecoverableConfigFileDiagnostic: (diagnostic) => {
      throw new Error(ts.flattenDiagnosticMessageText(diagnostic.messageText, "\n"));
    },
  });
  if (parsed === undefined) throw new Error(config + " parses to no program");
  return parsed.fileNames.map((file) => path.relative(fusion, file).split(path.sep).join("/"));
}

test("Alis.Reactive.Fusion's tsc program takes none of the vendor contract's inputs, so tsc -b checks only the vendor declarations a runtime file imports", () => {
  const runtime = new Set(programFiles(path.join(fusion, "tsconfig.json")));
  assert.deepEqual(programFiles(path.join(fusion, "vendor-contract.tsconfig.json")).filter((file) => runtime.has(file)), []);
});

function namingFusion(file: string, text: string, slices: readonly string[]): readonly string[] {
  return [...(["@syncfusion/", "ej2-"].some((module) => text.includes(module)) ? [file + " names an EJ2 module"] : []), ...slices.filter((slice) => text.includes(slice)).map((slice) => file + " names the Fusion slice " + slice)];
}

test("a runtime file of Alis.Reactive.Assets naming an EJ2 module or a Fusion slice is refused by name, and one naming neither is not", () => {
  assert.deepEqual(namingFusion("runtime/Vendors/listening.ts", 'import "@syncfusion/ej2-grids";\nconst grid = "FusionGrid";\n', ["FusionGrid"]), [
    "runtime/Vendors/listening.ts names an EJ2 module",
    "runtime/Vendors/listening.ts names the Fusion slice FusionGrid",
  ]);
  assert.deepEqual(namingFusion("runtime/Vendors/listening.ts", 'const grid = "Grid";\n', ["FusionGrid"]), []);
});

test("no runtime file of Alis.Reactive.Assets names an EJ2 module or a Fusion slice", () => {
  const runtime = path.join(repository, "Alis.Reactive.Assets", "runtime");
  const found = filesUnder(runtime)
    .filter((file) => [...typeScriptEndings, ".js", ".mjs"].some((ending) => file.endsWith(ending)))
    .flatMap((file) => namingFusion("runtime/" + file, readFileSync(path.join(runtime, file), "utf8"), folders));
  assert.deepEqual(found, []);
});

function ej2Names(table: ContractTable, record: ProbeRecord, owner: Owner): ReadonlySet<string> {
  const declared = [...table.types].filter(([, type]) => type.module === owner.module && type.name === owner.mirror).flatMap(([ref]) => membersOf(table, ref).map((member) => member.name));
  const seen = (record.members.get(owner.module + "|" + owner.mirror) ?? []).map((member) => member.name);
  return new Set([...declared, ...seen]);
}

function foreignDoors(result: SliceModel, names: (owner: Owner) => ReadonlySet<string>): readonly string[] {
  return [result.root, ...result.classes].flatMap((owner) =>
    owner.doors.filter((door) => door.kind !== "Argument" && !names(owner).has(door.js)).map((door) => result.slice + " " + owner.name + "." + door.cs + " writes " + door.js + ", which is no member of EJ2's " + owner.mirror),
  );
}

test("a door whose JavaScript name is no member of its EJ2 object is refused by name, and one whose name is is not", () => {
  const owner: Owner = { name: "FusionRating", module: "@syncfusion/ej2-inputs", mirror: "Rating", doc: "", valueBound: false, evented: false, doors: [{ kind: "Property", owner: "FusionRating", js: "valu", cs: "Value", doc: "", type: { kind: "named", name: "double", args: [], nullable: false }, rowGeneric: false, optional: false }] };
  const result: SliceModel = { slice: "FusionRating", generic: false, partial: false, input: null, root: owner, classes: [], records: [], enums: [], unions: [], verdicts: [] };
  assert.deepEqual(foreignDoors(result, () => new Set(["value"])), ["FusionRating FusionRating.Value writes valu, which is no member of EJ2's Rating"]);
  assert.deepEqual(foreignDoors(result, () => new Set(["valu"])), []);
});

test("every door of every slice writes the JavaScript name of a member EJ2 declares or the probe saw on its object", async () => {
  const found: string[] = [];
  for (const folder of scripted) {
    const { record, result } = await recordedOf(folder);
    found.push(...foreignDoors(result, (owner) => ej2Names(model, record, owner)));
  }
  assert.deepEqual(found, []);
});

function primitiveClashes(written: readonly (readonly [kind: string, primitive: string, where: string])[]): readonly string[] {
  const byKind = new Map<string, Map<string, string>>();
  for (const [kind, primitive, where] of written) {
    const primitives = byKind.get(kind) ?? new Map<string, string>();
    if (!primitives.has(primitive)) primitives.set(primitive, where);
    byKind.set(kind, primitives);
  }
  return [...byKind]
    .filter(([, primitives]) => primitives.size > 1)
    .map(([kind, primitives]) => "a " + kind + " door is written by " + [...primitives].map(([primitive, where]) => primitive + " (" + where + ")").join(" and "));
}

test("a kind of door written by two core primitives is refused by name, and one kind written by one primitive is not", () => {
  assert.deepEqual(primitiveClashes([["Event", "Event", "FusionRating.change"], ["Event", "Listen", "FusionSlider.change"]]), ["a Event door is written by Event (FusionRating.change) and Listen (FusionSlider.change)"]);
  assert.deepEqual(primitiveClashes([["Event", "Event", "FusionRating.change"], ["Event", "Event", "FusionSlider.change"]]), []);
});

test("across every slice each kind of door is written by one core primitive", async () => {
  const written: (readonly [string, string, string])[] = [];
  for (const folder of scripted) {
    const result = await modelOf(folder);
    const rows = coverage(result).split("\n").slice(1).map((row) => row.split("\t"));
    for (const [index, verdict] of result.verdicts.entries()) {
      if (verdict.kind === "skip" || verdict.kind === "overloads") continue;
      written.push([verdict.kind, (rows[index]?.[3] ?? "").split("<")[0] ?? "", folder + "." + verdict.js]);
    }
  }
  assert.deepEqual(primitiveClashes(written), []);
});
