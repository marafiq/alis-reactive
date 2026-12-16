import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import path from "node:path";
import { test } from "node:test";
import { pathToFileURL } from "node:url";
import { returnsProblems, scalarCalls } from "./checks.ts";
import { answeredNothing, describe, exportedNames, licenseNotice, missingLiterals, seededRows, templateAnswer } from "./describe.ts";
import { summary } from "./docs.ts";
import { ROW_OPTIONS, TWIN } from "./ej2.ts";
import { contractTable } from "./contract.ts";
import { coverage, declaration } from "./emit.ts";
import { heldUpload, scriptEnding, sliceOf, type GenerateConfig, type SliceConfig, type SliceFacts } from "./facts.ts";
import { generate } from "./generate.ts";
import type { SliceModel } from "./ir.ts";
import { camel, enumMember } from "./names.ts";
import { pagesAtOnce, sideBySide, unpinnedOutcomes } from "./onboard.ts";
import { answerOf, launch, openPage } from "./page.ts";
import { ended, onBrowsers, performed, probedAlone, probeOf, probeSlice, setupOf, watchedOf } from "./probe.ts";
import { skipTexts } from "./reasons.ts";
import { filesProblems, readRecord, recordRows, takesNullProblems, unraisedProblems, type Call, type RecordInput } from "./record.ts";
import { components, repository, work } from "./repository.ts";
import { scenesOf, type Scene } from "./scenes.ts";
import { SETTLE, settled } from "./settle.ts";
import { integer } from "./shapes.ts";
import { scriptedSpeech } from "./speech.ts";
import { parseTable } from "./table.ts";

type Cell = string | number | boolean;

interface MemberFlags {
  readonly optional?: boolean;
  readonly readsNull?: boolean;
  readonly writesNull?: boolean;
  readonly callable?: boolean;
  readonly hidden?: boolean;
  readonly deprecated?: boolean;
  readonly typeText?: string;
}

interface Table {
  readonly type: (id: string, name: string, kind?: string) => string;
  readonly member: (owner: string, name: string, kind?: string, flags?: MemberFlags) => string;
  readonly holds: (owner: string, slot: string, kind: string, ref?: string, text?: string, ordinal?: number) => string;
  readonly signature: (owner: string, mode?: string) => string;
  readonly parameter: (signature: string, name: string, position: number, optional?: boolean, typeText?: string) => string;
  readonly row: (...columns: readonly Cell[]) => void;
}

const held: string[] = [];
const invariant = (line: string, body: () => void | Promise<void>): void => {
  held.push(line);
  test(line, body);
};

function gauge(build: (t: Table) => unknown, probe = "probe\t1\t33.1.47", extra: Partial<GenerateConfig> = {}): SliceModel {
  const rows: (readonly Cell[])[] = [["type", "api:Gauge", "api", "Gauge", "interface", "Gauge"]];
  const table: Table = {
    type: (id, name, kind = "interface") => {
      rows.push(["type", id, "api", name, kind, name]);
      return id;
    },
    member: (owner, name, kind = "property", flags = {}) => {
      const id = owner + "." + name;
      rows.push(["member", id, owner, name, kind, flags.optional === true, flags.readsNull === true, flags.writesNull === true, flags.callable === true]);
      if (flags.hidden === true || flags.deprecated === true || flags.typeText !== undefined) rows.push(["documented", id, "", flags.hidden === true, flags.deprecated === true, flags.typeText ?? ""]);
      return id;
    },
    holds: (owner, slot, kind, ref = "", text = "", ordinal = 0) => {
      const id = owner + "/" + slot + "/" + String(ordinal);
      rows.push(["holds", id, "member", owner, slot, ordinal, kind, ref, text]);
      return id;
    },
    signature: (owner, mode = "none") => {
      const id = owner + "/s" + String(rows.length);
      rows.push(["signature", id, "member", owner, 0, mode, false, false]);
      return id;
    },
    parameter: (signature, name, position, optional = false, typeText = "") => {
      const id = signature + "/p" + String(position);
      rows.push(["parameter", id, signature, position, optional, false]);
      rows.push(["parameter-name", id, name, typeText]);
      return id;
    },
    row: (...columns) => {
      rows.push(columns);
    },
  };
  build(table);
  const model = parseTable(rows.map((row) => row.join("\t")).join("\n"));
  return generate(model, { slice: "FusionGauge", root: { module: "api", name: "Gauge" }, summary: "A gauge.", generic: null, input: null, ...extra }, readRecord(probe, "33.1.47"));
}

function extracted(source: readonly string[], packages: Readonly<Record<string, readonly string[]>>): string {
  mkdirSync(work, { recursive: true });
  const folder = mkdtempSync(path.join(work, "extracted-"));
  try {
    const declared = Object.keys(packages).map((name) => "node_modules/" + name + "/index.d.ts");
    writeFileSync(path.join(folder, "tsconfig.json"), JSON.stringify({ compilerOptions: { lib: ["ES5"], types: [], strict: true, noEmit: true }, files: ["api.ts", ...declared] }));
    writeFileSync(path.join(folder, "api.ts"), source.join("\n") + "\n");
    for (const [name, lines] of Object.entries(packages)) {
      mkdirSync(path.join(folder, "node_modules", name), { recursive: true });
      writeFileSync(path.join(folder, "node_modules", name, "index.d.ts"), lines.join("\n") + "\n");
    }
    execFileSync(process.execPath, [path.join(repository, "Alis.Reactive.Analyzers", "Vendors", "vendor-contract.mjs"), path.join(folder, "tsconfig.json"), path.join(folder, "contract.tsv"), "--onboarding"]);
    return readFileSync(path.join(folder, "contract.tsv"), "utf8");
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}

const lines = (result: SliceModel): readonly string[] =>
  declaration(result)
    .split("\n")
    .map((line) => line.trim())
    .filter((line) => line.startsWith("public ") && line.includes(" => "));

const skipped = (result: SliceModel, name: string): string | undefined =>
  coverage(result)
    .split("\n")
    .map((row) => row.split("\t"))
    .find((row) => row[1] === name && row[2] === "skip")?.[3];

const unfound = (text: string, parts: readonly string[]): readonly string[] => {
  let from = 0;
  return parts.filter((part) => {
    const at = text.indexOf(part, from);
    if (at < 0) return true;
    from = at + part.length;
    return false;
  });
};

invariant("A member EJ2 marks @hidden, @private or @deprecated, or a member of PLUMBING, gets no door and a coverage line that names why, a mark on a class hiding its base's member of that name.", () => {
  const result = gauge((t) => {
    t.holds(t.member("api:Gauge", "appendTo", "method"), "read", "other", "", "void");
    t.holds(t.member("api:Gauge", "secret", "property", { hidden: true }), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "old", "property", { deprecated: true }), "read", "other", "", "string");
  });
  assert.deepEqual([skipped(result, "appendTo"), skipped(result, "secret"), skipped(result, "old")], ["EJ2 base plumbing", "@hidden", "@deprecated"]);
  const table = extracted(
    [
      "export declare class Base {",
      "  refresh(): void;",
      "  render(): void;",
      "}",
      "",
      "export declare class Gauge extends Base {",
      "  /** @private */",
      "  render(): void;",
      "  /** @private */",
      "  pending: string;",
      "  label: string;",
      "}",
    ],
    {},
  );
  const marked = generate(parseTable(table), { slice: "FusionGauge", root: { module: "api", name: "Gauge" }, summary: "A gauge.", generic: null });
  assert.deepEqual(lines(marked), ["public Property<string> Label => Property<string>();", "public void Refresh() => Method();"]);
  assert.deepEqual([skipped(marked, "pending"), skipped(marked, "render")], ["@private", "@private"]);
});

invariant("A member the probe saw reads null where its declaration reads null, as one EJ2 declares unknown or any does, though the probe saw no null.", () => {
  const table = extracted(["export declare class Visibility {", "  select: (args: SelectArgs) => void;", "}", "", "export interface SelectArgs {", "  internalProperties?: unknown;", "  label?: any;", "  settings?: Object;", "  caption?: string;", "}"], {});
  const probe = [
    "probe\t1\t33.1.47",
    "observed\tselect",
    "argument\tselect\t0\tobject\tfalse",
    "member\tapi\tSelectArgs\tcaption\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tSelectArgs\tinternalProperties\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.SelectArgs.internalProperties",
    "plain\tapi\tVisibility.SelectArgs.internalProperties",
    "member\tapi\tVisibility.SelectArgs.internalProperties\tlocale\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tSelectArgs\tlabel\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tSelectArgs\tsettings\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.SelectArgs.settings",
    "plain\tapi\tVisibility.SelectArgs.settings",
    "member\tapi\tVisibility.SelectArgs.settings\tlocale\tproperty\tfalse\tfalse\tfalse\tstring",
  ].join("\n");
  const result = generate(parseTable(table), { slice: "FusionVisibility", root: { module: "api", name: "Visibility" }, summary: "Visibility.", generic: null }, readRecord(probe, "33.1.47"));
  assert.deepEqual(lines(result).filter((line) => !line.includes("Locale")), [
    "public Event<SelectArgs> Select => Event<SelectArgs>();",
    "public Property<string> Caption => Property<string>(optional: true);",
    "public SelectArgsInternalProperties InternalProperties => LiveObject<SelectArgsInternalProperties>(optional: true, nullable: true);",
    "public Property<string?> Label => Property<string?>(optional: true);",
    "public SelectArgsSettings Settings => LiveObject<SelectArgsSettings>(optional: true);",
  ]);
});

invariant("A member the probe saw keeps its door where EJ2 declares it public on its declared owner, on a class of its object's recorded chain or on an object type the last property of a chain's recorded path declares, each property of the path public and not @hidden on a type the step before it names, or where its object was recorded plain and is typed as no EJ2 class; it gets none where that declaration is @hidden or none stands.", () => {
  const table = extracted(
    [
      "export declare class Visibility {",
      "  change: (state: VisibilityState | string) => void;",
      "  select: (args: SelectArgs) => void;",
      "}",
      "",
      "export interface SelectArgs {",
      "  index: number;",
      "}",
      "",
      "export declare class VisibilityState {",
      "  private draftLabel: string;",
      "  protected pendingLabel: string;",
      "  /** @hidden */",
      "  public internalLabel: string;",
      "  public currentLabel: string;",
      "  public details: object;",
      "  public filterModel: object;",
      "  public model: Object;",
      "  public handle: object;",
      "  public column: object;",
      "  public draftColumn: object;",
      "  public field: object;",
      "  public pendingColumn: object;",
      "}",
    ],
    {
      "@syncfusion/ej2-grids": ["export declare class CheckBoxFilterBase {", "  private searchHandler;", "  searchBox: string;", "}"],
      "@syncfusion/ej2-calendars": ["export declare class DatePicker {", "  private inputWrapper;", "  /** @hidden */", "  today: string;", "  enabled: boolean;", "}"],
      "@syncfusion/ej2-kanban": [
        "export declare class Kanban {",
        "  private pendingColumns;",
        "  columns: ColumnsModel[];",
        "  /** @hidden */",
        "  draftColumns: ColumnsModel[];",
        "  dialogSettings: DialogSettingsModel;",
        "}",
        "export interface ColumnsModel {",
        "  headerText?: string;",
        "  keyField?: string;",
        "  allowDrag?: boolean;",
        "  /** @hidden */",
        "  internalKey?: string;",
        "}",
        "export interface DialogSettingsModel {",
        "  fields?: DialogFieldsModel[];",
        "}",
        "export interface DialogFieldsModel {",
        "  text?: string;",
        "}",
      ],
    },
  );
  const probe = [
    "probe\t1\t33.1.47",
    "observed\tchange",
    "argument\tchange\t0\tobject\tfalse",
    "observed\tselect",
    "argument\tselect\t0\tobject\tfalse",
    "type\tapi\tVisibility.change",
    "plain\tapi\tVisibility.change",
    "member\tapi\tVisibility.change\tcolumn\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.change.column",
    "chain\tapi\tVisibility.change.column\tkanban.Kanban.columns base.ChildProperty",
    "member\tapi\tVisibility.change.column\theaderText\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change.column\tinternalKey\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change.column\tparentKey\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tcurrentLabel\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tdetails\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.change.details",
    "plain\tapi\tVisibility.change.details",
    "member\tapi\tVisibility.change.details\tcaption\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tdraftColumn\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.change.draftColumn",
    "chain\tapi\tVisibility.change.draftColumn\tkanban.Kanban.draftColumns base.ChildProperty",
    "member\tapi\tVisibility.change.draftColumn\tkeyField\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tdraftLabel\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tfield\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.change.field",
    "chain\tapi\tVisibility.change.field\tkanban.Kanban.dialogSettings.fields base.ChildProperty",
    "member\tapi\tVisibility.change.field\ttext\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tfilterModel\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.change.filterModel",
    "chain\tapi\tVisibility.change.filterModel\tgrids.CheckBoxFilterBase",
    "member\tapi\tVisibility.change.filterModel\tsearchBox\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change.filterModel\tsearchHandler\tmethod\tfalse\tfalse\ttrue\tfunction",
    "member\tapi\tVisibility.change\thandle\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.change.handle",
    "chain\tapi\tVisibility.change.handle\tunexported unexported",
    "member\tapi\tVisibility.change.handle\ttoken\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tinternalLabel\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tmodel\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.change.model",
    "chain\tapi\tVisibility.change.model\tcalendars.DatePicker",
    "member\tapi\tVisibility.change.model\tenabled\tproperty\tfalse\tfalse\tfalse\tboolean",
    "member\tapi\tVisibility.change.model\tinputWrapper\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change.model\ttoday\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tVisibility.change\tpendingColumn\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tVisibility.change.pendingColumn",
    "chain\tapi\tVisibility.change.pendingColumn\tkanban.Kanban.pendingColumns base.ChildProperty",
    "member\tapi\tVisibility.change.pendingColumn\tallowDrag\tproperty\tfalse\tfalse\tfalse\tboolean",
    "member\tapi\tVisibility.change\tpendingLabel\tproperty\tfalse\tfalse\tfalse\tstring",
    "member\tapi\tSelectArgs\tindex\tproperty\tfalse\tfalse\tfalse\tnumber",
    "member\tapi\tSelectArgs\tsessionKey\tproperty\tfalse\tfalse\tfalse\tstring",
  ].join("\n");
  const result = generate(parseTable(table), { slice: "FusionVisibility", root: { module: "api", name: "Visibility" }, summary: "Visibility.", generic: null }, readRecord(probe, "33.1.47"));
  assert.deepEqual(lines(result), [
    "public Event<ChangeEventArgs> Change => Event<ChangeEventArgs>();",
    "public Event<SelectArgs> Select => Event<SelectArgs>();",
    "public ChangeEventArgsColumn Column => LiveObject<ChangeEventArgsColumn>();",
    "public Property<string> CurrentLabel => Property<string>();",
    "public ChangeEventArgsDetails Details => LiveObject<ChangeEventArgsDetails>();",
    "public ChangeEventArgsDraftColumn DraftColumn => LiveObject<ChangeEventArgsDraftColumn>();",
    "public ChangeEventArgsField Field => LiveObject<ChangeEventArgsField>();",
    "public ChangeEventArgsFilterModel FilterModel => LiveObject<ChangeEventArgsFilterModel>();",
    "public ChangeEventArgsHandle Handle => LiveObject<ChangeEventArgsHandle>();",
    "public ChangeEventArgsModel Model => LiveObject<ChangeEventArgsModel>();",
    "public ChangeEventArgsPendingColumn PendingColumn => LiveObject<ChangeEventArgsPendingColumn>();",
    "public Property<int> Index => Property<int>();",
    "public Property<string> HeaderText => Property<string>();",
    "public Property<string> Caption => Property<string>();",
    "public Property<string> Text => Property<string>();",
    "public Property<string> SearchBox => Property<string>();",
    "public Property<bool> Enabled => Property<bool>();",
  ]);
  assert.deepEqual(
    [
      skipped(result, "draftLabel"),
      skipped(result, "pendingLabel"),
      skipped(result, "internalLabel"),
      skipped(result, "searchHandler"),
      skipped(result, "token"),
      skipped(result, "inputWrapper"),
      skipped(result, "today"),
      skipped(result, "sessionKey"),
      skipped(result, "internalKey"),
      skipped(result, "parentKey"),
      skipped(result, "keyField"),
      skipped(result, "allowDrag"),
    ],
    [
      "no public declaration on its EJ2 class",
      "no public declaration on its EJ2 class",
      "@hidden",
      "no public declaration on its EJ2 class",
      "no public declaration on its EJ2 class",
      "no public declaration on its EJ2 class",
      "@hidden",
      "no public declaration on its EJ2 class",
      "@hidden",
      "no public declaration on its EJ2 class",
      "no public declaration on its EJ2 class",
      "no public declaration on its EJ2 class",
    ],
  );
});

invariant("A name that clashes with a declaration door takes the suffix Value and writes its JavaScript name.", () => {
  const result = gauge((t) => t.holds(t.member("api:Gauge", "readOnly"), "read", "other", "", "boolean"));
  assert.deepEqual(lines(result), ["public Property<bool> ReadOnlyValue => Property<bool>(name: \"readOnly\");"]);
});

invariant("A number is an int when its name counts or indexes, and a double otherwise.", () => {
  assert.deepEqual(
    [integer("itemsCount"), integer("rowIndex"), integer("pageSize"), integer("getRowIndexByPrimaryKey"), integer("rowIndexes"), integer("value"), integer("min"), integer("indexOf")],
    [true, true, true, true, true, false, false, false],
  );
});

invariant("A JavaScript name is written when camel case of the C# name differs from it.", () => {
  assert.deepEqual([camel("ZIndex"), camel("HtmlAttributes"), camel("HTMLAttributes")], ["zIndex", "htmlAttributes", "htmlAttributes"]);
});

invariant("Two or more string literals are an enum named by EJ2's alias, else by the member.", () => {
  const result = gauge((t) => {
    const id = t.member("api:Gauge", "mode");
    t.holds(id, "read", "other", "", "\"Full\"", 0);
    t.holds(id, "read", "other", "", "\"half-star\"", 1);
  });
  assert.deepEqual([lines(result)[0], result.enums[0]?.name, result.enums[0]?.values.map((value) => value.cs)], ["public Property<FusionGaugeMode> Mode => Property<FusionGaugeMode>();", "FusionGaugeMode", ["Full", "HalfStar"]]);
  assert.equal(enumMember("2x"), "Value2x");
  const aliased = gauge((t) => {
    const id = t.member("api:Gauge", "direction", "property", { typeText: "SortDirection" });
    t.holds(id, "read", "other", "", "\"Ascending\"", 0);
    t.holds(id, "read", "other", "", "\"Descending\"", 1);
  });
  assert.deepEqual([lines(aliased)[0], aliased.enums.map((entry) => entry.name)], ["public Property<FusionGaugeSortDirection> Direction => Property<FusionGaugeSortDirection>();", ["FusionGaugeSortDirection"]]);
});

invariant("A member that reads null takes a nullable type, and one that refuses a null write is read only.", () => {
  const result = gauge((t) => {
    t.holds(t.member("api:Gauge", "label", "property", { readsNull: true, writesNull: true, optional: true }), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "shown", "property", { readsNull: true }), "read", "other", "", "string");
  });
  assert.deepEqual(lines(result), ["public Property<string?> Label => Property<string?>(optional: true);", "public ReadOnly<string?> Shown => ReadOnly<string?>();"]);
  const seen = gauge(
    (t) => {
      t.type("api:SignArgs", "SignArgs");
      t.holds(t.member("api:SignArgs", "kind", "property", { readsNull: true, writesNull: true }), "read", "other", "", "any");
      const id = t.member("api:Gauge", "sign", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:SignArgs", "");
    },
    "probe\t1\t33.1.47\nobserved\tsign\nmember\tapi\tSignArgs\tkind\tproperty\tfalse\tfalse\tfalse\tstring",
  );
  assert.deepEqual(lines(seen).filter((line) => line.includes(" Kind ")), ["public Property<string?> Kind => Property<string?>();"]);
});

