import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { readdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import ts from "typescript";
import { factKeys, scriptEnding, sliceOf, type SliceFacts } from "./facts.ts";
import { merged, ownerOf, type Owner } from "./publicapi.ts";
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

function regularExpressionsIn(file: string, text: string): readonly string[] {
  const source = ts.createSourceFile(file, text, ts.ScriptTarget.Latest, true);
  const found: string[] = [];
  const visit = (node: ts.Node): void => {
    if (node.kind === ts.SyntaxKind.RegularExpressionLiteral || (ts.isIdentifier(node) && node.text === "RegExp")) found.push(file + ": " + node.getText(source));
    ts.forEachChild(node, visit);
  };
  visit(source);
  return found;
}

test("a slice script holding a key SliceFacts lacks is refused by that key, and the same facts without it are a slice", () => {
  assert.deepEqual(sliceOf(ratingScript, { ...rating, colour: "red" } as SliceFacts), { kind: "refused", slice: "FusionRating", reason: "its script holds colour, no key of SliceFacts" });
  assert.equal(sliceOf(ratingScript, rating).kind, "slice");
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

test("a line the format wrote for a slice enters the other host's file after the nearest line both files hold", () => {
  const owners: readonly Owner[] = [{ slice: "FusionRating", handWritten: [] }];
  const line = "Alis.Reactive.Fusion.FusionComponents.FusionRating.Value.get -> int";
  assert.deepEqual(merged(["A", "B", line, "C"], ["A", "C"], owners), ["A", line, "C"]);
  assert.deepEqual(merged([line, "C"], ["C"], owners), [line, "C"]);
});

test("a regular expression is found in a TypeScript file by its syntax, and a string that looks like one is not", () => {
  assert.deepEqual(regularExpressionsIn("planted.ts", "const pattern = /^a+$/;\nconst built = new RegExp(\"b\");\n"), ["planted.ts: /^a+$/", "planted.ts: RegExp"]);
  assert.deepEqual(regularExpressionsIn("accepted.ts", "const text = \"/^a+$/\";\n"), []);
});

test("no TypeScript file of the onboarding tool, its fixtures or a slice script holds a regular expression", () => {
  const typed = (file: string): boolean => file.endsWith(".ts") || file.endsWith(".d.mts");
  const files = [
    ...readdirSync(import.meta.dirname, { recursive: true, encoding: "utf8" }).filter(typed).map((file) => path.join(import.meta.dirname, file)),
    ...readdirSync(components, { recursive: true, encoding: "utf8" }).filter((file) => file.endsWith(scriptEnding)).map((file) => path.join(components, file)),
  ];
  assert.deepEqual(files.flatMap((file) => regularExpressionsIn(path.relative(repository, file), readFileSync(file, "utf8"))), []);
});

test("every key of SliceFacts is a row of SKILL.md's keys table, and every row a key", () => {
  const rows = readFileSync(path.join(repository, ".claude", "skills", "onboard-component", "SKILL.md"), "utf8")
    .split("\n")
    .filter((line) => line.startsWith("| `"))
    .map((line) => line.split("`")[1] ?? "")
    .filter((cell) => !cell.includes("."));
  assert.deepEqual(rows.toSorted(), factKeys.toSorted());
});

test("a record does not depend on the order EJ2 raised its events in, nor on the order of a payload's keys", () => {
  const click = (keys: readonly string[]): Call => ({ name: "clicked", value: { type: "object", members: Object.fromEntries(keys.map((key) => [key, { type: key === "index" ? "number" : "string" }])) }, rest: [] });
  const input = (seen: readonly Call[]): RecordInput => ({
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
  });
  const created: Call = { name: "created", value: { type: "null" }, rest: [{ type: "event:MouseEvent" }] };
  const inOrder = recordRows(input([click(["index", "label"]), created, click(["index", "name"])]));
  assert.deepEqual(recordRows(input([click(["name", "index"]), created, click(["label", "index"])])), inOrder);
  assert.deepEqual(inOrder, [
    "probe\t1",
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
