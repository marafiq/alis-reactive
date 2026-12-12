import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { readdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import ts from "typescript";
import { scriptEnding, sliceOf, type SliceFacts } from "./facts.ts";
import { merged, ownerOf, parked, placed, type Owner } from "./publicapi.ts";
import { recordRows, type Call, type RecordInput } from "./record.ts";
import { exitCode, lines, placeBuildErrors, type Outcome } from "./report.ts";
import { components, repository } from "./repository.ts";
import { withoutSlices } from "./unenforced.ts";

const rating: SliceFacts = {
  root: { module: "@syncfusion/ej2-inputs", name: "Rating", global: "ej.inputs.Rating" },
  summary: "A rating.",
  generic: null,
  html: "<input id=\"subject\" />",
  options: {},
  gestures: {},
};
const ratingScript = path.join(components, "FusionRating", "FusionRating" + scriptEnding);
const folder = import.meta.dirname;
const scriptEndings = [".ts", ".mts", ".cts", ".mjs", ".cjs", ".js"];
const scriptsIn = (root: string, kept: (file: string) => boolean): readonly string[] =>
  readdirSync(root, { recursive: true, encoding: "utf8" })
    .filter(kept)
    .map((file) => path.join(root, file))
    .toSorted();
const toolFiles = scriptsIn(folder, (file) => scriptEndings.some((ending) => file.endsWith(ending)));
const sliceScripts = scriptsIn(components, (file) => file.endsWith(scriptEnding));
const modules = readdirSync(folder)
  .filter((file) => file.endsWith(".ts"))
  .toSorted();
const effects = new Set(["node:fs", "node:child_process", "node:module", "node:http", "playwright-core"]);
const regularExpressionExceptions: readonly (readonly [string, string])[] = [
  ["Alis.Reactive.Fusion/Onboarding/docs.ts", String.raw`/\{@link\s+([^}\s]+)[^}]*\}/g`],
  ["Alis.Reactive.Fusion/Onboarding/docs.ts", "/<[^>]+>/g"],
  ["Alis.Reactive.Fusion/Onboarding/docs.ts", String.raw`/\s+/g`],
  ["Alis.Reactive.Fusion/Onboarding/docs.ts", String.raw`/^.*?[.!?](\s|$)/`],
];

interface Imported {
  readonly target: string;
  readonly runtime: boolean;
  readonly names: readonly string[];
}

interface Parsed {
  readonly imports: readonly Imported[];
  readonly exports: readonly string[];
  readonly process: boolean;
}

const parsedFiles = new Map<string, Parsed>();

function parsed(file: string): Parsed {
  const known = parsedFiles.get(file);
  if (known !== undefined) return known;
  const source = ts.createSourceFile(file, readFileSync(file, "utf8"), ts.ScriptTarget.Latest, true);
  const imports: Imported[] = [];
  const exports: string[] = [];
  let usesProcess = false;
  const add = (specifier: ts.Expression | undefined, runtime: boolean, names: readonly string[]): void => {
    if (specifier === undefined || !ts.isStringLiteral(specifier)) return;
    imports.push({ target: specifier.text.startsWith(".") ? path.resolve(path.dirname(file), specifier.text) : specifier.text, runtime, names });
  };
  const visit = (node: ts.Node): void => {
    if (ts.isImportDeclaration(node)) {
      const bindings = node.importClause?.namedBindings;
      const named = bindings === undefined ? [] : ts.isNamespaceImport(bindings) ? ["*"] : bindings.elements.map((element) => (element.propertyName ?? element.name).text);
      add(node.moduleSpecifier, node.importClause?.phaseModifier !== ts.SyntaxKind.TypeKeyword, [...(node.importClause?.name === undefined ? [] : ["default"]), ...named]);
    }
    if (ts.isExportDeclaration(node)) {
      const names = node.exportClause === undefined || ts.isNamespaceExport(node.exportClause) ? ["*"] : node.exportClause.elements.map((element) => (element.propertyName ?? element.name).text);
      if (node.moduleSpecifier === undefined) exports.push(...names);
      else add(node.moduleSpecifier, !node.isTypeOnly, names);
    }
    if (ts.isExportAssignment(node)) exports.push("default");
    if (ts.isCallExpression(node) && node.expression.kind === ts.SyntaxKind.ImportKeyword) {
      const declaration = ts.isAwaitExpression(node.parent) && ts.isVariableDeclaration(node.parent.parent) ? node.parent.parent : undefined;
      const names = declaration !== undefined && ts.isObjectBindingPattern(declaration.name) ? declaration.name.elements.map((element) => (element.propertyName ?? element.name).getText(source)) : ["*"];
      add(node.arguments[0], true, names);
    }
    if (ts.isIdentifier(node) && node.text === "process" && !(ts.isPropertyAccessExpression(node.parent) && node.parent.name === node)) usesProcess = true;
    ts.forEachChild(node, visit);
  };
  visit(source);
  for (const statement of source.statements) {
    const modifiers = ts.canHaveModifiers(statement) ? (ts.getModifiers(statement) ?? []) : [];
    if (!modifiers.some((modifier) => modifier.kind === ts.SyntaxKind.ExportKeyword)) continue;
    if (modifiers.some((modifier) => modifier.kind === ts.SyntaxKind.DefaultKeyword)) exports.push("default");
    else if (ts.isVariableStatement(statement)) exports.push(...statement.declarationList.declarations.map((declaration) => declaration.name.getText(source)));
    else if (ts.isFunctionDeclaration(statement) || ts.isClassDeclaration(statement) || ts.isInterfaceDeclaration(statement) || ts.isTypeAliasDeclaration(statement) || ts.isEnumDeclaration(statement)) {
      exports.push(statement.name?.text ?? "default");
    }
  }
  const result = { imports, exports, process: usesProcess };
  parsedFiles.set(file, result);
  return result;
}

function reached(file: string, runtimeOnly: boolean, seen: Set<string> = new Set<string>()): ReadonlySet<string> {
  seen.add(file);
  for (const imported of parsed(file).imports) {
    if ((runtimeOnly && !imported.runtime) || !path.isAbsolute(imported.target) || seen.has(imported.target)) continue;
    reached(imported.target, runtimeOnly, seen);
  }
  return seen;
}

function regularExpressionsIn(file: string, text: string): readonly (readonly [string, string])[] {
  const source = ts.createSourceFile(file, text, ts.ScriptTarget.Latest, true);
  const found: (readonly [string, string])[] = [];
  const visit = (node: ts.Node): void => {
    if (node.kind === ts.SyntaxKind.RegularExpressionLiteral || (ts.isIdentifier(node) && node.text === "RegExp")) found.push([file, node.getText(source)]);
    ts.forEachChild(node, visit);
  };
  visit(source);
  return found;
}

test("a slice script holding a key SliceFacts lacks is refused by that key, and the same facts without it are a slice", () => {
  assert.deepEqual(sliceOf(ratingScript, { ...rating, colour: "red" } as SliceFacts), { kind: "refused", slice: "FusionRating", reason: "its script holds colour, no key of SliceFacts" });
  assert.equal(sliceOf(ratingScript, rating).kind, "slice");
});

test("an arguments entry is parsed once into a C# type, and a text that is no C# type is refused by its key", () => {
  assert.deepEqual(sliceOf(ratingScript, { ...rating, arguments: { Fields: "FusionRatingFields<TRow" } }), {
    kind: "refused",
    slice: "FusionRating",
    reason: "its script's arguments map Fields to FusionRatingFields<TRow, which is no C# type",
  });
  const parsedSlice = sliceOf(ratingScript, { ...rating, arguments: { Fields: "FusionRatingFields<TRow, IReadOnlyList<int?>>" } });
  assert.deepEqual(parsedSlice.kind === "slice" ? [...parsedSlice.config.argumentTypes] : [], [
    [
      "Fields",
      {
        kind: "named",
        name: "FusionRatingFields",
        args: [
          { kind: "named", name: "TRow", args: [], nullable: false },
          { kind: "named", name: "IReadOnlyList", args: [{ kind: "named", name: "int", args: [], nullable: true }], nullable: false },
        ],
        nullable: false,
      },
    ],
  ]);
});

test("a slice is named Fusion and its root's name, and its script stands in a folder of that name", () => {
  assert.deepEqual(sliceOf(ratingScript, { ...rating, root: { ...rating.root, name: "Slider" } }), {
    kind: "refused",
    slice: "FusionRating",
    reason: "its script states the root Slider, so its name is FusionSlider",
  });
  assert.deepEqual(sliceOf(path.join(components, "FusionSlider", "FusionRating" + scriptEnding), rating), {
    kind: "refused",
    slice: "FusionRating",
    reason: "its script stands in the folder FusionSlider",
  });
});

test("a run whose slice is refused prints the refusal, ends on the count line and exits 1", () => {
  const run = spawnSync(process.execPath, [path.join(import.meta.dirname, "fixtures", "FusionMisnamed", "FusionMisnamed" + scriptEnding), "--from-records"], { encoding: "utf8" });
  assert.equal(run.stdout, "FusionMisnamed refused: its script states the root Rating, so its name is FusionRating\n0 of 1 slices onboarded, 0 without a slice script, 1 refused\n");
  assert.equal(run.status, 1);
});

test("a run whose slice names a hand part its folder lacks refuses it before its probe and exits 1", () => {
  const run = spawnSync(process.execPath, [path.join(import.meta.dirname, "fixtures", "FusionHanded", "FusionHanded" + scriptEnding), "--from-records"], { encoding: "utf8" });
  assert.equal(run.stdout, "FusionHanded refused: its hand part FusionHanded.Input.cs is no file of its folder\n0 of 1 slices onboarded, 0 without a slice script, 1 refused\n");
  assert.equal(run.status, 1);
});

test("the count line comes last, and a run exits 1 while a slice is refused or a build error stands outside every slice", () => {
  const outcomes: readonly Outcome[] = [
    { kind: "onboarded", slice: "FusionRating", summary: "FusionRating: 87 doors" },
    { kind: "onboarded", slice: "FusionSlider", summary: "FusionSlider: 107 doors" },
  ];
  const census = { folders: 51, withoutScript: 49 };
  const clean = placeBuildErrors(outcomes, ["Build succeeded."]);
  assert.deepEqual(lines(clean, census), ["FusionRating: 87 doors", "FusionSlider: 107 doors", "2 of 51 slices onboarded, 49 without a slice script, 0 refused"]);
  assert.equal(exitCode(clean), 0);
  const inSlider = "/r/Alis.Reactive.Fusion/FusionComponents/FusionSlider/FusionSlider.cs(4,2): error ALIS016: Value is no member";
  const refused = placeBuildErrors(outcomes, [inSlider, inSlider]);
  assert.deepEqual(lines(refused, census), ["FusionRating: 87 doors", "FusionSlider refused: the build reports " + inSlider, "1 of 51 slices onboarded, 49 without a slice script, 1 refused"]);
  assert.equal(exitCode(refused), 1);
  const outside = "/r/Alis.Reactive.Fusion/FusionData.cs(1,1): error CS0246: Row is no type";
  const unplaced = placeBuildErrors(outcomes, [outside]);
  assert.deepEqual(lines(unplaced, census), ["FusionRating: 87 doors", "FusionSlider: 107 doors", "the build, outside a slice of this run: " + outside, "2 of 51 slices onboarded, 49 without a slice script, 0 refused"]);
  assert.equal(exitCode(unplaced), 1);
});

test("the unenforced list loses each slice onboarded, keeps its braces for two or more, and its section goes with the last", () => {
  const rest = "[FusionComponents/FusionComponent.cs]\nrule = none\n";
  const listed = (header: string): string => "[*.cs]\nx = 1\n\n" + header + "\nrule = none\n\n" + rest;
  assert.equal(withoutSlices(listed("[FusionComponents/{FusionA,FusionB,FusionC}/**.cs]"), ["FusionA"]), listed("[FusionComponents/{FusionB,FusionC}/**.cs]"));
  assert.equal(withoutSlices(listed("[FusionComponents/{FusionB,FusionC}/**.cs]"), ["FusionB"]), listed("[FusionComponents/FusionC/**.cs]"));
  assert.equal(withoutSlices(listed("[FusionComponents/FusionC/**.cs]"), ["FusionC"]), "[*.cs]\nx = 1\n\n" + rest);
});

test("a public API line belongs to the slice its type's name begins with, unless a hand-written file of the slice declares that type", () => {
  const owners: readonly Owner[] = [{ slice: "FusionRating", handWritten: ["FusionRatingHtml"] }];
  assert.equal(ownerOf("Alis.Reactive.Fusion.FusionComponents.FusionRating.Value.get -> int", owners), "FusionRating");
  assert.equal(ownerOf("static Alis.Reactive.Fusion.FusionComponents.FusionRatingHtml.Rating() -> void", owners), "");
  assert.equal(ownerOf("Alis.Reactive.Fusion.FusionComponents.FusionSlider.Value.get -> int", owners), "");
});

test("a public API line belongs to the slice of the repository whose name is the longest its type's name begins with, and the format's lines merge for the slices of the run alone", () => {
  const owners: readonly Owner[] = [
    { slice: "FusionDocumentEditor", handWritten: ["FusionDocumentEditorHtml"] },
    { slice: "FusionDocumentEditorContainer", handWritten: ["FusionDocumentEditorContainerHtml"] },
  ];
  const container = "Alis.Reactive.Fusion.FusionComponents.FusionDocumentEditorContainer.ContentChange.get -> int";
  const helper = "static Alis.Reactive.Fusion.FusionComponents.FusionDocumentEditorContainerHtml.FusionDocumentEditorContainer<TModel>(this System.Web.Mvc.HtmlHelper<TModel>! html) -> void";
  const editor = "Alis.Reactive.Fusion.FusionComponents.FusionDocumentEditor.ContentChange.get -> int";
  assert.equal(ownerOf(container, owners), "FusionDocumentEditorContainer");
  assert.equal(ownerOf(helper, owners), "");
  assert.equal(ownerOf(editor, owners), "FusionDocumentEditor");
  assert.deepEqual(merged(["A", container, helper, editor], ["A"], owners, ["FusionDocumentEditor"]), ["A", editor]);
});

test("a line the format wrote for a slice enters the other host's file after the nearest line both files hold", () => {
  const owners: readonly Owner[] = [{ slice: "FusionRating", handWritten: [] }];
  const line = "Alis.Reactive.Fusion.FusionComponents.FusionRating.Value.get -> int";
  assert.deepEqual(merged(["A", "B", line, "C"], ["A", "C"], owners, ["FusionRating"]), ["A", line, "C"]);
  assert.deepEqual(merged([line, "C"], ["C"], owners, ["FusionRating"]), [line, "C"]);
});

test("while the format runs, each line outside the run stands in the shipped file and the unshipped file holds the header alone", () => {
  const owners: readonly Owner[] = [{ slice: "FusionRating", handWritten: ["FusionRatingHtml"] }];
  const shipped = "Alis.Reactive.Fusion.FusionComponents.FusionSlider.Min.get -> int";
  const slider = "Alis.Reactive.Fusion.FusionComponents.FusionSlider.Value.get -> int";
  const rating = "Alis.Reactive.Fusion.FusionComponents.FusionRating.Value.get -> int";
  const helper = "static Alis.Reactive.Fusion.FusionComponents.FusionRatingHtml.FusionRating() -> void";
  assert.deepEqual(parked(["#nullable enable", shipped], ["#nullable enable", slider, rating, helper], owners, ["FusionRating"]), {
    shipped: ["#nullable enable", shipped, slider, helper],
    unshipped: ["#nullable enable"],
  });
});

test("a line the format wrote enters its host's file before the first standing line that sorts after it, by OrdinalIgnoreCase and then Ordinal, as the format's fixer inserts it", () => {
  const standing = ["#nullable enable", "Alpha", "Delta", "static Beta", "Charlie"];
  assert.deepEqual(placed(standing, ["Zulu", "Echo", "Bravo", "alpha", "beta"]), ["#nullable enable", "Alpha", "alpha", "beta", "Bravo", "Delta", "Echo", "static Beta", "Charlie", "Zulu"]);
});

test("a regular expression is found in a TypeScript file by its syntax, and a string that looks like one is not", () => {
  assert.deepEqual(regularExpressionsIn("planted.ts", "const pattern = /^a+$/;\nconst built = new RegExp(\"b\");\n"), [
    ["planted.ts", "/^a+$/"],
    ["planted.ts", "RegExp"],
  ]);
  assert.deepEqual(regularExpressionsIn("accepted.ts", "const text = \"/^a+$/\";\n"), []);
});

test("each regular expression of the onboarding tool, its fixtures and every slice script is an exception on the list, five at most and all in docs.ts", () => {
  const found = [...toolFiles, ...sliceScripts].flatMap((file) => regularExpressionsIn(path.relative(repository, file), readFileSync(file, "utf8")));
  assert.deepEqual(found, regularExpressionExceptions);
  assert.equal(regularExpressionExceptions.length <= 5, true);
  assert.deepEqual([...new Set(regularExpressionExceptions.map(([module]) => module))], ["Alis.Reactive.Fusion/Onboarding/docs.ts"]);
});

test("every export of a module is imported by a module, a test, a fixture or a slice script", () => {
  const imported = new Set([...toolFiles, ...sliceScripts].flatMap((file) => parsed(file).imports.flatMap((each) => each.names.map((name) => each.target + "|" + name))));
  const unimported = modules.flatMap((module) => {
    const file = path.join(folder, module);
    return imported.has(file + "|*") ? [] : parsed(file).exports.filter((name) => !imported.has(file + "|" + name)).map((name) => module + ": " + name);
  });
  assert.deepEqual(unimported, []);
});

test("only the modules that build, write, spawn or open a browser reach node:fs, node:child_process, node:module, node:http, playwright-core or process, directly or through an import", () => {
  const reaching = modules
    .filter((module) => !module.endsWith(".test.ts"))
    .filter((module) => [...reached(path.join(folder, module), true)].some((file) => parsed(file).process || parsed(file).imports.some((each) => each.runtime && effects.has(each.target))));
  assert.deepEqual(reaching, ["build.ts", "contract.ts", "declaration-file.ts", "onboard-all.ts", "onboard.ts", "page.ts", "probe.ts", "publicapi.ts", "slice.ts", "unenforced.ts"]);
});

test("no module generate.ts reaches imports emit.ts, so no decision reads emitted text", () => {
  const emit = path.join(folder, "emit.ts");
  const importers = [...reached(path.join(folder, "generate.ts"), false)].filter((file) => parsed(file).imports.some((each) => each.target === emit)).map((file) => path.relative(folder, file));
  assert.deepEqual(importers, []);
});

test("a record does not depend on the order EJ2 raised its events in, nor on the order of a payload's keys", () => {
  const click = (keys: readonly string[]): Call => ({ name: "clicked", value: { type: "object", members: Object.fromEntries(keys.map((key) => [key, { type: key === "index" ? "number" : "string" }])) }, rest: [] });
  const input = (seen: readonly Call[]): RecordInput => ({
    ej2: "33.1.47",
    root: { module: "@syncfusion/ej2-inputs", name: "Rating" },
    watched: [
      { name: "clicked", target: { module: "@syncfusion/ej2-inputs", mirror: "Rating.clicked", named: false } },
      { name: "created", target: { module: "@syncfusion/ej2-inputs", mirror: "Rating.created", named: false } },
    ],
    seen,
    input: "",
    reads: [],
    takesNull: [],
    fluent: [],
    answersNull: [],
  });
  const created: Call = { name: "created", value: { type: "null" }, rest: [{ type: "event:MouseEvent" }] };
  const inOrder = recordRows(input([click(["index", "label"]), created, click(["index", "name"])]));
  assert.deepEqual(recordRows(input([click(["name", "index"]), created, click(["label", "index"])])), inOrder);
  assert.deepEqual(inOrder, [
    "probe\t1\t33.1.47",
    "observed\tclicked",
    "argument\tclicked\t0\tobject\tfalse",
    "observed\tcreated",
    "argument\tcreated\t1\tevent:MouseEvent\tfalse",
    "type\t@syncfusion/ej2-inputs\tRating.clicked",
    "member\t@syncfusion/ej2-inputs\tRating.clicked\tindex\tproperty\tfalse\tfalse\tfalse\tnumber",
    "member\t@syncfusion/ej2-inputs\tRating.clicked\tlabel\tproperty\ttrue\tfalse\tfalse\tstring",
    "member\t@syncfusion/ej2-inputs\tRating.clicked\tname\tproperty\ttrue\tfalse\tfalse\tstring",
    "type\t@syncfusion/ej2-inputs\tRating.created",
  ]);
});

test("a type only the probe describes is named under its slice's EJ2 class, once, so no two slices' records describe one type", () => {
  const module = "@syncfusion/ej2-calendars";
  const payload = (key: string, member: string, type: string): Call => ({ name: key, value: { type: "object", members: { model: { type: "object", members: { [member]: { type } } } } }, rest: [] });
  const rows = recordRows({
    ej2: "33.1.47",
    root: { module, name: "DatePicker" },
    watched: [
      { name: "focus", target: { module, mirror: "FocusEventArgs", named: true } },
      { name: "close", target: { module, mirror: "DatePicker.close", named: false } },
    ],
    seen: [payload("focus", "cssClass", "null"), payload("close", "width", "string")],
    input: "",
    reads: [],
    takesNull: [],
    fluent: [],
    answersNull: [],
  });
  assert.deepEqual(rows, [
    "probe\t1\t33.1.47",
    "observed\tfocus",
    "argument\tfocus\t0\tobject\tfalse",
    "observed\tclose",
    "argument\tclose\t0\tobject\tfalse",
    "member\t@syncfusion/ej2-calendars\tFocusEventArgs\tmodel\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\t@syncfusion/ej2-calendars\tDatePicker.FocusEventArgs.model",
    "member\t@syncfusion/ej2-calendars\tDatePicker.FocusEventArgs.model\tcssClass\tproperty\tfalse\ttrue\tfalse\tnull",
    "type\t@syncfusion/ej2-calendars\tDatePicker.close",
    "member\t@syncfusion/ej2-calendars\tDatePicker.close\tmodel\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\t@syncfusion/ej2-calendars\tDatePicker.close.model",
    "member\t@syncfusion/ej2-calendars\tDatePicker.close.model\twidth\tproperty\tfalse\tfalse\tfalse\tstring",
  ]);
});