invariant("A payload member EJ2 types as a union keeps a door per branch when the probe saw more than one kind.", () => {
  const result = gauge(
    (t) => {
      t.type("api:ChangeArgs", "ChangeArgs");
      const width = t.member("api:ChangeArgs", "width");
      t.holds(width, "read", "other", "", "string", 0);
      t.holds(width, "read", "other", "", "number", 1);
      const id = t.member("api:Gauge", "change", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:ChangeArgs", "");
    },
    "probe\t1\t33.1.47\nmember\tapi\tChangeArgs\twidth\tproperty\tfalse\tfalse\tfalse\tmixed:number|string",
  );
  assert.deepEqual(
    lines(result).filter((line) => line.includes("Width")),
    ["public WriteOnly<string> Width => WriteOnly<string>();", "public WriteOnly<double> WidthNumber => WriteOnly<double>(name: \"width\");"],
  );
});

invariant("A member the probe saw in a payload EJ2 types as a union of objects takes the object type a branch declares for it.", () => {
  const result = gauge(
    (t) => {
      t.type("api:Preventable", "Preventable");
      t.holds(t.member("api:Preventable", "cancel"), "read", "other", "", "boolean");
      t.type("api:PopupArgs", "PopupArgs");
      t.holds(t.member("api:PopupArgs", "popup", "property", { optional: true }), "read", "object", "api:Popup", "");
      t.type("api:Popup", "Popup", "class");
      t.holds(t.member("api:Popup", "zIndex"), "read", "other", "", "number");
      const id = t.member("api:Gauge", "open", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      const args = t.parameter(signature, "args", 0);
      t.holds(args, "value", "object", "api:Preventable", "", 0);
      t.holds(args, "value", "object", "api:PopupArgs", "", 1);
    },
    "probe\t1\t33.1.47\nobserved\topen\ntype\tapi\tGauge.open\nmember\tapi\tGauge.open\tpopup\tproperty\tfalse\tfalse\tfalse\tobject\ntype\tapi\tGauge.open.popup\nmember\tapi\tGauge.open.popup\tzIndex\tproperty\tfalse\tfalse\tfalse\tnumber",
  );
  assert.deepEqual(
    lines(result).filter((line) => line.includes("Popup") || line.includes("ZIndex")),
    ["public Popup Popup => LiveObject<Popup>();", "public Property<int> ZIndex => Property<int>();"],
  );
});

invariant("A member EJ2 types as one scalar that the probe saw hold an object or an element reads what the probe saw, as a member EJ2's type lacks does.", () => {
  const build = (t: Table): void => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    t.holds(t.member("lib.dom:HTMLElement", "id"), "read", "other", "", "string");
    t.type("api:SelectArgs", "SelectArgs");
    t.holds(t.member("api:SelectArgs", "anchor"), "read", "other", "", "string");
    t.holds(t.member("api:SelectArgs", "previousIndex", "property", { optional: true }), "read", "other", "", "number");
    t.holds(t.member("api:SelectArgs", "rowIndex"), "read", "other", "", "number");
    const selected = t.member("api:Gauge", "selected", "property", { callable: true });
    t.holds(selected, "read", "function", "api:Fn");
    const signature = t.signature(selected);
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "args", 0), "value", "object", "api:SelectArgs");
  };
  const seen = [
    "probe\t1\t33.1.47",
    "observed\tselected",
    "member\tapi\tSelectArgs\tanchor\tproperty\tfalse\tfalse\tfalse\telement",
    "member\tapi\tSelectArgs\tpreviousIndex\tproperty\tfalse\ttrue\tfalse\tobject",
    "type\tapi\tGauge.SelectArgs.previousIndex",
    "plain\tapi\tGauge.SelectArgs.previousIndex",
    "member\tapi\tGauge.SelectArgs.previousIndex\tcellIndex\tproperty\tfalse\tfalse\tfalse\tnumber",
    "member\tapi\tGauge.SelectArgs.previousIndex\trowIndex\tproperty\tfalse\tfalse\tfalse\tnumber",
    "member\tapi\tSelectArgs\trowIndex\tproperty\tfalse\tfalse\tfalse\tnumber",
  ].join("\n");
  assert.deepEqual(lines(gauge(build, seen)).filter((line) => !line.includes(" Selected ")), [
    "public HTMLElement Anchor => LiveObject<HTMLElement>();",
    "public SelectArgsPreviousIndex PreviousIndex => LiveObject<SelectArgsPreviousIndex>(optional: true, nullable: true);",
    "public Property<int> RowIndex => Property<int>();",
    "public Property<string> Id => Property<string>();",
    "public Property<int> CellIndex => Property<int>();",
    "public Property<int> RowIndex => Property<int>();",
  ]);
  assert.deepEqual(lines(gauge(build)).filter((line) => !line.includes(" Selected ")), [
    "public Property<string> Anchor => Property<string>();",
    "public Property<int> PreviousIndex => Property<int>(optional: true);",
    "public Property<int> RowIndex => Property<int>();",
  ]);
});

invariant("A member or argument under a ROWS name that EJ2 types as its component's fields model holds the caller's row, as an untyped one does.", () => {
  const result = gauge((t) => {
    t.row("type", "dd:FieldSettingsModel", "@syncfusion/ej2-dropdowns", "FieldSettingsModel", "interface", "FieldSettingsModel");
    t.holds(t.member("dd:FieldSettingsModel", "text"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "itemData"), "read", "object", "dd:FieldSettingsModel");
    t.holds(t.member("api:Gauge", "fields"), "read", "object", "dd:FieldSettingsModel");
    const signature = t.signature(t.member("api:Gauge", "selectItem", "method", { callable: true }));
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "item", 0), "value", "object", "dd:FieldSettingsModel");
  });
  assert.deepEqual(
    lines(result).filter((line) => line.includes("ItemData") || line.includes("SelectItem") || line.includes(" Fields ")),
    ["public FieldSettingsModel Fields => LiveObject<FieldSettingsModel>();", "public Property<TRow> ItemData<TRow>() => Property<TRow>();", "public void SelectItem<TRow>(Arg<TRow> item) => Method([item]);"],
  );
});

invariant("EJ2's Record of string keys reads as the untyped object it is, so under a ROWS name it holds the caller's row.", () => {
  const result = gauge((t) => {
    t.row("type", "lib.es5:Record", "lib.es5", "Record", "alias", "Record");
    t.holds(t.member("api:Gauge", "data"), "read", "object", "lib.es5:Record");
    t.holds(t.member("api:Gauge", "extra"), "read", "object", "lib.es5:Record");
  });
  assert.deepEqual([lines(result), skipped(result, "extra")], [["public Property<TRow> Data<TRow>() => Property<TRow>();"], "untyped (any or Object), not observed by the probe"]);
});

invariant("A string member whose declared text joins string with one EJ2 enum, or with the literals of the one union its declaration names, is that enum.", () => {
  const result = gauge((t) => {
    t.type("api:Side", "Side", "enum");
    t.type("api:FloatLabel", "FloatLabel", "alias");
    t.row("names", "api:Gauge.iconPosition", 0, "api:Side");
    t.row("names", "api:Elsewhere.label", 0, "api:FloatLabel");
    t.row("names", "api:Gauge.floatLabelType", 0, "api:FloatLabel");
    t.row("names", "api:Gauge.mode", 0, "api:Side");
    t.row("names", "api:Gauge.mode", 1, "api:FloatLabel");
    t.row("enum-member", "api:Side", "Left", "Left");
    t.row("enum-member", "api:Side", "Right", "Right");
    t.holds(t.member("api:Gauge", "iconPosition", "property", { typeText: "string | Side" }), "read", "other", "", "string");
    t.type("api:Elsewhere", "Elsewhere");
    const closed = t.member("api:Elsewhere", "label", "property", { typeText: "FloatLabel" });
    t.holds(closed, "read", "other", "", "'Never'", 0);
    t.holds(closed, "read", "other", "", "'Always'", 1);
    t.holds(t.member("api:Gauge", "floatLabelType", "property", { typeText: "FloatLabel | string" }), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "separator", "property", { typeText: "'CRLF' | 'LF' | string" }), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "mode", "property", { typeText: "Side | FloatLabel | string" }), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "title"), "read", "other", "", "string");
  });
  assert.deepEqual(lines(result), [
    "public Property<FusionGaugeFloatLabelType> FloatLabelType => Property<FusionGaugeFloatLabelType>();",
    "public Property<FusionGaugeSide> IconPosition => Property<FusionGaugeSide>();",
    "public Property<string> Mode => Property<string>();",
    "public Property<FusionGaugeSeparator> Separator => Property<FusionGaugeSeparator>();",
    "public Property<string> Title => Property<string>();",
  ]);
});

invariant("A DOM element mirror reads nodeName and nodeType, as a page that walks ancestors to the document reads them.", () => {
  const result = gauge((t) => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    t.holds(t.member("lib.dom:HTMLElement", "tagName", "readonly"), "read", "other", "", "string");
    t.holds(t.member("lib.dom:HTMLElement", "getAttribute", "method", { callable: true }), "read", "other", "", "string");
    t.holds(t.member("lib.dom:HTMLElement", "nodeName", "readonly"), "read", "other", "", "string");
    t.holds(t.member("lib.dom:HTMLElement", "nodeType", "readonly"), "read", "other", "", "number");
    t.holds(t.member("lib.dom:HTMLElement", "outerHTML"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "anchor"), "read", "object", "lib.dom:HTMLElement");
  });
  assert.deepEqual(
    lines(result).filter((line) => line.includes("Node") || line.includes("OuterHtml") || line.includes("TagName")),
    ["public ReadOnly<string> NodeName => ReadOnly<string>();", "public ReadOnly<double> NodeType => ReadOnly<double>();", "public ReadOnly<string> TagName => ReadOnly<string>();"],
  );
});

invariant("An object type of only an index signature whose values are a scalar is a dictionary of that scalar.", () => {
  const result = gauge((t) => {
    t.row("type", "api:{}#1", "api", "{}#1", "listed", "{ [key: string]: string; }");
    t.holds(t.member("api:{}#1", "[index]"), "read", "other", "", "string");
    t.row("type", "api:{}#2", "api", "{}#2", "listed", "{ [key: string]: Object; }");
    t.holds(t.member("api:{}#2", "[index]"), "read", "other", "", "Object");
    t.holds(t.member("api:Gauge", "keyConfigs"), "read", "object", "api:{}#1");
    t.holds(t.member("api:Gauge", "extra"), "read", "object", "api:{}#2");
  });
  assert.deepEqual(
    [lines(result), skipped(result, "extra"), declaration(result).includes("using System.Collections.Generic;")],
    [["public Property<IReadOnlyDictionary<string, string>> KeyConfigs => Property<IReadOnlyDictionary<string, string>>();"], "untyped (any or Object), not observed by the probe", true],
  );
});

invariant("A union member's object branch of plain data is written as its record, as each branch of a union of scalars is written.", () => {
  const result = gauge((t) => {
    t.type("api:Format", "Format");
    t.holds(t.member("api:Format", "skeleton"), "read", "other", "", "string");
    t.type("api:Handle", "Handle");
    t.holds(t.member("api:Handle", "refresh", "method", { callable: true }), "read", "other", "", "void");
    const formats = t.member("api:Gauge", "inputFormats");
    t.holds(formats, "read", "items", "", "string", 0);
    t.holds(formats, "read", "items", "api:Format", "", 1);
    const target = t.member("api:Gauge", "target");
    t.holds(target, "read", "other", "", "string", 0);
    t.holds(target, "read", "object", "api:Handle", "", 1);
    t.type("api:Span", "Span");
    t.holds(t.member("api:Span", "start"), "read", "other", "", "string");
    const span = t.member("api:Gauge", "span", "property", { readsNull: true });
    t.holds(span, "read", "other", "", "string", 0);
    t.holds(span, "read", "object", "api:Span", "", 1);
  });
  assert.deepEqual(lines(result).filter((line) => line.includes("InputFormats") || line.includes("Target") || line.includes("SpanObject")), [
    "public Property<IReadOnlyList<string>> InputFormats => Property<IReadOnlyList<string>>();",
    "public WriteOnly<IReadOnlyList<FusionGaugeFormat>> InputFormatsObjects => WriteOnly<IReadOnlyList<FusionGaugeFormat>>(name: \"inputFormats\");",
    "public WriteOnly<FusionGaugeSpan> SpanObject => WriteOnly<FusionGaugeSpan>(name: \"span\");",
    "public Property<string> Target => Property<string>();",
    "public Handle TargetObject => LiveObject<Handle>(name: \"target\");",
  ]);
});

invariant("A member under a ROWS name holds the caller's row where EJ2 declares its fields model or the probe saw that row beside another object, and the object the probe saw where it saw only that.", () => {
  const result = gauge(
    (t) => {
      t.row("type", "dd:FieldSettingsModel", "@syncfusion/ej2-dropdowns", "FieldSettingsModel", "interface", "FieldSettingsModel");
      t.holds(t.member("dd:FieldSettingsModel", "text"), "read", "other", "", "string");
      t.type("api:ChangeArgs", "ChangeArgs");
      t.holds(t.member("api:ChangeArgs", "itemData"), "read", "object", "dd:FieldSettingsModel");
      t.holds(t.member("api:ChangeArgs", "data"), "read", "other", "", "any");
      t.holds(t.member("api:ChangeArgs", "record"), "read", "other", "", "any");
      const id = t.member("api:Gauge", "change", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:ChangeArgs", "");
    },
    "probe\t1\t33.1.47\nplain\tapi\tChangeArgs\nmember\tapi\tChangeArgs\titemData\tproperty\tfalse\tfalse\tfalse\tmixed:object|row\nmember\tapi\tChangeArgs\tdata\tproperty\tfalse\tfalse\tfalse\tmixed:object|row\nmember\tapi\tChangeArgs\trecord\tproperty\tfalse\tfalse\tfalse\tobject\ntype\tapi\tGauge.ChangeArgs.record\nplain\tapi\tGauge.ChangeArgs.record\nmember\tapi\tGauge.ChangeArgs.record\tname\tproperty\tfalse\tfalse\tfalse\tstring",
  );
  assert.deepEqual(lines(result).filter((line) => line.includes("ItemData") || line.includes(" Data") || line.includes(" Record") || line.includes(" Name ")), [
    "public Property<TRow> Data<TRow>() => Property<TRow>();",
    "public Property<TRow> ItemData<TRow>() => Property<TRow>();",
    "public ChangeArgsRecord Record => LiveObject<ChangeArgsRecord>();",
    "public Property<string> Name => Property<string>();",
  ]);
});
invariant("A live member whose type a method of the component takes is also read as a source, so a page passes it: its door is the member's name with Source, nullable where the member reads null.", () => {
  const result = gauge((t) => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    t.holds(t.member("lib.dom:HTMLElement", "tagName", "readonly"), "read", "other", "", "string");
    t.holds(t.member("lib.dom:HTMLElement", "getAttribute", "method", { callable: true }), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "anchor"), "read", "object", "lib.dom:HTMLElement");
    t.holds(t.member("api:Gauge", "hint", "property", { optional: true }), "read", "object", "lib.dom:HTMLElement");
    t.type("api:Spot", "Spot");
    t.holds(t.member("api:Spot", "x"), "read", "other", "", "number");
    t.holds(t.member("api:Gauge", "spot"), "read", "object", "api:Spot");
    const signature = t.signature(t.member("api:Gauge", "refresh", "method", { callable: true }));
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "target", 0), "value", "object", "lib.dom:HTMLElement");
  });
  assert.deepEqual(lines(result).filter((line) => line.includes("Anchor") || line.includes("Hint") || line.includes("Spot ")), [
    "public HTMLElement Anchor => LiveObject<HTMLElement>();",
    "public HTMLElement Hint => LiveObject<HTMLElement>(optional: true);",
    "public SpotObject Spot => LiveObject<SpotObject>();",
    "public ReadOnly<HTMLElement> AnchorSource => ReadOnly<HTMLElement>(name: \"anchor\");",
    "public ReadOnly<HTMLElement?> HintSource => ReadOnly<HTMLElement?>(name: \"hint\", optional: true);",
  ]);
});

invariant("A parameter EJ2 declares with null takes the nullable form, as does an object one EJ2 marks optional, so a source that reads null passes to it; an optional value keeps its type, its omission being the shorter overload.", () => {
  const result = gauge((t) => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    t.holds(t.member("lib.dom:HTMLElement", "tagName", "readonly"), "read", "other", "", "string");
    t.holds(t.member("lib.dom:HTMLElement", "getAttribute", "method", { callable: true }), "read", "other", "", "string");
    const place = t.signature(t.member("api:Gauge", "place", "method", { callable: true }));
    t.holds(place, "returns", "other", "", "void");
    const target = t.parameter(place, "target", 0, true, "HTMLElement");
    t.holds(target, "value", "null", "", "", 0);
    t.holds(target, "value", "object", "lib.dom:HTMLElement", "", 1);
    const mark = t.signature(t.member("api:Gauge", "mark", "method", { callable: true }));
    t.holds(mark, "returns", "other", "", "void");
    t.holds(t.parameter(mark, "target", 0, false, "HTMLElement"), "value", "object", "lib.dom:HTMLElement");
    const label = t.signature(t.member("api:Gauge", "label", "method", { callable: true }));
    t.holds(label, "returns", "other", "", "void");
    const text = t.parameter(label, "text", 0, true, "null | string");
    t.holds(text, "value", "null", "", "", 0);
    t.holds(text, "value", "other", "", "string", 1);
    const count = t.signature(t.member("api:Gauge", "count", "method", { callable: true }));
    t.holds(count, "returns", "other", "", "void");
    const index = t.parameter(count, "index", 0, true, "number");
    t.holds(index, "value", "null", "", "", 0);
    t.holds(index, "value", "other", "", "number", 1);
  });
  assert.deepEqual(lines(result).filter((line) => line.includes("Place(") || line.includes("Mark(") || line.includes("Label(") || line.includes("Count(")), [
    "public void Count(Arg<int> index) => Method([index]);",
    "public void Count() => Method();",
    "public void Label(Arg<string?> text) => Method([text]);",
    "public void Label() => Method();",
    "public void Mark(TypedSource<HTMLElement> target) => Method([(Arg<HTMLElement>)target]);",
    "public void Place(TypedSource<HTMLElement?> target) => Method([(Arg<HTMLElement?>)target]);",
    "public void Place() => Method();",
  ]);
});

invariant("An argument's DOM event branches are one mirror of Event, as a member's are, never a record, so an event a payload holds passes to a method that takes one.", () => {
  const result = gauge((t) => {
    for (const name of ["Event", "MouseEvent", "KeyboardEvent"]) {
      t.row("type", "lib.dom:" + name, "lib.dom", name, "interface", name);
      t.holds(t.member("lib.dom:" + name, "type", "readonly"), "read", "other", "", "string");
    }
    t.type("api:KeyArgs", "KeyArgs");
    t.holds(t.member("api:KeyArgs", "action", "method", { callable: true }), "read", "other", "", "void");
    const signature = t.signature(t.member("api:Gauge", "show", "method", { callable: true }));
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "type", 0), "value", "other", "", "string");
    const event = t.parameter(signature, "e", 1);
    t.holds(event, "value", "object", "lib.dom:MouseEvent", "", 0);
    t.holds(event, "value", "object", "lib.dom:KeyboardEvent", "", 1);
    t.holds(event, "value", "object", "api:KeyArgs", "", 2);
  });
  assert.deepEqual(lines(result).filter((line) => line.includes("Show(")), [
    "public void Show(Arg<string> type, TypedSource<KeyArgs> e) => Method([type, (Arg<KeyArgs>)e]);",
    "public void Show(Arg<string> type, TypedSource<EventObject> e) => Method([type, (Arg<EventObject>)e]);",
  ]);
});

invariant("A union of scalars with a string is written once per branch, a date's named Date, and a branch with no form of its own gets a coverage line that names it.", () => {
  const result = gauge((t) => {
    t.row("type", "lib:Date", "lib.es5", "Date", "interface", "Date");
    const id = t.member("api:Gauge", "width");
    t.holds(id, "read", "other", "", "string", 0);
    t.holds(id, "read", "other", "", "number", 1);
    t.holds(id, "read", "object", "lib:Date", "", 2);
    t.type("api:Size", "Size", "enum");
    t.row("enum-member", "api:Size", "Small", "\"S\"");
    t.row("enum-member", "api:Size", "Large", "\"L\"");
    const size = t.member("api:Gauge", "size");
    t.holds(size, "read", "other", "", "string", 0);
    t.holds(size, "read", "object", "api:Size", "", 1);
  });
  assert.deepEqual(lines(result), [
    "public WriteOnly<string> Size => WriteOnly<string>();",
    "public WriteOnly<string> Width => WriteOnly<string>();",
    "public WriteOnly<double> WidthNumber => WriteOnly<double>(name: \"width\");",
    "public WriteOnly<DateTime> WidthDate => WriteOnly<DateTime>(name: \"width\");",
  ]);
  assert.equal(skipped(result, "size"), "its branch value FusionGaugeSize has no door");
});

invariant("Untyped data is the caller's rows under a ROWS name as a property and an argument, and as any return.", () => {
  const result = gauge((t) => {
    t.holds(t.member("api:Gauge", "dataSource"), "read", "other", "", "Object", 0);
    t.holds(t.member("api:Gauge", "handle"), "read", "other", "", "Object", 0);
    t.type("api:Entry", "Entry");
    t.holds(t.member("api:Entry", "label"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "items"), "read", "items", "api:Entry");
    const signature = t.signature(t.member("api:Gauge", "getRow", "method", { callable: true }));
    t.holds(signature, "returns", "other", "", "any");
    t.holds(t.parameter(signature, "record", 0), "value", "other", "", "Object");
    const exported = t.signature(t.member("api:Gauge", "export", "method", { callable: true }));
    t.holds(exported, "returns", "other", "", "void");
    t.holds(t.parameter(exported, "pdfDoc", 0), "value", "other", "", "Object");
  });
  assert.deepEqual(
    [lines(result), skipped(result, "handle"), skipped(result, "export")],
    [
      [
        "public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();",
        "public MethodResult<TRow?> GetRow<TRow>(Arg<TRow> record) => Method<TRow?>([record]);",
        "public LiveObjects<Entry> Items => LiveObjects<Entry>();",
        "public Property<string> Label => Property<string>();",
      ],
      "untyped (any or Object), not observed by the probe",
      "parameter pdfDoc has no usable type",
    ],
  );
});

invariant("A member EJ2 types as one row or a list of them gets a door for each, the list's named with Rows.", () => {
  const result = gauge(
    (t) => {
      t.type("api:SelectArgs", "SelectArgs");
      const data = t.member("api:SelectArgs", "data", "property", { optional: true });
      t.holds(data, "read", "other", "", "Object", 0);
      t.holds(data, "read", "items", "", "Object", 1);
      const id = t.member("api:Gauge", "select", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:SelectArgs");
    },
    "probe\t1\t33.1.47\nmember\tapi\tSelectArgs\tdata\tproperty\ttrue\tfalse\tfalse\trow",
  );
  assert.deepEqual(lines(result), [
    "public Event<SelectArgs> Select => Event<SelectArgs>();",
    "public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);",
    "public Property<IReadOnlyList<TRow>> DataRows<TRow>() => Property<IReadOnlyList<TRow>>(name: \"data\", optional: true);",
  ]);
});

invariant("A type EJ2 marks @hidden with a method or a function member gets no live mirror, and one of plain data keeps its record and its mirror.", () => {
  const result = gauge((t) => {
    t.type("api:Host", "Host");
    t.row("documented", "api:Host", "", true, false, "");
    t.holds(t.member("api:Host", "count"), "read", "other", "", "number");
    t.holds(t.signature(t.member("api:Host", "refresh", "method", { callable: true })), "returns", "other", "", "void");
    t.type("api:Spot", "Spot");
    t.row("documented", "api:Spot", "", true, false, "");
    t.holds(t.member("api:Spot", "row"), "read", "other", "", "number");
    t.holds(t.member("api:Gauge", "host"), "read", "object", "api:Host");
    t.holds(t.member("api:Gauge", "spot"), "read", "object", "api:Spot");
    const attach = t.signature(t.member("api:Gauge", "attach", "method", { callable: true }));
    t.holds(attach, "returns", "other", "", "void");
    t.holds(t.parameter(attach, "host", 0), "value", "object", "api:Host");
    const select = t.signature(t.member("api:Gauge", "select", "method", { callable: true }));
    t.holds(select, "returns", "other", "", "void");
    t.holds(t.parameter(select, "spot", 0), "value", "object", "api:Spot");
    t.holds(t.signature(t.member("api:Gauge", "getHost", "method", { callable: true })), "returns", "object", "api:Host");
  });
  assert.deepEqual(
    [lines(result), result.classes.map((entry) => entry.mirror), result.records.map((entry) => entry.name), skipped(result, "host"), skipped(result, "attach"), skipped(result, "getHost")],
    [
      ["public void Select(Arg<FusionGaugeSpot> spot) => Method([spot]);", "public SpotObject Spot => LiveObject<SpotObject>();", "public Property<double> Row => Property<double>();"],
      ["Spot"],
      ["FusionGaugeSpot"],
      "a live object of a type EJ2 marks @hidden",
      "parameter host is a live object of a type EJ2 marks @hidden",
      "returns a live object of a type EJ2 marks @hidden",
    ],
  );
});

invariant("An object a component holds is a nested mirror of its type, read as a live object.", () => {
  const result = gauge((t) => {
    t.type("api:Range", "Range");
    t.holds(t.member("api:Range", "low"), "read", "other", "", "number");
    t.holds(t.member("api:Gauge", "range"), "read", "object", "api:Range");
  });
  assert.deepEqual(lines(result), ["public RangeObject Range => LiveObject<RangeObject>();", "public Property<double> Low => Property<double>();"]);
  assert.deepEqual(
    result.classes.map((entry) => [entry.name, entry.mirror]),
    [["RangeObject", "Range"]],
  );
});

invariant("A member that holds a promise has no door.", () => {
  const result = gauge((t) => {
    const id = t.member("api:Gauge", "ready");
    t.row("holds-promise", id);
    t.holds(id, "read", "other", "", "number");
  });
  assert.equal(skipped(result, "ready"), "holds a promise: a member that holds a promise is not supported");
});

invariant("A method writes one overload per usable branch and per optional arity.", () => {
  const result = gauge((t) => {
    const signature = t.signature(t.member("api:Gauge", "move", "method", { callable: true }));
    const to = t.parameter(signature, "to", 0);
    t.holds(to, "value", "other", "", "string", 0);
    t.holds(to, "value", "other", "", "number", 1);
    t.holds(t.parameter(signature, "animate", 1, true), "value", "other", "", "boolean");
  });
  assert.deepEqual(lines(result), [
    "public void Move(Arg<string> to, Arg<bool> animate) => Method([to, animate]);",
    "public void Move(Arg<double> to, Arg<bool> animate) => Method([to, animate]);",
    "public void Move(Arg<string> to) => Method([to]);",
    "public void Move(Arg<double> to) => Method([to]);",
  ]);
});

invariant("An object argument that is not plain data is a typed source, never a live handle.", () => {
  const result = gauge((t) => {
    t.type("api:Query", "Query");
    const signature = t.signature(t.member("api:Gauge", "filter", "method", { callable: true }));
    t.holds(t.parameter(signature, "query", 0), "value", "object", "api:Query");
  });
  assert.equal(lines(result)[0], "public void Filter(TypedSource<Query> query) => Method([(Arg<Query>)query]);");
});

invariant("A method whose sample call threw in the probe gets no door.", () => {
  const build = (t: Table): void => {
    t.type("api:Query", "Query");
    t.holds(t.member("api:Gauge", "query"), "read", "object", "api:Query");
    for (const name of ["where", "take"]) {
      const signature = t.signature(t.member("api:Query", name, "method", { callable: true }));
      t.holds(signature, "returns", "object", "api:Query");
    }
  };
  const result = gauge(build, "probe\t1\t33.1.47\nfluent\tapi\tQuery\twhere\tthrew\nfluent\tapi\tQuery\ttake\ttrue");
  assert.deepEqual(
    [lines(result).filter((line) => line.includes("Where") || line.includes("Take")), skipped(result, "where")],
    [["public MethodResult<QueryObject> Take() => Method<QueryObject>();"], "EJ2 threw on the probe's sample call, so whether it returns its receiver is unknown"],
  );
});

invariant("A method the probe saw return its receiver is read as a value.", () => {
  const build = (t: Table): void => {
    t.type("api:Query", "Query");
    t.holds(t.member("api:Gauge", "query"), "read", "object", "api:Query");
    for (const name of ["take", "clone"]) {
      const signature = t.signature(t.member("api:Query", name, "method", { callable: true }));
      t.holds(signature, "returns", "object", "api:Query");
    }
  };
  const result = gauge(build, "probe\t1\t33.1.47\nfluent\tapi\tQuery\ttake\ttrue\nfluent\tapi\tQuery\tclone\tfalse");
  assert.deepEqual(
    lines(result).filter((line) => line.includes("Take") || line.includes("Clone")),
    ["public QueryObject Clone() => ReturnedObject<QueryObject>();", "public MethodResult<QueryObject> Take() => Method<QueryObject>();"],
  );
});

invariant("An event's payload is its named type, else what the probe saw, else no door.", () => {
  const result = gauge(
    (t) => {
      t.type("api:ChangeArgs", "ChangeArgs");
      t.holds(t.member("api:ChangeArgs", "value"), "read", "other", "", "number");
      const payloads: readonly (readonly [string, string, string, string])[] = [
        ["change", "object", "api:ChangeArgs", ""],
        ["tick", "other", "", "any"],
        ["idle", "other", "", "any"],
      ];
      for (const [name, kind, ref, text] of payloads) {
        const id = t.member("api:Gauge", name, "property", { callable: true });
        t.holds(id, "read", "function", "api:Fn");
        const signature = t.signature(id);
        t.holds(signature, "returns", "other", "", "void");
        t.holds(t.parameter(signature, "args", 0), "value", kind, ref, text);
      }
    },
    "probe\t1\t33.1.47\ntype\tapi\tGauge.tick\nmember\tapi\tGauge.tick\tcount\tproperty\tfalse\tfalse\tfalse\tnumber",
  );
  assert.deepEqual(
    lines(result).filter((line) => line.includes("Event")),
    ["public Event<ChangeArgs> Change => Event<ChangeArgs>();", "public Event<TickEventArgs> Tick => Event<TickEventArgs>();"],
  );
  assert.equal(skipped(result, "idle"), "its payload has no type and the probe saw none");
});

invariant("A template is text, and a callback once the probe saw it called, whose summary says EJ2 renders its answer as HTML.", () => {
  const build = (t: Table): void => {
    t.row("type", "lib:Function", "lib.es5", "Function", "interface", "Function");
    const id = t.member("api:Gauge", "itemTemplate");
    t.holds(id, "read", "other", "", "string", 0);
    t.holds(id, "read", "object", "lib:Function", "", 1);
  };
  assert.deepEqual(lines(gauge(build)), ["public WriteOnly<string> ItemTemplate => WriteOnly<string>();"]);
  const called = gauge(build, "probe\t1\t33.1.47\nargument\titemTemplate\t0\trow\tfalse\nargument\titemTemplate\t2\tstring\tfalse");
  assert.deepEqual(lines(called), [
    "public WriteOnly<string> ItemTemplate => WriteOnly<string>();",
    "public Callback<ItemTemplateArgs, string> ItemTemplateCallback => Callback<ItemTemplateArgs, string>(name: \"itemTemplate\");",
    "public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);",
    "public ReadOnly<string> PropName => Argument<string>(2);",
  ]);
  assert.deepEqual(
    called.root.doors.map((door) => door.doc),
    ["Mirrors EJ2's itemTemplate.", "Mirrors EJ2's itemTemplate. EJ2 renders the callback's answer as HTML, not as text."],
  );
});

invariant("A null write the types refuse needs the slice to name it and the probe to see it kept.", () => {
  const build = (t: Table): string => t.holds(t.member("api:Gauge", "noRecordsTemplate"), "read", "other", "", "string");
  assert.equal(lines(gauge(build))[0], "public Property<string> NoRecordsTemplate => Property<string>();");
  assert.equal(lines(gauge(build, "probe\t1\t33.1.47\ntakes-null\tapi\tGauge\tnoRecordsTemplate"))[0], "public Property<string?> NoRecordsTemplate => Property<string?>();");
  const width = (t: Table): void => {
    const id = t.member("api:Gauge", "width");
    t.holds(id, "read", "other", "", "string", 0);
    t.holds(id, "read", "other", "", "number", 1);
  };
  assert.deepEqual(lines(gauge(width, "probe\t1\t33.1.47\ntakes-null\tapi\tGauge\twidth")), ["public WriteOnly<string?> Width => WriteOnly<string?>();", "public WriteOnly<double?> WidthNumber => WriteOnly<double?>(name: \"width\");"]);
});

invariant("A summary is the first sentence of EJ2's text, escaped.", () => {
  assert.equal(summary("Sets the <b>value</b> of {@link Rating}. More text.", "x"), "Sets the value of Rating.");
  assert.equal(summary("", "Mirrors EJ2's value."), "Mirrors EJ2's value.");
  assert.equal(summary("Keeps a & b above 0 > -1. More text.", "x"), "Keeps a &amp; b above 0 &gt; -1.");
});

function generic(build: (row: (...columns: readonly Cell[]) => void) => void, probe: string): SliceModel {
  const rows: (readonly Cell[])[] = [
    ["type", "api:Pick", "api", "Pick", "interface", "Pick"],
    ["type", "api:Range", "api", "Range", "interface", "Range"],
    ["member", "api:Range.low", "api:Range", "low", "property", false, false, false, false],
    ["holds", "r/0", "member", "api:Range.low", "read", 0, "other", "", "number"],
  ];
  build((...columns) => {
    rows.push(columns);
  });
  const model = parseTable(rows.map((row) => row.join("\t")).join("\n"));
  return generate(model, { slice: "FusionPick", root: { module: "api", name: "Pick" }, summary: "A pick.", generic: "TValue", input: { value: "value", committedBy: "change" } }, readRecord(probe, "33.1.47"));
}

invariant("Two members of one record that would share a C# name each keep one, the member that sorts first by that name and the other by its own spelling.", () => {
  const written = declaration(generate(parseTable(extracted(["export interface FieldData {", "  Name?: string;", "  name?: string;", "  Value?: string;", "}", "export declare class Gauge {", "  save(data: FieldData): void;", "}"], {})), { slice: "FusionGauge", root: { module: "api", name: "Gauge" }, summary: "A gauge.", generic: null }));
  const lines = written.split("\n").map((line) => line.trim());
  assert.deepEqual(
    lines.flatMap((line, index) => (line.startsWith("[JsonPropertyName(") ? [line + " " + (lines.slice(index + 1).find((next) => next.startsWith("public ")) ?? "")] : [])),
    ['[JsonPropertyName("Name")] public string? Name { get; init; }', '[JsonPropertyName("Value")] public string? Value { get; init; }', '[JsonPropertyName("name")] public string? name { get; init; }'],
  );
});

invariant("Two literals of one union that would name one enum member each keep one, the literal that sorts first by that name and the other by its own spelling, or the generator stops and names both.", () => {
  const config = { slice: "FusionGauge", root: { module: "api", name: "Gauge" }, summary: "A gauge.", generic: null };
  const written = (union: string): string => declaration(generate(parseTable(extracted(["export declare type LayoutOrientation = " + union + ";", "export declare class Gauge {", "  orientation: LayoutOrientation;", "}"], {})), config));
  const members = (text: string): readonly string[] => {
    const trimmed = text.split("\n").map((line) => line.trim());
    return trimmed.flatMap((line, index) => (line.startsWith("[JsonStringEnumMemberName(") ? [line + " " + (trimmed[index + 1] ?? "")] : []));
  };
  assert.deepEqual(members(written("'TopToBottom' | 'Vertical' | 'vertical' | 'Default' | 'default'")), [
    '[JsonStringEnumMemberName("Default")] Default,',
    '[JsonStringEnumMemberName("TopToBottom")] TopToBottom,',
    '[JsonStringEnumMemberName("Vertical")] Vertical,',
    '[JsonStringEnumMemberName("default")] @default,',
    '[JsonStringEnumMemberName("vertical")] vertical,',
  ]);
  assert.throws(() => written("'TopLeft' | 'top-left'"), { id: "enumMembersShareName", message: "FusionGaugeLayoutOrientation would hold two members named TopLeft: TopLeft and top-left; add the rule that tells them apart" });
});

invariant("A TypeScript enum is an enum named by the slice and the enum.", () => {
  const result = gauge((t) => {
    t.type("api:Size", "Size", "enum");
    t.row("enum-member", "api:Size", "Small", "\"S\"");
    t.row("enum-member", "api:Size", "Large", "\"L\"");
    t.holds(t.member("api:Gauge", "size"), "read", "object", "api:Size");
  });
  assert.deepEqual(
    [lines(result), result.enums.map((entry) => [entry.name, entry.values.map((value) => value.js)])],
    [["public Property<FusionGaugeSize> Size => Property<FusionGaugeSize>();"], [["FusionGaugeSize", ["\"S\"", "\"L\""]]]],
  );
});

invariant("A member EJ2 types as a union of DOM elements is one mirror of HTMLElement holding the closed list.", () => {
  const result = gauge((t) => {
    for (const name of ["HTMLElement", "HTMLInputElement", "HTMLTextAreaElement"]) t.row("type", "lib.dom:" + name, "lib.dom", name, "interface", name);
    t.holds(t.member("lib.dom:HTMLElement", "id"), "read", "other", "", "string");
    const id = t.member("api:Gauge", "element");
    t.holds(id, "read", "object", "lib.dom:HTMLInputElement", "", 0);
    t.holds(id, "read", "object", "lib.dom:HTMLTextAreaElement", "", 1);
  });
  assert.deepEqual(lines(result), ["public HTMLElement Element => LiveObject<HTMLElement>();", "public Property<string> Id => Property<string>();"]);
});

invariant("A union of DOM event types is one mirror of Event holding the closed list.", () => {
  const result = gauge((t) => {
    for (const name of ["Event", "MouseEvent", "KeyboardEvent"]) t.row("type", "lib.dom:" + name, "lib.dom", name, "interface", name);
    t.holds(t.member("lib.dom:Event", "type", "readonly"), "read", "other", "", "string");
    t.holds(t.member("lib.dom:Event", "timeStamp", "readonly"), "read", "other", "", "number");
    t.holds(t.member("lib.dom:Event", "isTrusted", "readonly"), "read", "other", "", "boolean");
    const id = t.member("api:Gauge", "event", "readonly");
    t.holds(id, "read", "object", "lib.dom:MouseEvent", "", 0);
    t.holds(id, "read", "object", "lib.dom:KeyboardEvent", "", 1);
  });
  assert.deepEqual(lines(result), ["public EventObject EventValue => LiveObject<EventObject>(name: \"event\");", "public ReadOnly<bool> IsTrusted => ReadOnly<bool>();", "public ReadOnly<string> Type => ReadOnly<string>();"]);
});

invariant("A union of one enum's members is that enum, and a list of string literals a list of an enum.", () => {
  const result = gauge((t) => {
    t.type("api:Swipe", "Swipe", "enum");
    t.row("enum", "api:Swipe", "Mouse", "\"Mouse\"", 0);
    t.row("enum", "api:Swipe", "Touch", "\"Touch\"", 1);
    const mode = t.member("api:Gauge", "swipeMode");
    t.holds(mode, "read", "other", "api:Swipe", "Swipe.Mouse", 0);
    t.holds(mode, "read", "other", "api:Swipe", "Swipe.Touch", 1);
    const handles = t.member("api:Gauge", "resizeHandles");
    t.holds(handles, "read", "items", "", "\"East\"", 0);
    t.holds(handles, "read", "items", "", "\"West\"", 1);
  });
  assert.deepEqual(
    [lines(result), result.enums.map((entry) => entry.name)],
    [
      ["public Property<IReadOnlyList<FusionGaugeResizeHandles>> ResizeHandles => Property<IReadOnlyList<FusionGaugeResizeHandles>>();", "public Property<FusionGaugeSwipe> SwipeMode => Property<FusionGaugeSwipe>();"],
      ["FusionGaugeResizeHandles", "FusionGaugeSwipe"],
    ],
  );
});

invariant("A written enum member resolves through the enum its own type refers to, so two packages that each declare an enum of one name each keep their own.", () => {
  const table = extracted(
    [
      'import { ToolbarItem } from "grids";',
      'import { ToolbarItem as TreeToolbarItem } from "treegrid";',
      "",
      "export declare class Grid {",
      "  item: ToolbarItem;",
      "  toolbar: ToolbarItem[];",
      "}",
      "",
      "export declare class TreeGrid {",
      "  item: TreeToolbarItem;",
      "  toolbar: TreeToolbarItem[];",
      "}",
    ],
    {
      grids: ["export declare enum ToolbarItem {", "  Add = 0,", "  Print = 1,", "}"],
      treegrid: ["export declare enum ToolbarItem {", "  Indent = 0,", "  Outdent = 1,", "}"],
    },
  );
  const grid = generate(parseTable(table), { slice: "FusionGrid", root: { module: "api", name: "Grid" }, summary: "A grid.", generic: null });
  const tree = generate(parseTable(table), { slice: "FusionTreeGrid", root: { module: "api", name: "TreeGrid" }, summary: "A tree grid.", generic: null });
  assert.deepEqual(
    [lines(grid), lines(tree), declaration(grid).includes("    Print = 1,"), declaration(tree).includes("    Outdent = 1,")],
    [
      ["public Property<FusionGridToolbarItem> Item => Property<FusionGridToolbarItem>();", "public Property<IReadOnlyList<FusionGridToolbarItem>> Toolbar => Property<IReadOnlyList<FusionGridToolbarItem>>();"],
      ["public Property<FusionTreeGridToolbarItem> Item => Property<FusionTreeGridToolbarItem>();", "public Property<IReadOnlyList<FusionTreeGridToolbarItem>> Toolbar => Property<IReadOnlyList<FusionTreeGridToolbarItem>>();"],
      true,
      true,
    ],
  );
});

invariant("A string member whose declared text joins string with a union of literals reads the union its own declaration names, so two packages that each declare a union of one name each keep their own.", () => {
  const table = extracted(
    ['import { Action } from "grids";', "", "export declare class Grid {", "  requestType: Action | string;", "}"],
    {
      grids: ["export declare type Action = 'paging' | 'sorting';", "export interface ActionArgs {", "  requestType: Action;", "}"],
      documenteditor: ["export declare type Action = 'Insert' | 'Delete';", "export interface HistoryInfo {", "  action: Action;", "}"],
    },
  );
  const grid = generate(parseTable(table), { slice: "FusionGrid", root: { module: "api", name: "Grid" }, summary: "A grid.", generic: null });
  assert.deepEqual(
    [lines(grid), declaration(grid).includes('[JsonStringEnumMemberName("sorting")]'), declaration(grid).includes('[JsonStringEnumMemberName("Insert")]')],
    [["public Property<FusionGridRequestType> RequestType => Property<FusionGridRequestType>();"], true, false],
  );
});

invariant("A member EJ2 names with a capital beside one it names in camelCase that differs only by that capital gets no door, since a door reaches the camelCase of its C# name, and a coverage line that names why.", () => {
  const result = gauge((t) => {
    t.holds(t.member("api:Gauge", "beforeActionData"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "BeforeActionData"), "read", "other", "", "string");
  });
  assert.deepEqual([lines(result), skipped(result, "BeforeActionData")], [["public Property<string> BeforeActionData => Property<string>();"], "differs from a member EJ2 names in camelCase only by its capital, and a door reaches the camelCase of its C# name"]);
});

invariant("A list EJ2 writes as text is a list of its type.", () => {
  const result = gauge((t) => {
    t.type("api:Cell", "Cell");
    t.holds(t.member("api:Cell", "label"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "dates"), "read", "other", "", "Date[]");
    t.holds(t.member("api:Gauge", "cells"), "read", "other", "", "Cell[]");
  });
  assert.deepEqual(lines(result), ["public LiveObjects<Cell> Cells => LiveObjects<Cell>();", "public Property<IReadOnlyList<DateTime>> Dates => Property<IReadOnlyList<DateTime>>();", "public Property<string> Label => Property<string>();"]);
});

invariant("A list of lists has no door, and its coverage line names it.", () => {
  const result = gauge((t) => {
    t.type("api:Cell", "Cell");
    t.holds(t.member("api:Cell", "label"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "cells"), "read", "items", "api:Cell");
    t.holds(t.member("api:Gauge", "levels"), "read", "items", "", "Cell[]");
    t.holds(t.member("api:Gauge", "dates"), "read", "other", "", "Date[]");
    t.holds(t.member("api:Gauge", "spans"), "read", "items", "", "Date[]");
  });
  assert.deepEqual([lines(result), skipped(result, "levels"), skipped(result, "spans")], [["public LiveObjects<Cell> Cells => LiveObjects<Cell>();", "public Property<IReadOnlyList<DateTime>> Dates => Property<IReadOnlyList<DateTime>>();", "public Property<string> Label => Property<string>();"], "holds other Cell[][]", "holds other Date[][]"]);
});

invariant("A union of two forms is a door for each, the second named by its form: Number, Boolean, Date, List, Element, Elements, Object or Objects.", () => {
  const result = gauge((t) => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    t.holds(t.member("lib.dom:HTMLElement", "id"), "read", "other", "", "string");
    t.type("api:Format", "Format");
    t.holds(t.member("api:Format", "skeleton"), "read", "other", "", "string");
    const target = t.member("api:Gauge", "target");
    t.holds(target, "read", "object", "lib.dom:HTMLElement", "", 0);
    t.holds(target, "read", "other", "", "string", 1);
    const format = t.member("api:Gauge", "format");
    t.holds(format, "read", "other", "", "string", 0);
    t.holds(format, "read", "object", "api:Format", "", 1);
    const level = t.member("api:Gauge", "level");
    t.holds(level, "read", "other", "", "number", 0);
    t.holds(level, "read", "items", "", "number", 1);
  });
  assert.deepEqual(lines(result), [
    "public Property<string> Format => Property<string>();",
    "public WriteOnly<FusionGaugeFormat> FormatObject => WriteOnly<FusionGaugeFormat>(name: \"format\");",
    "public Property<double> Level => Property<double>();",
    "public Property<IReadOnlyList<double>> LevelList => Property<IReadOnlyList<double>>(name: \"level\");",
    "public Property<string> Target => Property<string>();",
    "public HTMLElement TargetElement => LiveObject<HTMLElement>(name: \"target\");",
    "public Property<string> Id => Property<string>();",
  ]);
});

invariant("A nested object is mirrored at any depth, each type once.", () => {
  const result = gauge((t) => {
    t.type("api:Outer", "Outer");
    t.type("api:Inner", "Inner");
    t.type("api:Spot", "Spot");
    t.holds(t.member("api:Spot", "x"), "read", "other", "", "number");
    t.holds(t.member("api:Spot", "back"), "read", "object", "api:Outer");
    t.holds(t.member("api:Inner", "spot"), "read", "object", "api:Spot");
    t.holds(t.member("api:Outer", "inner"), "read", "object", "api:Inner");
    t.holds(t.member("api:Gauge", "outer"), "read", "object", "api:Outer");
  });
  assert.deepEqual(
    result.classes.map((entry) => entry.name),
    ["OuterObject", "Inner", "Spot"],
  );
});

invariant("A member the slice names under valueTyped holds the component's value type.", () => {
  const build = (t: Table): void => {
    t.holds(t.member("api:Gauge", "max"), "read", "other", "", "number");
    t.holds(t.member("api:Gauge", "value"), "read", "other", "", "number");
    const change = t.member("api:Gauge", "change", "property", { callable: true });
    t.holds(change, "read", "function", "api:Fn");
    t.holds(t.signature(change), "returns", "other", "", "void");
  };
  assert.deepEqual(lines(gauge(build, "probe\t1\t33.1.47", { generic: "TValue", input: { value: "value", committedBy: "change" }, valueTyped: ["max"] })), [
    "public Event Change => Event();",
    "public Property<TValue> Max => Property<TValue>();",
    "public Property<TValue> Value => Property<TValue>();",
  ]);
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { generic: "TValue", input: { value: "value", committedBy: "change" }, valueTyped: ["min"] }), {
    id: "valueTypedUnheld",
    message: "valueTyped names min, which no member of FusionGauge holds",
  });
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { valueTyped: ["max"] }), { id: "valueTypedNotGeneric", message: "valueTyped names members of the value's type, and FusionGauge has no generic value" });
});

invariant("A record member whose EJ2 name is no C# identifier is left out, and a required one leaves its type no record.", () => {
  const build =
    (required: boolean) =>
    (t: Table): void => {
      t.type("api:IStyle", "IStyle");
      t.holds(t.member("api:IStyle", "fill", "property", { optional: true }), "read", "other", "", "string");
      t.holds(t.member("api:IStyle", "clip-path", "property", { optional: !required }), "read", "other", "", "string");
      t.holds(t.parameter(t.signature(t.member("api:Gauge", "paint", "method", { callable: true })), "style", 0), "value", "object", "api:IStyle");
    };
  const optional = gauge(build(false));
  assert.equal(lines(optional)[0], "public void Paint(Arg<FusionGaugeStyle> style) => Method([style]);");
  assert.deepEqual(unfound(declaration(optional), ["public string? Fill { get; init; }"]), []);
  assert.equal(declaration(optional).toLowerCase().includes("clip"), false);
  assert.equal(lines(gauge(build(true)))[0], "public void Paint(TypedSource<IStyle> style) => Method([(Arg<IStyle>)style]);");
});

invariant("A class takes its EJ2 type's name in PascalCase, and its Mirrors keeps EJ2's.", () => {
  const result = gauge((t) => {
    t.type("api:obj", "obj");
    t.holds(t.member("api:obj", "id"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "item"), "read", "object", "api:obj");
  });
  assert.deepEqual(
    result.classes.map((entry) => [entry.name, entry.mirror]),
    [["Obj", "obj"]],
  );
});

invariant("A type EJ2 also names by an alias takes its declaration's name, a type only a file-local alias names is read as the anonymous type it is, and a type only an exported alias names takes the alias's.", () => {
  const table = extracted(
    [
      "declare type HTEle = Header;",
      "declare type obj = {",
      "  [key: string]: object;",
      "};",
      "export declare type Caption = Label;",
      "export interface Header {",
      "  id: string;",
      "}",
      "export interface Label {",
      "  text: string;",
      "}",
      "export declare type Offsets = {",
      "  top: number;",
      "};",
      "export declare class Tab {",
      "  readonly caption: Caption;",
      "  readonly element: HTEle;",
      "  readonly position: Offsets;",
      "  addItems(items: obj[] | obj): void;",
      "}",
    ],
    {},
  );
  const result = generate(parseTable(table), { slice: "FusionTab", root: { module: "api", name: "Tab" }, summary: "Tab.", generic: null });
  assert.deepEqual(
    [result.classes.map((entry) => [entry.name, entry.mirror]), lines(result).filter((line) => line.includes("AddItems"))],
    [
      [
        ["Label", "Label"],
        ["Header", "Header"],
        ["Offsets", "Offsets"],
      ],
      ["public void AddItems<TRow>(Arg<TRow> items) => Method([items]);", "public void AddItems<TRow>(Arg<IReadOnlyList<TRow>> items) => Method([items]);"],
    ],
  );
});

invariant("A type EJ2 declares twice under one name in one module gets no mirror, and a member or a payload that holds it gets no door.", () => {
  const build =
    (twice: boolean) =>
    (t: Table): void => {
      t.row("type", "api:Pair@1", "api", "Pair", "interface", "Pair");
      if (twice) t.row("type", "api:Pair@2", "api", "Pair", "interface", "Pair");
      t.holds(t.member("api:Pair@1", "left"), "read", "other", "", "string");
      t.holds(t.member("api:Gauge", "current"), "read", "object", "api:Pair@1");
      const paired = t.member("api:Gauge", "paired", "property", { callable: true });
      t.holds(paired, "read", "function", "api:Fn");
      const signature = t.signature(paired);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:Pair@1");
    };
  assert.deepEqual(lines(gauge(build(false))), ["public Pair Current => LiveObject<Pair>();", "public Event<Pair> Paired => Event<Pair>();", "public Property<string> Left => Property<string>();"]);
  const twice = gauge(build(true));
  assert.deepEqual([skipped(twice, "current"), skipped(twice, "paired"), twice.classes.length], [TWIN, "its payload is " + TWIN, 0]);
});

invariant("The input names a readable door and an event door of the component, or the generator stops.", () => {
  const build = (t: Table): void => {
    const value = t.member("api:Gauge", "value");
    t.holds(value, "read", "other", "", "string", 0);
    t.holds(value, "read", "other", "", "number", 1);
    t.holds(t.member("api:Gauge", "label"), "read", "other", "", "string");
    const change = t.member("api:Gauge", "change", "property", { callable: true });
    t.holds(change, "read", "function", "api:Fn");
    t.holds(t.signature(change), "returns", "other", "", "void");
  };
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { input: { value: "value", committedBy: "change" } }), {
    id: "inputUnreadable",
    message: "input names value, which has no readable door on FusionGauge: Value as WriteOnly and ValueNumber as WriteOnly",
  });
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { input: { value: "label", committedBy: "changed" } }), { id: "inputNoEvent", message: "input names the event changed, which FusionGauge has no event door for" });
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { input: { value: "caption", committedBy: "change" } }), {
    id: "inputUnreadable",
    message: "input names caption, which has no readable door on FusionGauge: no member of that name",
  });
  assert.doesNotThrow(() => gauge(build, "probe\t1\t33.1.47", { input: { value: "label", committedBy: "change" } }));
  const files = (t: Table): void => {
    build(t);
    t.type("api:FileInfo", "FileInfo");
    t.holds(t.member("api:FileInfo", "name"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "files"), "read", "items", "api:FileInfo");
  };
  assert.equal(lines(gauge(files, "probe\t1\t33.1.47", { input: { value: "files", committedBy: "change" } }))[1], "public LiveObjects<FileInfo> Files => LiveObjects<FileInfo>();");
});

invariant("An input value EJ2 types as a union of scalars takes the type the probe read.", () => {
  const build = (t: Table): void => {
    const value = t.member("api:Gauge", "value");
    t.holds(value, "read", "other", "", "string", 0);
    t.holds(value, "read", "other", "", "number", 1);
    const change = t.member("api:Gauge", "change", "property", { callable: true });
    t.holds(change, "read", "function", "api:Fn");
    t.holds(t.signature(change), "returns", "other", "", "void");
  };
  const read = (readsNull: boolean): SliceModel =>
    gauge(build, "probe\t1\t33.1.47\nmember\tapi\tGauge\tvalue\tproperty\tfalse\t" + String(readsNull) + "\tfalse\tstring", { input: { value: "value", committedBy: "change" } });
  assert.deepEqual(lines(read(false)), ["public Event Change => Event();", "public Property<string> Value => Property<string>();"]);
  assert.deepEqual(lines(read(true)), ["public Event Change => Event();", "public ReadOnly<string?> Value => ReadOnly<string?>();"]);
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { input: { value: "value", committedBy: "change" } }), {
    id: "inputUnreadable",
    message: "input names value, which has no readable door on FusionGauge: Value as WriteOnly and ValueNumber as WriteOnly",
  });
});

invariant("A member the probe saw hold null reads null, though EJ2 types it without null.", () => {
  const build = (t: Table): void => {
    t.type("api:ChangeArgs", "ChangeArgs");
    t.holds(t.member("api:ChangeArgs", "value"), "read", "other", "", "string");
    t.row("type", "lib:Object", "lib.es5", "Object", "interface", "Object");
    t.holds(t.member("api:ChangeArgs", "data"), "read", "object", "lib:Object");
    const id = t.member("api:Gauge", "change", "property", { callable: true });
    t.holds(id, "read", "function", "api:Fn");
    const signature = t.signature(id);
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "args", 0), "value", "object", "api:ChangeArgs");
  };
  const row = (readsNull: boolean): string =>
    "probe\t1\t33.1.47\nobserved\tchange\t2\nmember\tapi\tChangeArgs\tvalue\tproperty\tfalse\t" + String(readsNull) + "\tfalse\tstring\nmember\tapi\tChangeArgs\tdata\tproperty\tfalse\t" + String(readsNull) + "\tfalse\trow";
  assert.deepEqual(lines(gauge(build, row(false))).slice(1), ["public Property<TRow> Data<TRow>() => Property<TRow>();", "public Property<string> Value => Property<string>();"]);
  assert.deepEqual(lines(gauge(build, row(true))).slice(1), ["public ReadOnly<TRow?> Data<TRow>() => ReadOnly<TRow?>();", "public ReadOnly<string?> Value => ReadOnly<string?>();"]);
});

invariant("A live object member EJ2 declares that the probe saw absent from an object it recorded reads nullable, as one the probe saw hold null does, and a value member it saw absent keeps its type.", () => {
  const build = (t: Table): void => {
    t.type("api:SelectArgs", "SelectArgs");
    t.type("api:Item", "Item");
    t.holds(t.member("api:Item", "label"), "read", "other", "", "string");
    t.holds(t.member("api:SelectArgs", "index"), "read", "other", "", "number");
    t.holds(t.member("api:SelectArgs", "item"), "read", "object", "api:Item");
    const id = t.member("api:Gauge", "select", "property", { callable: true });
    t.holds(id, "read", "function", "api:Fn");
    const signature = t.signature(id);
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "args", 0), "value", "object", "api:SelectArgs");
  };
  const row = (absent: boolean): string =>
    "probe\t1\t33.1.47\nobserved\tselect\nmember\tapi\tSelectArgs\tindex\tproperty\t" + String(absent) + "\tfalse\tfalse\tnumber\nmember\tapi\tSelectArgs\titem\tproperty\t" + String(absent) + "\tfalse\tfalse\tobject";
  const doors = (absent: boolean): readonly string[] => lines(gauge(build, row(absent))).filter((line) => line.includes(" Index ") || line.includes(" Item "));
  assert.deepEqual(doors(false), ["public Property<int> Index => Property<int>();", "public Item Item => LiveObject<Item>();"]);
  assert.deepEqual(doors(true), ["public Property<int> Index => Property<int>();", "public Item Item => LiveObject<Item>(nullable: true);"]);
});

invariant("A row that reads null and refuses a null write is read-only, like a value.", () => {
  const result = gauge((t) => {
    t.row("type", "lib:Object", "lib.es5", "Object", "interface", "Object");
    t.holds(t.member("api:Gauge", "data", "property", { readsNull: true }), "read", "object", "lib:Object");
    t.type("api:Args", "Args");
    const pick = t.member("api:Args", "data", "property", { readsNull: true });
    t.holds(pick, "read", "object", "lib:Object", "", 0);
    t.holds(pick, "read", "items", "lib:Object", "", 1);
    t.holds(t.member("api:Gauge", "args"), "read", "object", "api:Args");
  });
  assert.deepEqual(lines(result), [
    "public ArgsObject Args => LiveObject<ArgsObject>();",
    "public ReadOnly<TRow?> Data<TRow>() => ReadOnly<TRow?>();",
    "public ReadOnly<TRow?> Data<TRow>() => ReadOnly<TRow?>();",
    "public Property<IReadOnlyList<TRow>> DataRows<TRow>() => Property<IReadOnlyList<TRow>>(name: \"data\");",
  ]);
});

invariant("An EJ2 model object is read by its properties, never by EJ2's plumbing around them.", () => {
  class ChildProperty {
    readonly parentObj = {};
    readonly propName = "items";
    readonly properties: object;

    constructor(properties: object) {
      this.properties = properties;
    }
  }
  class Base {
    readonly moduleLoader = {};
    readonly activeIndex = 0;
    readonly properties: object;

    constructor(properties: object) {
      this.properties = properties;
    }
  }
  Object.assign(globalThis, { ej: { base: { ChildProperty, Base } } });
  try {
    const seeded = { held: [], rows: [], exported: exportedNames((globalThis as unknown as { readonly ej: Readonly<Record<string, unknown>> }).ej), component: () => undefined };
    assert.deepEqual(describe(new ChildProperty({ text: "Edit", id: "edit" }), 0, seeded), { type: "object", members: { text: { type: "string" }, id: { type: "string" } }, plain: false, chain: ["base.ChildProperty"] });
    assert.deepEqual(describe({ parentObj: {}, propName: "items" }, 0, seeded), { type: "object", members: { parentObj: { type: "object", members: {}, plain: true }, propName: { type: "string" } }, plain: true });
    assert.deepEqual(describe(new Base({ enabled: true, placeholder: "Stay", blur: () => undefined }), 0, seeded), { type: "object", members: { enabled: { type: "boolean" }, placeholder: { type: "string" } }, plain: false, chain: ["base.Base"] });
  } finally {
    Reflect.deleteProperty(globalThis, "ej");
  }
});

invariant("The probe marks an object plain only when its prototype is Object's or null, records each constructor along any other object's prototype chain by the name window.ej exports it under, else by the first path of EJ2 model properties, in the order of their keys, from the probed component to an instance of it, so the generator finds its declaration through the type that path declares, else as unexported, and records a mirror plain only when every object it saw there was, with each chain it saw there once.", () => {
  class ChildProperty {
    readonly properties: object;

    constructor(properties: object) {
      this.properties = properties;
    }
  }
  class Base {
    readonly properties: object;

    constructor(properties: object) {
      this.properties = properties;
    }
  }
  class CheckBoxFilterBase {
    readonly searchBox = "Search";
  }
  class ExcelFilterBase extends CheckBoxFilterBase {}
  class Unlisted {
    readonly token = "t";
  }
  class UnlistedChild extends Unlisted {}
  class Kanban extends Base {}
  class Columns extends ChildProperty {}
  class DialogSettings extends ChildProperty {}
  class DialogFields extends ChildProperty {}
  class Settings extends ChildProperty {}
  class Stray extends ChildProperty {}
  Object.assign(globalThis, { ej: { base: { ChildProperty, Base }, grids: { CheckBoxFilterBase, ExcelFilterBase }, kanban: { Kanban } } });
  try {
    const board = new Kanban({
      swimlaneSettings: new Settings({ keyField: "ward" }),
      keyField: "status",
      columns: [new Columns({ headerText: "To give" }), new Columns({ headerText: "Given" })],
      dialogSettings: new DialogSettings({ fields: [new DialogFields({ text: "Medicine" })] }),
      cardSettings: new Settings({ headerField: "id" }),
    });
    const seeded = { held: [], rows: [], exported: exportedNames((globalThis as unknown as { readonly ej: Readonly<Record<string, unknown>> }).ej), component: () => board };
    const described = [
      describe({ caption: "Ward" }, 0, seeded),
      describe(Object.assign(Object.create(null) as object, { caption: "Ward" }), 0, seeded),
      describe(new ChildProperty({ caption: "Ward" }), 0, seeded),
      describe(new Base({ caption: "Ward" }), 0, seeded),
      describe(new ExcelFilterBase(), 0, seeded),
      describe(new UnlistedChild(), 0, seeded),
      describe(new Columns({ headerText: "Given" }), 0, seeded),
      describe(new DialogFields({ text: "Dose" }), 0, seeded),
      describe(new Settings({ headerField: "ward" }), 0, seeded),
      describe(new Stray({ caption: "Ward" }), 0, seeded),
    ];
    assert.deepEqual(
      described.map((value) => [value.plain, value.chain]),
      [
        [true, undefined],
        [true, undefined],
        [false, ["base.ChildProperty"]],
        [false, ["base.Base"]],
        [false, ["grids.ExcelFilterBase", "grids.CheckBoxFilterBase"]],
        [false, ["unexported", "unexported"]],
        [false, ["kanban.Kanban.columns", "base.ChildProperty"]],
        [false, ["kanban.Kanban.dialogSettings.fields", "base.ChildProperty"]],
        [false, ["kanban.Kanban.cardSettings", "base.ChildProperty"]],
        [false, ["unexported", "base.ChildProperty"]],
      ],
    );
  } finally {
    Reflect.deleteProperty(globalThis, "ej");
  }
  const call = (plain: boolean, chain?: readonly string[]): Call => ({ name: "change", value: { type: "object", members: { caption: { type: "string" } }, plain, ...(chain === undefined ? {} : { chain }) }, rest: [] });
  const input = (seen: readonly Call[]): RecordInput => ({
    ej2: "33.1.47",
    root: { module: "api", name: "Gauge" },
    watched: [{ name: "change", target: { module: "api", mirror: "Gauge.change", named: false } }],
    seen,
    input: "",
    reads: [],
    takesNull: [],
    fluent: [],
    answersNull: [],
  });
  assert.deepEqual(recordRows(input([call(true), call(true)])), [
    "probe\t1\t33.1.47",
    "observed\tchange",
    "argument\tchange\t0\tobject\tfalse",
    "type\tapi\tGauge.change",
    "plain\tapi\tGauge.change",
    "member\tapi\tGauge.change\tcaption\tproperty\tfalse\tfalse\tfalse\tstring",
  ]);
  const chained = recordRows(input([call(true), call(false, ["grids.ExcelFilterBase", "grids.CheckBoxFilterBase"]), call(false, ["unexported"]), call(false, ["grids.ExcelFilterBase", "grids.CheckBoxFilterBase"])]));
  assert.deepEqual(chained, [
    "probe\t1\t33.1.47",
    "observed\tchange",
    "argument\tchange\t0\tobject\tfalse",
    "type\tapi\tGauge.change",
    "chain\tapi\tGauge.change\tgrids.ExcelFilterBase grids.CheckBoxFilterBase",
    "chain\tapi\tGauge.change\tunexported",
    "member\tapi\tGauge.change\tcaption\tproperty\tfalse\tfalse\tfalse\tstring",
  ]);
  assert.deepEqual(readRecord(chained.join("\n"), "33.1.47").chains.get("api|Gauge.change"), ["grids.ExcelFilterBase", "grids.CheckBoxFilterBase", "unexported"]);
});

invariant("Two members of one class never share a C# name: the generator stops and names both.", () => {
  const build = (t: Table): void => {
    t.row("type", "lib:Function", "lib.es5", "Function", "interface", "Function");
    const id = t.member("api:Gauge", "itemTemplate");
    t.holds(id, "read", "other", "", "string", 0);
    t.holds(id, "read", "object", "lib:Function", "", 1);
  };
  const probe = (name: string): string =>
    "probe\t1\t33.1.47\nargument\titemTemplate\t0\tobject\tfalse\nargument\titemTemplate\t2\tstring\tfalse\ntype\tapi\tGauge.itemTemplate\nplain\tapi\tGauge.itemTemplate\nmember\tapi\tGauge.itemTemplate\t" + name + "\tproperty\tfalse\tfalse\tfalse\tstring";
  assert.throws(() => gauge(build, probe("propName")), { id: "clash", message: "ItemTemplateArgs would hold two members named PropName: propName as Argument and propName as Property" });
  assert.deepEqual(lines(gauge(build, probe("label"))).slice(2), ["public ReadOnly<string> PropName => Argument<string>(2);", "public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);", "public Property<string> Label => Property<string>();"]);
});

invariant("The probe removes EJ2's license notice alone, never an element EJ2 renders, a fixed one among them.", () => {
  const div = (zIndex: string, attributes: number, child: unknown, className = ""): { readonly tagName: string; readonly className: string; readonly style: { readonly zIndex: string; readonly position: string }; readonly attributes: { readonly length: number }; readonly firstElementChild: unknown } => ({
    tagName: "DIV",
    className,
    style: { zIndex, position: "fixed" },
    attributes: { length: attributes },
    firstElementChild: child,
  });
  assert.deepEqual([licenseNotice(div("999999999", 1, null)), licenseNotice(div("", 0, { style: { zIndex: "99999" } })), licenseNotice(div("", 1, null, "sf-license-validation-banner"))], [true, true, true]);
  assert.deepEqual([licenseNotice(div("1000000000", 2, null)), licenseNotice(div("", 1, null)), licenseNotice({ ...div("999999999", 1, null), tagName: "SPAN" }), licenseNotice({ ...div("", 1, null, "sf-license-validation-banner"), tagName: "SPAN" }), licenseNotice(div("", 1, null, "e-dialog"))], [false, false, false, false, false]);
});

invariant("A DOM element is a mirror of its DOM type holding only the closed list.", () => {
  const result = gauge((t) => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    const members: readonly (readonly [string, string])[] = [
      ["textContent", "string"],
      ["offsetWidth", "number"],
      ["innerHTML", "string"],
    ];
    for (const [name, text] of members) t.holds(t.member("lib.dom:HTMLElement", name, "readonly"), "read", "other", "", text);
    t.holds(t.member("api:Gauge", "element", "readonly"), "read", "object", "lib.dom:HTMLElement");
  });
  assert.deepEqual(lines(result), ["public HTMLElement Element => LiveObject<HTMLElement>();", "public ReadOnly<double> OffsetWidth => ReadOnly<double>();", "public ReadOnly<string> TextContent => ReadOnly<string>();"]);
});

invariant("A method EJ2 types as returning a promise uses MethodAsync.", () => {
  const result = gauge((t) => {
    const signature = t.signature(t.member("api:Gauge", "refresh", "method", { callable: true }), "promise");
    t.holds(signature, "returns", "other", "", "void");
  });
  assert.deepEqual(lines(result), ["public void Refresh() => MethodAsync();"]);
});

invariant("A callback that answers with a promise gets no door.", () => {
  const result = gauge((t) => {
    t.type("api:FormatArgs", "FormatArgs");
    t.holds(t.member("api:FormatArgs", "value"), "read", "other", "", "number");
    for (const [name, mode] of [
      ["format", "none"],
      ["confirm", "promise"],
    ] as const) {
      const id = t.member("api:Gauge", name, "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id, mode);
      t.holds(signature, "returns", "other", "", "string");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:FormatArgs");
    }
  });
  assert.deepEqual(
    [lines(result).filter((line) => line.includes("Callback")), skipped(result, "confirm")],
    [["public Callback<FormatArgs, string> Format => Callback<FormatArgs, string>();"], "a callback that answers with a promise"],
  );
});

invariant("A name that is no C# identifier gets no door.", () => {
  const result = gauge((t) => {
    t.holds(t.member("api:Gauge", "e-value"), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "value2"), "read", "other", "", "string");
  });
  assert.deepEqual([lines(result), skipped(result, "e-value")], [["public Property<string> Value2 => Property<string>();"], "not a C# identifier"]);
});

invariant("An untyped member the probe did not observe gets no door.", () => {
  const result = gauge(
    (t) => {
      t.type("api:ChangeArgs", "ChangeArgs");
      t.holds(t.member("api:ChangeArgs", "extra"), "read", "other", "", "Object");
      t.holds(t.member("api:ChangeArgs", "level"), "read", "other", "", "Object");
      const id = t.member("api:Gauge", "change", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:ChangeArgs", "");
    },
    "probe\t1\t33.1.47\nmember\tapi\tChangeArgs\tlevel\tproperty\tfalse\tfalse\tfalse\tnumber",
  );
  assert.deepEqual(
    [lines(result).filter((line) => line.includes("Extra") || line.includes("Level")), skipped(result, "extra")],
    [["public Property<double> Level => Property<double>();"], "untyped (any or Object), not observed by the probe"],
  );
});

invariant("A function that answers a value is a callback when its argument and answer have one type each.", () => {
  const result = gauge((t) => {
    t.type("api:FormatArgs", "FormatArgs");
    t.holds(t.member("api:FormatArgs", "value"), "read", "other", "", "number");
    const id = t.member("api:Gauge", "format", "property", { callable: true });
    t.holds(id, "read", "function", "api:Fn");
    const signature = t.signature(id);
    t.holds(signature, "returns", "other", "", "string");
    t.holds(t.parameter(signature, "args", 0), "value", "object", "api:FormatArgs");
  });
  assert.equal(lines(result)[0], "public Callback<FormatArgs, string> Format => Callback<FormatArgs, string>();");
});

invariant("An event whose argument is a DOM event takes the DOM event's mirror.", () => {
  const result = gauge(
    (t) => {
      t.row("type", "lib.dom:MouseEvent", "lib.dom", "MouseEvent", "interface", "MouseEvent");
      t.holds(t.member("lib.dom:MouseEvent", "clientX", "readonly"), "read", "other", "", "number");
      const id = t.member("api:Gauge", "resizing", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "other", "", "any");
    },
    "probe\t1\t33.1.47\nargument\tresizing\t0\tevent:MouseEvent\tfalse",
  );
  assert.deepEqual(lines(result), ["public Event<MouseEvent> Resizing => Event<MouseEvent>();", "public ReadOnly<double> ClientX => ReadOnly<double>();"]);
});

invariant("The probe fills a payload member EJ2's type lacks, and a seeded row overrides EJ2's type.", () => {
  const result = gauge(
    (t) => {
      t.type("api:SelectArgs", "SelectArgs");
      t.type("api:Fields", "Fields");
      t.holds(t.member("api:Fields", "text"), "read", "other", "", "string");
      t.holds(t.member("api:SelectArgs", "itemData"), "read", "object", "api:Fields");
      const id = t.member("api:Gauge", "select", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:SelectArgs");
    },
    "probe\t1\t33.1.47\nplain\tapi\tSelectArgs\nmember\tapi\tSelectArgs\titemData\tproperty\tfalse\tfalse\tfalse\trow\nmember\tapi\tSelectArgs\tname\tproperty\tfalse\tfalse\tfalse\tstring",
  );
  assert.deepEqual(lines(result), ["public Event<SelectArgs> Select => Event<SelectArgs>();", "public Property<TRow> ItemData<TRow>() => Property<TRow>();", "public Property<string> Name => Property<string>();"]);
});

invariant("A generic component reads its held value as TValue and keeps value-free types in a non-generic twin.", () => {
  const result = generic((row) => {
    row("member", "api:Pick.value", "api:Pick", "value", "property", false, true, true, false);
    row("holds", "v/0", "member", "api:Pick.value", "read", 0, "other", "", "string");
    row("member", "api:Pick.range", "api:Pick", "range", "property", false, false, false, false);
    row("holds", "g/0", "member", "api:Pick.range", "read", 0, "object", "api:Range", "");
    row("type", "api:ChangeArgs", "api", "ChangeArgs", "interface", "ChangeArgs");
    row("member", "api:Pick.change", "api:Pick", "change", "property", false, false, false, true);
    row("holds", "c/0", "member", "api:Pick.change", "read", 0, "function", "api:Fn", "");
    row("signature", "c/s", "member", "api:Pick.change", 0, "none", false, false);
    row("holds", "c/s/r", "signature", "c/s", "returns", 0, "other", "", "void");
    row("parameter", "c/s/p", "c/s", 0, false, false);
    row("holds", "c/s/p/v", "parameter", "c/s/p", "value", 0, "object", "api:ChangeArgs", "");
  }, "probe\t1\t33.1.47\nplain\tapi\tChangeArgs\nmember\tapi\tChangeArgs\tvalue\tproperty\tfalse\tfalse\tfalse\tvalue");
  const text = declaration(result);
  assert.deepEqual(unfound(text, ["public sealed class FusionPick<TValue> : FusionComponent, IInputComponent"]), []);
  assert.deepEqual(unfound(text, ["public Property<TValue?> Value => Property<TValue?>();"]), []);
  assert.deepEqual(unfound(text, ["public FusionPick.RangeObject Range => LiveObject<FusionPick.RangeObject>();"]), []);
  assert.deepEqual(unfound(text, ["public static class FusionPick\n{\n", "public sealed class RangeObject : JsObject"]), []);
  assert.deepEqual(unfound(text, ["public sealed class ChangeArgs : JsObject\n    {", "public Property<TValue> Value => Property<TValue>();"]), []);
});

invariant("The shared DataManager gets no door on a component.", () => {
  const result = gauge((t) => {
    t.row("type", "dm:DataManager", "@syncfusion/ej2-data", "DataManager", "class", "DataManager");
    t.holds(t.member("api:Gauge", "source"), "read", "object", "dm:DataManager");
    const signature = t.signature(t.member("api:Gauge", "bind", "method", { callable: true }));
    t.holds(t.parameter(signature, "manager", 0), "value", "object", "dm:DataManager");
    const optional = t.signature(t.member("api:Gauge", "run", "method", { callable: true }));
    t.holds(optional, "returns", "other", "", "void");
    t.holds(t.parameter(optional, "manager", 0, true), "value", "object", "dm:DataManager");
  });
  assert.deepEqual([lines(result), skipped(result, "source"), skipped(result, "bind"), skipped(result, "run")], [[], skipTexts.shared, skipTexts.shared, skipTexts.shared]);
});

invariant("Two unions that would share an enum name are told apart by their owner, never by a number.", () => {
  const result = gauge((t) => {
    t.type("api:Edit", "EditSettingsModel");
    t.type("api:Filter", "FilterSettingsModel");
    const edit = t.member("api:Edit", "mode");
    t.holds(edit, "read", "other", "", "\"Normal\"", 0);
    t.holds(edit, "read", "other", "", "\"Batch\"", 1);
    const filter = t.member("api:Filter", "mode");
    t.holds(filter, "read", "other", "", "\"Menu\"", 0);
    t.holds(filter, "read", "other", "", "\"Excel\"", 1);
    t.holds(t.member("api:Gauge", "editSettings"), "read", "object", "api:Edit");
    t.holds(t.member("api:Gauge", "filterSettings"), "read", "object", "api:Filter");
  });
  assert.deepEqual(
    result.enums.map((entry) => entry.name),
    ["FusionGaugeEditSettingsMode", "FusionGaugeFilterSettingsMode"],
  );
});

invariant("A record name that clashes takes its EJ2 module, never a number.", () => {
  const result = gauge((t) => {
    t.row("type", "g:Export", "@syncfusion/ej2-grids", "Export", "interface", "Export");
    t.row("type", "p:Export", "@syncfusion/ej2-pivotview", "Export", "interface", "Export");
    t.holds(t.member("g:Export", "fileName"), "read", "other", "", "string");
    t.holds(t.member("p:Export", "sheet"), "read", "other", "", "string");
    t.holds(t.parameter(t.signature(t.member("api:Gauge", "exportGrid", "method", { callable: true })), "options", 0), "value", "object", "g:Export");
    t.holds(t.parameter(t.signature(t.member("api:Gauge", "exportPivot", "method", { callable: true })), "options", 0), "value", "object", "p:Export");
  });
  assert.deepEqual(
    result.records.map((entry) => entry.name),
    ["FusionGaugeExport", "FusionGaugePivotviewExport"],
  );
});

invariant("A class name that clashes takes Object, then its EJ2 module, never a number.", () => {
  const result = gauge((t) => {
    t.row("type", "g:Toolbar", "@syncfusion/ej2-grids", "Toolbar", "interface", "Toolbar");
    t.row("type", "n:Toolbar", "@syncfusion/ej2-navigations", "Toolbar", "interface", "Toolbar");
    t.holds(t.member("g:Toolbar", "height"), "read", "other", "", "number");
    t.holds(t.member("n:Toolbar", "width"), "read", "other", "", "number");
    t.holds(t.member("api:Gauge", "toolbar"), "read", "object", "g:Toolbar");
    t.holds(t.member("api:Gauge", "strip"), "read", "object", "n:Toolbar");
  });
  assert.deepEqual(
    result.classes.map((entry) => entry.name),
    ["ToolbarObject", "GridsToolbar"],
  );
});

invariant("A class name that names a type a slice writes takes Object, as a clash does.", () => {
  const result = gauge((t) => {
    t.type("api:DateTime", "DateTime");
    t.holds(t.member("api:DateTime", "interval"), "read", "other", "", "number");
    t.type("api:Range", "Range");
    t.holds(t.member("api:Range", "start"), "read", "other", "", "number");
    t.holds(t.member("api:Gauge", "axis"), "read", "object", "api:DateTime");
    t.holds(t.member("api:Gauge", "scale"), "read", "object", "api:Range");
  });
  assert.deepEqual(
    result.classes.map((entry) => entry.name),
    ["DateTimeObject", "Range"],
  );
});

invariant("A plain-data argument or return is a record the page builds, and a member of that type stays a live mirror.", () => {
  const result = gauge((t) => {
    t.type("api:IIndex", "IIndex");
    t.holds(t.member("api:IIndex", "rowIndex", "property", { optional: true }), "read", "other", "", "number");
    t.holds(t.member("api:IIndex", "cellIndex", "property", { optional: true }), "read", "other", "", "number");
    t.holds(t.member("api:Gauge", "focused"), "read", "object", "api:IIndex");
    t.holds(t.signature(t.member("api:Gauge", "getCell", "method", { callable: true })), "returns", "object", "api:IIndex");
    t.holds(t.parameter(t.signature(t.member("api:Gauge", "selectCell", "method", { callable: true })), "cellIndex", 0), "value", "object", "api:IIndex");
  });
  assert.deepEqual(lines(result), [
    "public IIndex Focused => LiveObject<IIndex>();",
    "public MethodResult<FusionGaugeIndex> GetCell() => Method<FusionGaugeIndex>();",
    "public void SelectCell(Arg<FusionGaugeIndex> cellIndex) => Method([cellIndex]);",
    "public Property<int> CellIndex => Property<int>(optional: true);",
    "public Property<int> RowIndex => Property<int>(optional: true);",
  ]);
  assert.deepEqual(
    unfound(declaration(result), [
      "public sealed class FusionGaugeIndex\n{\n    /// <summary>EJ2's cellIndex.</summary>\n    [JsonPropertyName(\"cellIndex\")]\n    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]\n    public int? CellIndex { get; init; }",
    ]),
    [],
  );
});

invariant("An async return keeps values, row lists and records, and never a single untyped row.", () => {
  const result = gauge((t) => {
    t.row("type", "lib:Object", "lib.es5", "Object", "interface", "Object");
    t.holds(t.signature(t.member("api:Gauge", "getRecords", "method", { callable: true }), "mixed"), "returns", "items", "lib:Object");
    t.holds(t.signature(t.member("api:Gauge", "export", "method", { callable: true }), "promise"), "returns", "other", "", "any");
    t.holds(t.signature(t.member("api:Gauge", "measure", "method", { callable: true }), "promise"), "returns", "other", "", "number");
    t.type("api:Reading", "Reading");
    t.holds(t.member("api:Reading", "level"), "read", "other", "", "number");
    t.holds(t.signature(t.member("api:Gauge", "fetchReading", "method", { callable: true }), "promise"), "returns", "object", "api:Reading");
  });
  assert.deepEqual(lines(result), [
    "public void Export() => MethodAsync();",
    "public MethodResult<FusionGaugeReading> FetchReading() => MethodAsync<FusionGaugeReading>();",
    "public MethodResult<IReadOnlyList<TRow>> GetRecords<TRow>() => MethodAsync<IReadOnlyList<TRow>>();",
    "public MethodResult<double> Measure() => MethodAsync<double>();",
  ]);
});

invariant("A parameter that names fields takes one Field, never a list of strings.", () => {
  const result = gauge((t) => {
    const keys = t.parameter(t.signature(t.member("api:Gauge", "hideColumns", "method", { callable: true })), "keys", 0);
    t.holds(keys, "value", "other", "", "string", 0);
    t.holds(keys, "value", "items", "", "string", 1);
  });
  assert.deepEqual(lines(result), ["public void HideColumns(Arg<Field> keys) => Method([keys]);"]);
});

invariant("The slice names an untyped or a union return's EJ2 type under returns.", () => {
  const build = (t: Table): void => {
    t.row("type", "lib:Object", "lib.es5", "Object", "interface", "Object");
    t.type("api:Changes", "Changes", "alias");
    t.holds(t.member("api:Changes", "addedRecords", "property", { optional: true }), "read", "items", "lib:Object");
    t.holds(t.signature(t.member("api:Gauge", "getChanges", "method", { callable: true })), "returns", "other", "", "any");
  };
  assert.deepEqual(lines(gauge(build)), ["public MethodResult<TRow?> GetChanges<TRow>() => Method<TRow?>();"]);
  assert.deepEqual(lines(gauge(build, "probe\t1\t33.1.47", { returns: { getChanges: "Changes" } })), ["public MethodResult<FusionGaugeChanges<TRow>> GetChanges<TRow>() => Method<FusionGaugeChanges<TRow>>();"]);
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { returns: { getChange: "Changes" } }), { id: "keyUnused", message: "returns names getChange, which no method of FusionGauge takes" });
  const union = (t: Table): void => {
    for (const name of ["One", "Many"]) {
      t.type("api:" + name, name);
      t.holds(t.member("api:" + name, "text"), "read", "other", "", "string");
    }
    const signature = t.signature(t.member("api:Gauge", "getSelected", "method", { callable: true }));
    t.holds(signature, "returns", "object", "api:One", "", 0);
    t.holds(signature, "returns", "object", "api:Many", "", 1);
  };
  assert.equal(skipped(gauge(union), "getSelected"), "a return that is a union");
  assert.deepEqual(lines(gauge(union, "probe\t1\t33.1.47", { returns: { getSelected: "Many" } })), ["public MethodResult<FusionGaugeMany> GetSelected() => Method<FusionGaugeMany>();"]);
});

invariant("The slice states an enum for a string parameter under literals, from EJ2's own table.", () => {
  const result = gauge((t) => t.holds(t.parameter(t.signature(t.member("api:Gauge", "filter", "method", { callable: true })), "op", 0), "value", "other", "", "string"), "probe\t1\t33.1.47", {
    literals: { "filter.op": { from: "data.DataUtil.fnOperators", values: { Equal: "equal", NotEqual: "notequal" } } },
  });
  assert.deepEqual(
    [lines(result), result.enums.map((entry) => [entry.name, entry.values.map((value) => value.cs + "=" + value.js)])],
    [["public void Filter(Arg<FusionGaugeOp> op) => Method([op]);"], [["FusionGaugeOp", ["Equal=equal", "NotEqual=notequal"]]]],
  );
  const twice = (t: Table): void => {
    for (const name of ["filter", "search"]) t.holds(t.parameter(t.signature(t.member("api:Gauge", name, "method", { callable: true })), "op", 0), "value", "other", "", "string");
  };
  const equal = { from: "data.DataUtil.fnOperators", values: { Equal: "equal" } };
  assert.deepEqual(lines(gauge(twice, "probe\t1\t33.1.47", { literals: { "filter.op": equal, "search.op": equal } })), ["public void Filter(Arg<FusionGaugeOp> op) => Method([op]);", "public void Search(Arg<FusionGaugeOp> op) => Method([op]);"]);
  assert.throws(() => gauge(twice, "probe\t1\t33.1.47", { literals: { "filter.op": equal, "search.op": { from: "data.DataUtil.fnOperators", values: { NotEqual: "notequal" } } } }), {
    id: "statedEnumsShareName",
    message: "two stated enums are both written as FusionGaugeOp",
  });
});

invariant("The slice pins a trailing parameter under fixed, and the door no longer takes it.", () => {
  const result = gauge(
    (t) => {
      const signature = t.signature(t.member("api:Gauge", "hide", "method", { callable: true }));
      t.holds(t.parameter(signature, "label", 0), "value", "other", "", "string");
      t.holds(t.parameter(signature, "by", 1, true), "value", "other", "", "string");
    },
    "probe\t1\t33.1.47",
    { fixed: { "hide.by": "field" } },
  );
  assert.deepEqual(lines(result), ["public void Hide(Arg<string> label) => Method([label, Fixed(\"field\")]);"]);
  const leading = (t: Table): void => {
    const signature = t.signature(t.member("api:Gauge", "hide", "method", { callable: true }));
    t.holds(t.parameter(signature, "by", 0), "value", "other", "", "string");
    t.holds(t.parameter(signature, "label", 1), "value", "other", "", "string");
  };
  assert.throws(() => gauge(leading, "probe\t1\t33.1.47", { fixed: { "hide.by": "field" } }), { id: "fixedNotTrailing", message: "hide: a fixed parameter follows only required ones" });
  assert.throws(() => gauge(leading, "probe\t1\t33.1.47", { fixed: { "show.by": "field" } }), { id: "keyUnused", message: "fixed names show.by, which no method of FusionGauge takes" });
});

invariant("An event door never takes optional.", () => {
  const result = gauge((t) => {
    t.type("api:ChangeArgs", "ChangeArgs");
    t.holds(t.member("api:ChangeArgs", "value"), "read", "other", "", "number");
    const id = t.member("api:Gauge", "change", "property", { callable: true, optional: true });
    t.holds(id, "read", "function", "api:Fn");
    const signature = t.signature(id);
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "args", 0), "value", "object", "api:ChangeArgs");
  });
  assert.equal(lines(result)[0], "public Event<ChangeArgs> Change => Event<ChangeArgs>();");
});

invariant("An event gets a door on the component and on a nested object whose class extends EJ2's Component, written as an EventedObject that listens by its callback properties, with the payload type EJ2 names and the component's plumbing, and an event of any other nested object a coverage line that names why.", () => {
  const event = (t: Table, owner: string, name: string, kind: string, ref = "", text = ""): void => {
    const id = t.member(owner, name, "property", { callable: true });
    t.holds(id, "read", "function", "api:Fn");
    const signature = t.signature(id);
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "args", 0), "value", kind, ref, text);
  };
  const build =
    (component: boolean) =>
    (t: Table): void => {
      t.row("type", "base:Component#1", "@syncfusion/ej2-base", "Component#1", "listed", "Component<HTMLElement>");
      t.type("api:Popup", "Popup", "class");
      if (component) t.row("base", "api:Popup", 0, "base:Component#1");
      t.type("api:ChangeArgs", "ChangeArgs");
      t.holds(t.member("api:ChangeArgs", "value"), "read", "other", "", "number");
      t.type("api:Settings", "Settings");
      t.holds(t.member("api:Gauge", "settings"), "read", "object", "api:Settings");
      t.holds(t.member("api:Gauge", "popup"), "read", "object", "api:Popup");
      for (const owner of ["api:Gauge", "api:Settings", "api:Popup"]) event(t, owner, "change", "object", "api:ChangeArgs");
      for (const owner of ["api:Gauge", "api:Popup"]) for (const name of ["close", "load"]) event(t, owner, name, "other", "", "any");
      event(t, "api:Popup", "created", "object", "api:ChangeArgs");
    };
  const probe = "probe\t1\t33.1.47\ntype\tapi\tGauge.load\nunraised\tclose";
  const events = (result: SliceModel): readonly string[] =>
    coverage(result)
      .split("\n")
      .filter((row) => ["change", "close", "created", "load"].includes(row.split("\t")[1] ?? ""));
  const component = gauge(build(true), probe);
  assert.deepEqual(lines(component), [
    "public Event<ChangeArgs> Change => Event<ChangeArgs>();",
    "public Event<LoadEventArgs> Load => Event<LoadEventArgs>();",
    "public PopupObject Popup => LiveObject<PopupObject>();",
    "public SettingsObject Settings => LiveObject<SettingsObject>();",
    "public Property<double> Value => Property<double>();",
    "public Event<ChangeArgs> Change => Event<ChangeArgs>();",
  ]);
  assert.deepEqual(
    unfound(declaration(component), [
      "public sealed class PopupObject : EventedObject\n    {\n        /// <inheritdoc />\n        protected override EventListening Listening => EventListening.CallbackProperties;\n\n        /// <summary>",
      "public Event<ChangeArgs> Change => Event<ChangeArgs>();",
      "public sealed class SettingsObject : JsObject",
    ]),
    [],
  );
  assert.deepEqual(events(component), [
    "FusionGauge\tchange\tdoor\tEvent<ChangeArgs>",
    "FusionGauge\tclose\tskip\t" + skipTexts.unraised,
    "FusionGauge\tload\tdoor\tEvent<LoadEventArgs>",
    "PopupObject\tchange\tdoor\tEvent<ChangeArgs>",
    "PopupObject\tclose\tskip\t" + skipTexts.untypedPayload,
    "PopupObject\tcreated\tskip\t" + skipTexts.plumbing,
    "PopupObject\tload\tskip\t" + skipTexts.untypedPayload,
    "SettingsObject\tchange\tskip\tan event of a nested object that is no EJ2 component: a page listens to a component's events alone",
  ]);
  const unheard = gauge(build(true), probe, { unheard: { close: "Gauge.render raises it as the gauge is built" } });
  assert.deepEqual(
    events(unheard).filter((row) => row.split("\t")[1] === "close"),
    ["FusionGauge\tclose\tskip\ta page never hears it: Gauge.render raises it as the gauge is built", "PopupObject\tclose\tskip\t" + skipTexts.untypedPayload],
  );
  const plain = gauge(build(false), probe);
  assert.deepEqual(unfound(declaration(plain), ["public sealed class PopupObject : JsObject", "public sealed class SettingsObject : JsObject"]), []);
  assert.deepEqual(events(plain), [
    "FusionGauge\tchange\tdoor\tEvent<ChangeArgs>",
    "FusionGauge\tclose\tskip\t" + skipTexts.unraised,
    "FusionGauge\tload\tdoor\tEvent<LoadEventArgs>",
    "PopupObject\tchange\tskip\tan event of a nested object that is no EJ2 component: a page listens to a component's events alone",
    "PopupObject\tclose\tskip\tan event of a nested object that is no EJ2 component: a page listens to a component's events alone",
    "PopupObject\tcreated\tskip\tan event of a nested object that is no EJ2 component: a page listens to a component's events alone",
    "PopupObject\tload\tskip\tan event of a nested object that is no EJ2 component: a page listens to a component's events alone",
    "SettingsObject\tchange\tskip\tan event of a nested object that is no EJ2 component: a page listens to a component's events alone",
  ]);
});

invariant("An event the slice names under unheard, one a page never hears, gets no door and a coverage line that carries the slice's reason.", () => {
  const build = (t: Table): void => {
    for (const [name, payload] of [
      ["change", "ChangeArgs"],
      ["load", "LoadArgs"],
    ] as const) {
      t.type("api:" + payload, payload);
      t.holds(t.member("api:" + payload, name + "Level"), "read", "other", "", "number");
      const id = t.member("api:Gauge", name, "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:" + payload);
    }
  };
  const reason = "Gauge.render raises it as the gauge is built, and a page listens once the gauge is built";
  const unheard = gauge(build, "probe\t1\t33.1.47", { unheard: { load: reason } });
  assert.deepEqual(lines(unheard), ["public Event<ChangeArgs> Change => Event<ChangeArgs>();", "public Property<double> ChangeLevel => Property<double>();"]);
  assert.equal(skipped(unheard, "load"), "a page never hears it: " + reason);
  assert.deepEqual(lines(gauge(build)), [
    "public Event<ChangeArgs> Change => Event<ChangeArgs>();",
    "public Event<LoadArgs> Load => Event<LoadArgs>();",
    "public Property<double> ChangeLevel => Property<double>();",
    "public Property<double> LoadLevel => Property<double>();",
  ]);
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { unheard: { loadLevel: reason } }), { message: "unheard names loadLevel, which is no event of FusionGauge" });
});

invariant("An event the slice names under hand, one whose door the slice's hand part declares, gets no generated door and a coverage line that carries the slice's reason.", () => {
  const build = (t: Table): void => {
    for (const [name, payload] of [
      ["change", "ChangeArgs"],
      ["filled", "FilledArgs"],
    ] as const) {
      t.type("api:" + payload, payload);
      t.holds(t.member("api:" + payload, name + "Level"), "read", "other", "", "number");
      const id = t.member("api:Gauge", name, "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:" + payload);
    }
  };
  const reason = "FusionGauge.Level.cs declares Filled, the event the slice's own code raises";
  const handed = gauge(build, "probe\t1\t33.1.47", { hand: { filled: reason } });
  assert.deepEqual(lines(handed), ["public Event<ChangeArgs> Change => Event<ChangeArgs>();", "public Property<double> ChangeLevel => Property<double>();"]);
  assert.equal(skipped(handed, "filled"), "its door is the slice's hand part's: " + reason);
  assert.deepEqual(lines(gauge(build)), [
    "public Event<ChangeArgs> Change => Event<ChangeArgs>();",
    "public Event<FilledArgs> Filled => Event<FilledArgs>();",
    "public Property<double> ChangeLevel => Property<double>();",
    "public Property<double> FilledLevel => Property<double>();",
  ]);
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { hand: { filledLevel: reason } }), { message: "hand names filledLevel, which is no event of FusionGauge" });
});

invariant("An event the slice names under inPlaceOf, one EJ2 raises in place of another while its own property holds a handler, is probed on pages that do not listen to the other, so each of the pair is seen raised, and both doors' docs say that a page listening to it hears no other.", () => {
  const build = (t: Table): void => {
    t.type("api:ChangeArgs", "ChangeArgs");
    t.holds(t.member("api:ChangeArgs", "level"), "read", "other", "", "number");
    for (const name of ["change", "onchange"]) {
      const id = t.member("api:Gauge", name, "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:ChangeArgs");
    }
  };
  const docs = (result: SliceModel): readonly (readonly [string, string])[] => result.root.doors.flatMap((door) => (door.kind === "Event" ? [[door.js, door.doc] as const] : []));
  const reason = "Gauge.gaugeOnChange raises onchange in place of change while its onchange property holds a handler (gauge.js:120)";
  const told = " While a page listens to Onchange, EJ2 raises Onchange in place of Change, so the page hears no Change.";
  assert.deepEqual(docs(gauge(build, "probe\t1\t33.1.47", { inPlaceOf: { onchange: { event: "change", reason } } })), [
    ["change", "Mirrors EJ2's change." + told],
    ["onchange", "Mirrors EJ2's onchange." + told],
  ]);
  assert.deepEqual(docs(gauge(build)), [
    ["change", "Mirrors EJ2's change."],
    ["onchange", "Mirrors EJ2's onchange."],
  ]);
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { inPlaceOf: { onchangeLevel: { event: "change", reason } } }), { message: "inPlaceOf names onchangeLevel, which is no event of FusionGauge" });
  assert.throws(() => gauge(build, "probe\t1\t33.1.47", { inPlaceOf: { onchange: { event: "changed", reason } } }), { message: "inPlaceOf names onchange in place of changed, which is no event door of FusionGauge" });
  const target = { module: "api", mirror: "Gauge.change", named: false };
  const events = [{ member: { name: "change" }, target, answers: false }, { member: { name: "onchange" }, target, answers: false }];
  assert.deepEqual(
    [["onchange"], []].map((inPlace) => watchedOf({ events, templates: [] }, inPlace).map((entry) => [entry.name, entry.alone])),
    [
      [["change", false], ["onchange", true]],
      [["change", false], ["onchange", false]],
    ],
  );
});

invariant("A Function is a template only beside a string or under a Template name.", () => {
  const result = gauge((t) => {
    t.row("type", "lib:Function", "lib.es5", "Function", "interface", "Function");
    t.holds(t.member("api:Gauge", "handler"), "read", "object", "lib:Function");
    t.holds(t.member("api:Gauge", "rowTemplate"), "read", "object", "lib:Function");
    const label = t.member("api:Gauge", "label");
    t.holds(label, "read", "other", "", "string", 0);
    t.holds(label, "read", "object", "lib:Function", "", 1);
  });
  assert.deepEqual([lines(result), skipped(result, "handler")], [["public WriteOnly<string> Label => WriteOnly<string>();", "public WriteOnly<string> RowTemplate => WriteOnly<string>();"], "a Function EJ2 gives no signature"]);
});

invariant("A function type taking only a rest of unknown and answering unknown is a Function, and one taking a typed parameter stays a callback.", () => {
  const table = extracted(
    [
      "export declare type PivotTemplate = (...args: unknown[]) => unknown;",
      "export declare type RowRenderer = (row: string) => unknown;",
      "export declare class Gauge {",
      "  cellTemplate: string | PivotTemplate;",
      "  rowTemplate: PivotTemplate;",
      "  handler: PivotTemplate;",
      "  rendererTemplate: string | RowRenderer;",
      "}",
    ],
    {},
  );
  const result = generate(parseTable(table), { slice: "FusionGauge", root: { module: "api", name: "Gauge" }, summary: "A gauge.", generic: null });
  assert.deepEqual(
    [lines(result), skipped(result, "handler"), skipped(result, "rendererTemplate")],
    [["public WriteOnly<string> CellTemplate => WriteOnly<string>();", "public WriteOnly<string> RowTemplate => WriteOnly<string>();"], "a Function EJ2 gives no signature", "a callback whose answer or argument has no single type"],
  );
});

invariant("A payload value holding every key of a seeded row is a row, edited or not and with EJ2's own keys beside them or not, and a list of them is rows.", () => {
  const seeded = { held: [], rows: [{ id: 1, name: "Ada" }], exported: new Map(), component: () => undefined };
  assert.deepEqual(
    [
      describe({ id: 1, name: "Ada" }, 0, seeded).type,
      describe({ name: "Adan", id: 1 }, 0, seeded).type,
      describe(
        [
          { id: 1, name: "Ada" },
          { id: 2, name: "Ben" },
        ],
        0,
        seeded,
      ).type,
      describe({ id: 2 }, 0, seeded).type,
      describe({ id: 1, name: "Ada", ward: "North" }, 0, seeded).type,
    ],
    ["row", "row", "rows", "object", "row"],
  );
});

invariant("A value whose key holds value and equals a value the component held is TValue.", () => {
  const seeded = { held: ["apple"], rows: [], exported: new Map(), component: () => undefined };
  assert.deepEqual([describe("apple", 1, seeded, "itemValue").type, describe("apple", 1, seeded, "text").type, describe("pear", 1, seeded, "value").type], ["value", "string", "string"]);
});

invariant("An event or template the probe saw no call of needs its reason under unraisable or unheard, and a reason for one it saw, or a name under both, is refused.", () => {
  assert.deepEqual(unraisedProblems(["open", "close", "drop", "load"], ["open"], { close: "the page's code raises it", open: "a stale reason", shake: "no such event" }, {}), [
    "drop was not raised, and neither unraisable nor unheard gives a reason",
    "load was not raised, and neither unraisable nor unheard gives a reason",
    "open was raised, so unraisable cannot name it",
    "shake is no event or template the probe watches",
  ]);
  assert.deepEqual(unraisedProblems(["open", "close", "load"], ["open"], { close: "the page's code raises it", load: "raised before the page listens" }, { load: "raised before the page listens", open: "a stale reason" }), [
    "load is named under both unraisable and unheard",
    "open was raised, so unheard cannot name it",
  ]);
  assert.deepEqual(unraisedProblems(["open", "close", "load"], ["open"], { close: "the page's code raises it" }, { load: "raised before the page listens" }), []);
});

invariant("An object deeper than two levels is recorded as an object with no members.", () => {
  assert.deepEqual(describe({ a: { b: { c: 1 } } }, 0, { held: [], rows: [], exported: new Map(), component: () => undefined }), { type: "object", members: { a: { type: "object", members: { b: { type: "object" } }, plain: true } }, plain: true });
});

invariant("A slice that names a hand part has its class written partial, so a hand part beside it declares what EJ2 does not.", () => {
  const written = [gauge(() => undefined), gauge(() => undefined, "probe\t1\t33.1.47", { handPart: "FusionGauge.Input.cs" })].map((result) => declaration(result).split("\n").find((line) => line.includes(" class FusionGauge")));
  assert.deepEqual(written, ["public sealed class FusionGauge : FusionComponent", "public sealed partial class FusionGauge : FusionComponent"]);
});

invariant("A member the slice names under files that EJ2 types Blob or File reads as the core's BrowserFile, nullable where EJ2 declares another branch beside it, and one EJ2 types neither is refused.", () => {
  const result = gauge(
    (t) => {
      const raw = t.member("api:Gauge", "rawFile");
      t.holds(raw, "read", "other", "", "string", 0);
      t.holds(raw, "read", "other", "", "Blob", 1);
      t.holds(t.member("api:Gauge", "upload"), "read", "other", "", "File");
    },
    "probe\t1\t33.1.47",
    { files: ["rawFile", "upload"] },
  );
  assert.deepEqual(lines(result), ["public BrowserFile RawFile => LiveObject<BrowserFile>(nullable: true);", "public BrowserFile Upload => LiveObject<BrowserFile>();"]);
  assert.throws(() => gauge((t) => t.holds(t.member("api:Gauge", "label"), "read", "other", "", "string"), "probe\t1\t33.1.47", { files: ["label"] }), { message: "FusionGauge.label is no Blob or File EJ2 declares; remove it from files" });
});

invariant("The probe records a value that is the browser's File as a file, and a member it saw hold one reads as the core's BrowserFile.", () => {
  assert.deepEqual(describe(new File(["Care plan"], "care-plan.txt"), 0, { held: [], rows: [], exported: new Map(), component: () => undefined }), { type: "file" });
  const result = gauge(
    (t) => {
      t.type("api:SelectArgs", "SelectArgs");
      t.holds(t.member("api:SelectArgs", "name"), "read", "other", "", "string");
      const id = t.member("api:Gauge", "select", "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", "object", "api:SelectArgs");
    },
    "probe\t1\t33.1.47\nplain\tapi\tSelectArgs\nmember\tapi\tSelectArgs\trawFile\tproperty\tfalse\tfalse\tfalse\tfile",
  );
  assert.deepEqual(lines(result), ["public Event<SelectArgs> Select => Event<SelectArgs>();", "public Property<string> Name => Property<string>();", "public BrowserFile RawFile => LiveObject<BrowserFile>();"]);
});

invariant("A member the slice names under files needs the probe to see it hold a File, and a name it saw hold none is refused.", () => {
  const rows = ["member\tapi\tSelectArgs\trawFile\tproperty\tfalse\tfalse\tfalse\tfile", "member\tapi\tSelectArgs\tname\tproperty\tfalse\tfalse\tfalse\tstring"];
  assert.deepEqual(filesProblems(rows, ["rawFile", "name", "upload"]), ["name held no File the probe saw, so files cannot name it", "upload held no File the probe saw, so files cannot name it"]);
});

invariant("A method the probe saw answer null or undefined returns its scalar's nullable form.", () => {
  const result = gauge(
    (t) => {
      for (const name of ["currentView", "getText"]) t.holds(t.signature(t.member("api:Gauge", name, "method", { callable: true })), "returns", "other", "", "string");
    },
    "probe\t1\t33.1.47\nanswers-null\tapi\tGauge\tcurrentView",
  );
  assert.deepEqual(lines(result), ["public MethodResult<string?> CurrentView() => Method<string?>();", "public MethodResult<string> GetText() => Method<string>();"]);
});

invariant("The probe calls each method the generator declares on the root as a zero-argument MethodResult of a scalar, and no other.", () => {
  const result = gauge((t) => {
    t.holds(t.signature(t.member("api:Gauge", "currentView", "method", { callable: true })), "returns", "other", "", "string");
    t.holds(t.signature(t.member("api:Gauge", "isRendered", "method", { callable: true })), "returns", "other", "", "boolean");
    const text = t.signature(t.member("api:Gauge", "getText", "method", { callable: true }));
    t.holds(text, "returns", "other", "", "string");
    t.holds(t.parameter(text, "trim", 0, true), "value", "other", "", "boolean");
    const label = t.signature(t.member("api:Gauge", "getLabel", "method", { callable: true }));
    t.holds(label, "returns", "other", "", "string");
    t.holds(t.parameter(label, "index", 0), "value", "other", "", "number");
    t.holds(t.signature(t.member("api:Gauge", "refresh", "method", { callable: true })), "returns", "other", "", "void");
    t.type("api:Entry", "Entry");
    t.holds(t.member("api:Entry", "label"), "read", "other", "", "string");
    t.holds(t.signature(t.member("api:Gauge", "getEntry", "method", { callable: true })), "returns", "object", "api:Entry");
  });
  assert.deepEqual(scalarCalls(result), ["currentView", "getText", "isRendered"]);
});

invariant("The probe records each method that answered null or undefined once, in the order of its name, as an answers-null row.", () => {
  const rows = recordRows({ ej2: "33.1.47", root: { module: "api", name: "Gauge" }, watched: [], seen: [], input: "", reads: [], takesNull: [], fluent: [], answersNull: ["getText", "currentView", "getText"] });
  assert.deepEqual(rows, ["probe\t1\t33.1.47", "answers-null\tapi\tGauge\tcurrentView", "answers-null\tapi\tGauge\tgetText"]);
});

invariant("A record opens with the EJ2 version the probe page loaded, and one whose version is not the pinned one is refused, naming both.", () => {
  const rows = recordRows({ ej2: "33.1.47", root: { module: "api", name: "Gauge" }, watched: [], seen: [], input: "", reads: [], takesNull: [], fluent: [], answersNull: ["getText"] });
  assert.deepEqual(rows, ["probe\t1\t33.1.47", "answers-null\tapi\tGauge\tgetText"]);
  assert.deepEqual([...readRecord(rows.join("\n"), "33.1.47").answersNull], ["api|Gauge|getText"]);
  assert.throws(() => readRecord("probe\t1\t33.1.46\nanswers-null\tapi\tGauge\tgetText", "33.1.47"), { message: "its record was probed under EJ2 33.1.46 and EJ2 is pinned at 33.1.47; run its slice script to probe it" });
  assert.throws(() => readRecord("probe\t1\nanswers-null\tapi\tGauge\tgetText", "33.1.47"), { message: "a probe file opens with the line probe\\t1\\t followed by the EJ2 version it was probed under" });
});

invariant("A run refuses each of its slices while the EJ2 installed is not the pinned one, naming both.", () => {
  const rating = { root: { module: "@syncfusion/ej2-inputs", name: "Rating", global: "ej.inputs.Rating" }, summary: "A rating.", generic: null, html: "", options: {}, gestures: {} };
  const loaded = [
    sliceOf(path.join(components, "FusionRating", "FusionRating" + scriptEnding), rating),
    sliceOf(path.join(import.meta.dirname, "fixtures", "FusionMisnamed", "FusionMisnamed" + scriptEnding), rating),
  ];
  assert.deepEqual(unpinnedOutcomes(loaded, "33.1.46", "33.1.47"), [
    { kind: "refused", slice: "FusionRating", reason: "EJ2 33.1.46 is installed and EJ2 is pinned at 33.1.47; run npm ci to install the pinned one" },
    { kind: "refused", slice: "FusionMisnamed", reason: "its script states the root Rating, so its name is FusionRating" },
  ]);
  assert.equal(unpinnedOutcomes(loaded, "33.1.47", "33.1.47"), null);
});

invariant("A gesture that throws ends the page that probes one event or template alone, and fails the probe anywhere else, naming the slice and the gesture.", async () => {
  const thrown = (): Promise<unknown> => Promise.reject(new Error("locator.click: Timeout 5000ms exceeded."));
  assert.equal(await performed("FusionGauge", "cleared", thrown, true), false);
  await assert.rejects(performed("FusionGauge", "cleared", thrown, false), { message: "the gesture cleared of FusionGauge threw: locator.click: Timeout 5000ms exceeded." });
  assert.equal(await performed("FusionGauge", "cleared", () => Promise.resolve(), false), true);
});

invariant("A call the page raises from a timer after a gesture is recorded: a gesture ends once the calls the probe saw have not grown for 1000 ms, read every 50 ms, and a page whose calls still grow 10000 ms after it is refused by their names.", async () => {
  const raised: Call[] = [];
  setTimeout(() => {
    raised.push({ name: "actionComplete", value: { type: "object", members: {} }, rest: [] });
  }, 150);
  await settled(() => raised, SETTLE);
  const rows = recordRows({ ej2: "33.1.47", root: { module: "api", name: "Gauge" }, watched: [{ name: "actionComplete", target: { module: "api", mirror: "Gauge.actionComplete", named: false } }], seen: [...raised], input: "", reads: [], takesNull: [], fluent: [], answersNull: [] });
  assert.deepEqual(rows, ["probe\t1\t33.1.47", "observed\tactionComplete", "argument\tactionComplete\t0\tobject\tfalse", "type\tapi\tGauge.actionComplete"]);
  const growing: Call[] = [];
  const progress = setInterval(() => {
    growing.push({ name: "progress", value: { type: "number" }, rest: [] });
  }, 40);
  try {
    await assert.rejects(settled(() => growing, SETTLE), { message: "the calls the probe saw still grew 10000 ms after a gesture: progress" });
  } finally {
    clearInterval(progress);
  }
});

invariant("A gesture's every wait on its page, for an element to show or for a page event such as a file chooser, ends on its condition, for at most 10000 ms, the probe's settle bound, and the gesture ends once the event it is named for is recorded, for at most 10000 ms, and then once the calls the probe saw stop growing, so an event its gesture raises after more than 1000 ms of quiet is recorded.", async () => {
  const browser = await launch();
  try {
    const errors: string[] = [];
    const { page } = await openPage(browser, { html: '<button id="subject">Send</button><div id="late" style="display: none">Late</div><button id="raise">Raise</button>', global: "ej.buttons.Button", generic: null, options: { content: "Send" }, inject: [], watching: [], animated: false, speech: null, resources: null, source: null }, errors);
    await page.evaluate(() => {
      window.probeWatching = ["raised"];
      setTimeout(() => {
        document.getElementById("late")?.style.setProperty("display", "block");
        console.log("late");
      }, 6000);
      document.getElementById("raise")?.addEventListener("click", () => {
        setTimeout(() => {
          window.probeSeen.push({ name: "raised", value: { type: "object", members: {} }, rest: [] });
        }, 1500);
      });
    });
    const [box] = await Promise.all([probeOf(page).box(page.locator("#late")), page.waitForEvent("console", (message) => message.text() === "late")]);
    assert.ok(box.width > 0 && box.height > 0);
    await page.locator("#raise").click();
    await ended(page, "raised", () => page.evaluate((timing) => window.probeSettled(() => window.probeSeen, timing), SETTLE));
    assert.deepEqual(await page.evaluate(() => window.probeSeen.map((call) => call.name)), ["raised"]);
  } finally {
    await browser.close();
  }
});

invariant("The probe page removes EJ2's license notice each time EJ2 adds it, for the page's whole life, so a notice a later component adds never takes the pointer from the subject.", async () => {
  const browser = await launch();
  try {
    const errors: string[] = [];
    const { page } = await openPage(browser, { html: '<button id="subject">Send</button>', global: "ej.buttons.Button", generic: null, options: { content: "Send" }, inject: [], watching: [], animated: false, speech: null, resources: null, source: null }, errors);
    await page.evaluate(() => {
      const notice = document.createElement("div");
      notice.setAttribute("style", "position: fixed; inset: 0; z-index: 999999999; background: #EEF2FF;");
      document.body.appendChild(notice);
    });
    await page.locator("#subject").click();
    await page.evaluate(() => {
      const banner = document.createElement("div");
      banner.className = "sf-license-validation-banner";
      banner.setAttribute("style", "position: fixed; inset: 0; z-index: 1000; background: #EEF2FF;");
      document.body.appendChild(banner);
    });
    await page.locator("#subject").click();
    assert.equal(await page.locator("body > div").count(), 0);
    assert.deepEqual(errors, []);
  } finally {
    await browser.close();
  }
});

invariant("A union of two forms the probe saw hold one of, on its class or along a payload path that reaches its class, reads that form alone where what it saw names one form: the other is written only, or has no door where it cannot be written.", () => {
  const build = (t: Table): void => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    t.holds(t.member("lib.dom:HTMLElement", "id"), "read", "other", "", "string");
    const target = t.member("api:Gauge", "target");
    t.holds(target, "read", "object", "lib.dom:HTMLElement", "", 0);
    t.holds(target, "read", "other", "", "string", 1);
    const level = t.member("api:Gauge", "level");
    t.holds(level, "read", "other", "", "number", 0);
    t.holds(level, "read", "items", "", "number", 1);
    const anchor = t.member("api:Gauge", "anchor");
    t.holds(anchor, "read", "object", "lib.dom:HTMLElement", "", 0);
    t.holds(anchor, "read", "items", "lib.dom:HTMLElement", "", 1);
    t.type("api:Pop", "Pop");
    const lanes = t.member("api:Gauge", "lanes");
    t.holds(lanes, "read", "items", "", "string", 0);
    t.holds(lanes, "read", "items", "api:Pop", "", 1);
    const relateTo = t.member("api:Pop", "relateTo");
    t.holds(relateTo, "read", "object", "lib.dom:HTMLElement", "", 0);
    t.holds(relateTo, "read", "other", "", "string", 1);
    t.holds(t.member("api:Gauge", "popup"), "read", "object", "api:Pop");
    t.type("api:OpenEventArgs", "OpenEventArgs");
    t.holds(t.member("api:OpenEventArgs", "popup"), "read", "object", "api:Pop");
  };
  const seen = [
    "probe\t1\t33.1.47",
    "member\tapi\tGauge\ttarget\tproperty\tfalse\tfalse\tfalse\telement",
    "member\tapi\tGauge\tlevel\tproperty\tfalse\tfalse\tfalse\tnumber",
    "member\tapi\tGauge\tanchor\tproperty\tfalse\tfalse\tfalse\telement",
    "member\tapi\tGauge\tlanes\tproperty\tfalse\tfalse\tfalse\tarray",
    "member\tapi\tGauge.OpenEventArgs.popup\trelateTo\tproperty\tfalse\tfalse\tfalse\telement",
  ].join("\n");
  assert.deepEqual(lines(gauge(build, seen)), [
    "public HTMLElement Anchor => LiveObject<HTMLElement>();",
    "public Property<IReadOnlyList<string>> Lanes => Property<IReadOnlyList<string>>();",
    "public LiveObjects<Pop> LanesObjects => LiveObjects<Pop>(name: \"lanes\");",
    "public Property<double> Level => Property<double>();",
    "public WriteOnly<IReadOnlyList<double>> LevelList => WriteOnly<IReadOnlyList<double>>(name: \"level\");",
    "public Pop Popup => LiveObject<Pop>();",
    "public WriteOnly<string> Target => WriteOnly<string>();",
    "public HTMLElement TargetElement => LiveObject<HTMLElement>(name: \"target\");",
    "public Property<string> Id => Property<string>();",
    "public WriteOnly<string> RelateTo => WriteOnly<string>();",
    "public HTMLElement RelateToElement => LiveObject<HTMLElement>(name: \"relateTo\");",
  ]);
  assert.equal(skipped(gauge(build, seen), "anchor"), "the probe saw element");
  assert.deepEqual(lines(gauge(build)).filter((line) => line.includes("Target") || line.includes("RelateTo")), [
    "public Property<string> Target => Property<string>();",
    "public HTMLElement TargetElement => LiveObject<HTMLElement>(name: \"target\");",
    "public Property<string> RelateTo => Property<string>();",
    "public HTMLElement RelateToElement => LiveObject<HTMLElement>(name: \"relateTo\");",
  ]);
  const opened = (t: Table): void => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    t.holds(t.member("lib.dom:HTMLElement", "id"), "read", "other", "", "string");
    t.type("api:Preventable", "Preventable");
    t.holds(t.member("api:Preventable", "cancel"), "read", "other", "", "boolean");
    t.type("api:PopupArgs", "PopupArgs");
    t.holds(t.member("api:PopupArgs", "popup"), "read", "object", "api:Pop");
    t.type("api:Pop", "Pop", "class");
    const relateTo = t.member("api:Pop", "relateTo");
    t.holds(relateTo, "read", "object", "lib.dom:HTMLElement", "", 0);
    t.holds(relateTo, "read", "other", "", "string", 1);
    const open = t.member("api:Gauge", "open", "property", { callable: true });
    t.holds(open, "read", "function", "api:Fn");
    const signature = t.signature(open);
    t.holds(signature, "returns", "other", "", "void");
    const args = t.parameter(signature, "args", 0);
    t.holds(args, "value", "object", "api:Preventable", "", 0);
    t.holds(args, "value", "object", "api:PopupArgs", "", 1);
  };
  const heard = [
    "probe\t1\t33.1.47",
    "observed\topen",
    "type\tapi\tGauge.open",
    "member\tapi\tGauge.open\tpopup\tproperty\tfalse\tfalse\tfalse\tobject",
    "type\tapi\tGauge.open.popup",
    "member\tapi\tGauge.open.popup\trelateTo\tproperty\tfalse\tfalse\tfalse\telement",
  ].join("\n");
  assert.deepEqual(lines(gauge(opened, heard)).filter((line) => line.includes("RelateTo")), [
    "public WriteOnly<string> RelateTo => WriteOnly<string>();",
    "public HTMLElement RelateToElement => LiveObject<HTMLElement>(name: \"relateTo\");",
  ]);
});

invariant("A record member left out, as @hidden, @deprecated, no C# identifier or an optional member no record form holds, gets a coverage line under its record that names why.", () => {
  const result = gauge((t) => {
    t.type("api:IStyle", "IStyle");
    t.holds(t.member("api:IStyle", "fill", "property", { optional: true }), "read", "other", "", "string");
    t.holds(t.member("api:IStyle", "clip-path", "property", { optional: true }), "read", "other", "", "string");
    t.holds(t.member("api:IStyle", "secret", "property", { optional: true, hidden: true }), "read", "other", "", "string");
    t.holds(t.member("api:IStyle", "old", "property", { optional: true, deprecated: true }), "read", "other", "", "string");
    t.type("api:Query", "Query", "class");
    t.holds(t.member("api:Query", "run", "method", { callable: true }), "read", "other", "", "void");
    t.holds(t.member("api:IStyle", "query", "property", { optional: true }), "read", "object", "api:Query");
    t.holds(t.parameter(t.signature(t.member("api:Gauge", "paint", "method", { callable: true })), "style", 0), "value", "object", "api:IStyle");
  });
  assert.deepEqual(
    coverage(result)
      .split("\n")
      .filter((row) => row.startsWith("FusionGaugeStyle\t")),
    ["FusionGaugeStyle\tclip-path\tskip\tnot a C# identifier", "FusionGaugeStyle\told\tskip\t@deprecated", "FusionGaugeStyle\tquery\tskip\tholds object api:Query", "FusionGaugeStyle\tsecret\tskip\t@hidden"],
  );
  assert.deepEqual(unfound(declaration(result), ["public string? Fill { get; init; }"]), []);
});

invariant("A root whose EJ2 module the vendor contract does not import is refused, naming the import line that adds it.", () => {
  assert.throws(() => gauge(() => undefined, "probe\t1\t33.1.47", { root: { module: "@syncfusion/ej2-layouts", name: "Splitter" } }), {
    id: "moduleUncontracted",
    message: "@syncfusion/ej2-layouts Splitter names no type, as the vendor contract imports nothing of @syncfusion/ej2-layouts; add import \"@syncfusion/ej2-layouts\"; to Alis.Reactive.Fusion/vendor-contract.d.ts",
  });
  assert.throws(() => gauge(() => undefined, "probe\t1\t33.1.47", { root: { module: "api", name: "Meter" } }), { id: "typeCount", message: "api Meter names 0 types in the vendor contract" });
});

const gaugeSlice = (facts: Partial<SliceFacts>): SliceConfig => ({
  slice: "FusionGauge",
  argumentTypes: new Map(),
  root: { module: "api", name: "Gauge", global: "ej.api.Gauge" },
  summary: "A gauge.",
  generic: null,
  html: "",
  options: {},
  gestures: {},
  ...facts,
});

invariant("The probe page answers an upload posted to its own address at once with 200 and no body, as a server that took the file, and one sent to the held address through the network after a hold, so the browser reports its progress and a gesture acts on it in flight, and refuses every request but its own page, a stylesheet and those uploads.", () => {
  assert.deepEqual(
    [
      ...["http://probe.test/", heldUpload, "http://probe.test/upload", "http://probe.test/theme.css", "http://127.0.0.1:5000/"].map((url) => answerOf(url, url.endsWith(".css") ? "stylesheet" : "xhr", "")),
      answerOf("http://probe.test/", "xhr", "multipart/form-data; boundary=probe"),
      answerOf("http://probe.test/upload", "xhr", "multipart/form-data; boundary=probe"),
    ],
    ["page", "held", "refused", "style", "refused", "uploaded", "refused"],
  );
});

invariant("The probe page serves the folder of a pinned package a slice's resources name at the url they state, to the page and to its workers, and refuses every other request but its own page, a stylesheet and its uploads.", async () => {
  const resources = { url: "http://probe.test/lib/", folder: "@syncfusion/ej2-pdfviewer/dist/ej2-pdfviewer-lib" };
  assert.deepEqual(
    [answerOf("http://probe.test/lib/pdfium.js", "script", "", resources.url), answerOf("http://probe.test/lib/pdfium.js", "script", "", null), answerOf("http://probe.test/other.js", "script", "", resources.url)],
    ["resource", "refused", "refused"],
  );
  const browser = await launch();
  try {
    const errors: string[] = [];
    const { page } = await openPage(browser, { html: '<button id="subject">Send</button>', global: "ej.buttons.Button", generic: null, options: { content: "Send" }, inject: [], watching: [], animated: false, speech: null, resources, source: null }, errors);
    const loaded = await page.evaluate(async (url) => {
      const wasm = new Uint8Array(await (await fetch(url + "pdfium.wasm")).arrayBuffer()).slice(0, 4);
      const worker = new Worker(URL.createObjectURL(new Blob(["importScripts('" + url + "pdfium.js'); postMessage(typeof PDFiumModule);"], { type: "text/javascript" })));
      const imported = await new Promise((resolve) => {
        worker.onmessage = (event) => {
          resolve(event.data);
        };
        worker.onerror = () => {
          resolve("failed");
        };
      });
      return [Array.from(wasm), imported];
    }, resources.url);
    assert.deepEqual([loaded, errors], [[[0, 97, 115, 109], "function"], []]);
  } finally {
    await browser.close();
  }
});

invariant("A slice whose subject reads another component by id states that component, and the probe page builds it first under that id, by its global, modules and options as a page builds it, and then the subject.", async () => {
  const browser = await launch();
  try {
    const errors: string[] = [];
    const source = { root: { module: "@syncfusion/ej2-diagrams", name: "Diagram", global: "ej.diagrams.Diagram" }, id: "pathway", options: { width: "300px", height: "200px" }, inject: [] };
    const { page } = await openPage(browser, { html: '<div id="pathway"></div><div id="subject"></div>', global: "ej.diagrams.Overview", generic: null, options: { sourceID: "pathway", width: "200px", height: "150px" }, inject: [], watching: [], animated: false, speech: null, resources: null, source }, errors);
    assert.deepEqual([await page.evaluate(() => window.probeInstance !== undefined), await page.locator("#pathway svg").count() > 0, errors], [true, true, []]);
  } finally {
    await browser.close();
  }
});

invariant("A slice that states animated runs its gestures with EJ2's animation on, and any other slice with it off.", () => {
  const scene = { options: {}, inject: [] };
  assert.deepEqual([setupOf(gaugeSlice({ animated: true }), scene, []).animated, setupOf(gaugeSlice({}), scene, []).animated], [true, false]);
});

invariant("A slice that states speech gets a scripted SpeechRecognition before EJ2 builds, which starts, hears those words as one final result, ends when stopped and errs as aborted when aborted, and any other slice the browser's own.", async () => {
  const scene = { options: {}, inject: [] };
  assert.deepEqual([setupOf(gaugeSlice({ speech: "tea at four" }), scene, []).speech, setupOf(gaugeSlice({}), scene, []).speech], ["tea at four", null]);
  const Recognition = scriptedSpeech("tea at four");
  const heard: string[] = [];
  const recognition = new Recognition() as Record<string, unknown> & { readonly start: () => void; readonly stop: () => void; readonly abort: () => void };
  const listen = (name: string) => (event: Event): void => {
    const said = (event as Event & { readonly results?: readonly (readonly { readonly transcript: string }[] & { readonly isFinal: boolean })[] }).results?.[0];
    const error = (event as Event & { readonly error?: string }).error;
    heard.push(name + (said === undefined ? "" : ":" + (said[0]?.transcript ?? "") + ":" + String(said.isFinal)) + (error === undefined ? "" : ":" + error));
  };
  for (const name of ["onstart", "onresult", "onerror", "onend"]) recognition[name] = listen(name);
  const tick = (): Promise<void> => new Promise((resolve) => setTimeout(resolve, 0));
  recognition.start();
  assert.throws(() => {
    recognition.start();
  }, { name: "InvalidStateError" });
  await tick();
  recognition.stop();
  await tick();
  recognition.start();
  await tick();
  recognition.abort();
  await tick();
  recognition.stop();
  await tick();
  assert.deepEqual(heard, ["onstart", "onresult:tea at four:true", "onend", "onstart", "onresult:tea at four:true", "onerror:aborted", "onend"]);
});

invariant("Void events share one page, a gesture with its own options or modules runs on a page of its own, and a slice with an input, generic or not, runs the shared gestures again on a page without its start value.", () => {
  const act = (): Promise<unknown> => Promise.resolve();
  const config: SliceConfig = {
    slice: "FusionGauge",
    argumentTypes: new Map(),
    root: { module: "api", name: "Gauge", global: "ej.api.Gauge" },
    summary: "A gauge.",
    generic: null,
    html: "",
    options: { value: 3, max: 5 },
    gestures: { change: act, opened: { options: { mode: "Popup" }, inject: ["Pager"], act } },
  };
  const pages = (scenes: readonly Scene[]): readonly unknown[] => scenes.map((scene) => [scene.options, scene.inject, scene.acts.map((each) => each.name), scene.reads, scene.clear]);
  const input = { value: "value", committedBy: "change" };
  assert.deepEqual(pages(scenesOf(config, ["change", "opened"], false)), [
    [{ value: 3, max: 5 }, [], ["change"], false, false],
    [{ value: 3, max: 5, mode: "Popup" }, ["Pager"], ["opened"], false, false],
  ]);
  assert.deepEqual(pages(scenesOf({ ...config, input }, ["change", "opened"], true)), [
    [{ value: 3, max: 5 }, [], ["change"], true, false],
    [{ value: 3, max: 5, mode: "Popup" }, ["Pager"], ["opened"], false, false],
    [{ max: 5 }, [], ["change"], true, false],
    [{ value: 3, max: 5 }, [], [], true, true],
  ]);
  assert.deepEqual(pages(scenesOf({ ...config, input, generic: "TValue" }, ["change", "opened"], true)), [
    [{ value: 3, max: 5 }, [], ["change"], false, false],
    [{ value: 3, max: 5, mode: "Popup" }, ["Pager"], ["opened"], false, false],
    [{ max: 5 }, [], ["change"], false, false],
  ]);
});

invariant("A template is an option the component is built with, and an event and a callback that answers a value are each assigned to its property once the component is built, as a page listens, a callback probed alone.", () => {
  const target = { module: "api", mirror: "Gauge.change", named: false };
  const watched = watchedOf({ events: [{ member: { name: "change" }, target, answers: false }, { member: { name: "sortComparer" }, target, answers: true }], templates: [{ member: { name: "itemTemplate" }, target }] }, []);
  assert.deepEqual(
    watched.map((entry) => [entry.name, entry.hearing, entry.alone]),
    [
      ["change", "assigned", false],
      ["sortComparer", "assigned", true],
      ["itemTemplate", "option", true],
    ],
  );
});

invariant("The probe sets on no page a template or callback the slice names under unraisable, so one whose answer EJ2 cannot take never runs.", () => {
  const target = { module: "api", mirror: "Gauge.change", named: false };
  const watched = watchedOf({
    events: [
      { member: { name: "change" }, target, answers: false },
      { member: { name: "sortComparer" }, target, answers: true },
      { member: { name: "getCustomTool" }, target, answers: true },
    ],
    templates: [
      { member: { name: "itemTemplate" }, target },
      { member: { name: "setNodeTemplate" }, target },
    ],
  }, []);
  const unraisable = { change: "no gesture raises it", getCustomTool: "EJ2 takes its answer as a tool", setNodeTemplate: "EJ2 measures its answer as a diagram element" };
  assert.deepEqual(
    probedAlone(watched, unraisable).map((entry) => entry.name),
    ["sortComparer", "itemTemplate"],
  );
  assert.deepEqual(
    probedAlone(watched, {}).map((entry) => entry.name),
    ["sortComparer", "getCustomTool", "itemTemplate", "setNodeTemplate"],
  );
});

invariant("The seeded rows are the page's dataSource or eventSettings.dataSource, or its result where the page binds one page of rows.", () => {
  assert.deepEqual(seededRows({ dataSource: [{ id: 1 }] }, ROW_OPTIONS), [{ id: 1 }]);
  assert.deepEqual(seededRows({ eventSettings: { dataSource: [{ id: 2 }] } }, ROW_OPTIONS), [{ id: 2 }]);
  assert.deepEqual(seededRows({ dataSource: { result: [{ id: 3 }], count: 1 } }, ROW_OPTIONS), [{ id: 3 }]);
  assert.deepEqual(seededRows({ items: [{ id: 4 }], dataSource: "rows" }, ROW_OPTIONS), []);
});

invariant("A recorded template answers one empty element, the shape EJ2's compile returns.", () => {
  assert.deepEqual(
    templateAnswer((tag) => ({ tag })),
    [{ tag: "span" }],
  );
});

invariant("The probe refuses a stated literal EJ2's table lacks, and a stated return that answers no member on any page it opens or a member its type does not hold.", () => {
  const ej = { grids: { SortDirection: { Ascending: "Ascending", Descending: "Descending" } } };
  assert.deepEqual(missingLiterals({ "sortColumn:direction": { from: "grids.SortDirection", values: { Up: "Ascending", Down: "Downward" } } }, ej), ["sortColumn:direction: Downward is not a key of ej.grids.SortDirection"]);
  assert.deepEqual(missingLiterals({ "sortColumn:direction": { from: "grids.SortDirection", values: { Up: "Ascending" } } }, ej), []);
  assert.deepEqual(returnsProblems(new Map([["getSelected", ["id", "name"]]]), new Map([["getSelected", new Set(["id", "rank"])]])), ["getSelected answered rank, which its stated type does not hold"]);
  assert.deepEqual(returnsProblems(new Map([["getSelected", ["id"]]]), new Map([["getSelected", new Set<string>()]])), ["getSelected answered no member on any probe page, so its stated type is unchecked"]);
  assert.deepEqual(returnsProblems(new Map([["getSelected", ["id", "name"]]]), new Map([["getSelected", new Set(["id"])]])), []);
});

invariant("A member in takesNull is declared nullable only when the probe saw EJ2 keep the null it wrote.", () => {
  assert.deepEqual(takesNullProblems("Gauge", ["label", "caption"], ["label"]), ["Gauge.caption did not keep a null the probe wrote; remove it from takesNull"]);
  const build = (t: Table): void => {
    t.holds(t.member("api:Gauge", "label"), "read", "other", "", "string");
  };
  assert.deepEqual(lines(gauge(build)), ["public Property<string> Label => Property<string>();"]);
  assert.deepEqual(lines(gauge(build, "probe\t1\t33.1.47\ntakes-null\tapi\tGauge\tlabel")), ["public Property<string?> Label => Property<string?>();"]);
});

invariant("A method the probe calls with no argument answers null when it returns null or undefined, and nothing when it throws.", () => {
  assert.deepEqual(
    [
      answeredNothing(() => null),
      answeredNothing(() => undefined),
      answeredNothing(() => 0),
      answeredNothing(() => {
        throw new Error("no rows");
      }),
    ],
    [true, true, false, false],
  );
});

invariant("A run probes its slices in their order, as many at once as the width it is given and no more, and keeps each slice's outcome in its place.", async () => {
  const started: number[] = [];
  const counts = { running: 0, most: 0 };
  const outcomes = await sideBySide([60, 10, 40, 0, 20], 2, async (wait) => {
    started.push(wait);
    counts.running += 1;
    counts.most = Math.max(counts.most, counts.running);
    await new Promise((resolve) => setTimeout(resolve, wait));
    counts.running -= 1;
    return wait * 2;
  });
  assert.deepEqual({ outcomes, started, most: counts.most }, { outcomes: [120, 20, 80, 0, 40], started: [60, 10, 40, 0, 20], most: 2 });
});

invariant("A slice's record does not depend on which slices were probed beside it.", async () => {
  const model = contractTable();
  const slices = await Promise.all(
    ["FusionCheckBox", "FusionNumericTextBox"].map(async (name) => {
      const script = path.join(components, name, name + scriptEnding);
      const loaded = (await import(pathToFileURL(script).href)) as { readonly default: SliceFacts };
      const slice = sliceOf(script, loaded.default);
      if (slice.kind === "refused") assert.fail(slice.reason);
      return slice;
    }),
  );
  mkdirSync(work, { recursive: true });
  const alone = mkdtempSync(path.join(work, "alone-"));
  const beside = mkdtempSync(path.join(work, "beside-"));
  try {
    for (const slice of slices) await probeSlice(slice.config, alone, model, 1);
    await sideBySide(slices, slices.length, (slice) => probeSlice(slice.config, beside, model, 1));
    const records = (folder: string): readonly string[] => slices.map((slice) => readFileSync(path.join(folder, slice.name + ".probe.tsv"), "utf8"));
    assert.deepEqual(records(beside), records(alone));
  } finally {
    rmSync(alone, { recursive: true, force: true });
    rmSync(beside, { recursive: true, force: true });
  }
});

invariant("A probe opens its pages as many at once as the width it is given and no more, each on the browser of its own lane, keeps each page's outcome in its place, opens no page once one has failed, and once its open pages have ended fails as the first page in order that failed.", async () => {
  const counts = { running: 0, most: 0, shared: 0, launched: 0 };
  const busy = new Set<number>();
  const stopped: number[] = [];
  const ended: number[] = [];
  const start = (): Promise<number> => {
    counts.launched += 1;
    return Promise.resolve(counts.launched);
  };
  const stop = (browser: number): Promise<void> => {
    stopped.push(browser);
    return Promise.resolve();
  };
  const page =
    (wait: number, fails = false) =>
    async (browser: number): Promise<number> => {
      if (busy.has(browser)) counts.shared += 1;
      busy.add(browser);
      counts.running += 1;
      counts.most = Math.max(counts.most, counts.running);
      await new Promise((resolve) => setTimeout(resolve, wait));
      counts.running -= 1;
      busy.delete(browser);
      ended.push(wait);
      if (fails) throw new Error("the page of " + String(wait) + " ms failed");
      return wait * 2;
    };
  const outcomes = await onBrowsers([page(60), page(10), page(40), page(0), page(20)], 2, start, stop);
  const most = counts.most;
  ended.length = 0;
  const failure = await onBrowsers([page(50), page(30, true), page(0, true), page(10)], 3, start, stop).then(
    () => "no failure",
    (error: unknown) => (error instanceof Error ? error.message : String(error)) + " after " + String(ended.length) + " pages",
  );
  assert.deepEqual(
    { outcomes, most, shared: counts.shared, launched: counts.launched, stopped: stopped.toSorted(), failure },
    { outcomes: [120, 20, 80, 0, 40], most: 2, shared: 0, launched: 5, stopped: [1, 2, 3, 4, 5], failure: "the page of 30 ms failed after 3 pages" },
  );
});

invariant("A run of one slice gives its probe the run's whole width, and a run of more shares the width among the slices it probes side by side, at least one page at a time to each.", () => {
  assert.deepEqual(
    [1, 2, 3, 4, 5, 8, 9, 99].map((slices) => pagesAtOnce(slices, 8)),
    [8, 4, 2, 2, 1, 1, 1, 1],
  );
});

invariant("A slice's record does not depend on how many of its pages were probed at once.", async () => {
  const model = contractTable();
  const script = path.join(components, "FusionDropDownList", "FusionDropDownList" + scriptEnding);
  const loaded = (await import(pathToFileURL(script).href)) as { readonly default: SliceFacts };
  const slice = sliceOf(script, loaded.default);
  if (slice.kind === "refused") assert.fail(slice.reason);
  mkdirSync(work, { recursive: true });
  const one = mkdtempSync(path.join(work, "one-"));
  const many = mkdtempSync(path.join(work, "many-"));
  try {
    await probeSlice(slice.config, one, model, 1);
    await probeSlice(slice.config, many, model, 4);
    const record = (folder: string): string => readFileSync(path.join(folder, slice.name + ".probe.tsv"), "utf8");
    assert.equal(record(many), record(one));
  } finally {
    rmSync(one, { recursive: true, force: true });
    rmSync(many, { recursive: true, force: true });
  }
});

test("every line of invariants.md is a test here, and every test a line", () => {
  const [doc = ""] = readFileSync(new URL("./invariants.md", import.meta.url), "utf8").split("## What does a probe run hold?");
  const lines = doc
    .split("\n")
    .filter((line) => line.startsWith("- ") && line.length > 2)
    .map((line) => line.slice(2).replaceAll("`", ""));
  assert.deepEqual(lines.toSorted(), held.toSorted());
});
