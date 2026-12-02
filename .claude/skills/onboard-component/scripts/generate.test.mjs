import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { describe } from "./describe.mjs";
import { generate } from "./generate.mjs";
import { readProbe, unraisedProblems } from "./observed.mjs";
import { render } from "./render.mjs";
import { SHARED_REASON, camel, enumMember, integer, summary } from "./rules.mjs";
import { parseTable } from "./table.mjs";

const held = [];
const invariant = (line, body) => { held.push(line); test(line, body); };

function gauge(build, probe = "probe\t1", extra = {}) {
  const rows = [["type", "api:Gauge", "api", "Gauge", "interface", "Gauge"]];
  const table = {
    type: (id, name, kind = "interface") => rows.push(["type", id, "api", name, kind, name]),
    member: (owner, name, kind = "property", flags = {}) => {
      const id = owner + "." + name;
      rows.push(["member", id, owner, name, kind, Boolean(flags.optional), Boolean(flags.readsNull), Boolean(flags.writesNull), Boolean(flags.callable)]);
      if (flags.hidden || flags.deprecated || flags.typeText) rows.push(["documented", id, "", Boolean(flags.hidden), Boolean(flags.deprecated), flags.typeText ?? ""]);
      return id;
    },
    holds: (owner, slot, kind, ref = "", text = "", ordinal = 0) => rows.push(["holds", owner + "/" + slot + "/" + ordinal, "member", owner, slot, ordinal, kind, ref, text]),
    signature: (owner, mode = "none") => { const id = owner + "/s" + rows.length; rows.push(["signature", id, "member", owner, 0, mode, false, false]); return id; },
    parameter: (signature, name, position, optional = false, typeText = "") => { const id = signature + "/p" + position; rows.push(["parameter", id, signature, position, optional, false]); rows.push(["parameter-name", id, name, typeText]); return id; },
    row: (...columns) => rows.push(columns),
  };
  build(table);
  const model = parseTable(rows.map((row) => row.join("\t")).join("\n"));
  return generate(model, { slice: "FusionGauge", root: { module: "api", name: "Gauge" }, summary: "A gauge.", generic: null, input: null, ...extra }, readProbe(probe));
}
const lines = (result) => [result.root, ...result.classes].flatMap((entry) => entry.members.map((member) => member.line));
const skipped = (result, name) => result.coverage.find((row) => row[1] === name && row[2] === "skip")?.[3];

invariant("A member EJ2 marks @hidden or @deprecated, or a member of PLUMBING, gets no door and a coverage line that names why.", () => {
  const result = gauge((t) => {
    t.holds(t.member("api:Gauge", "appendTo", "method"), "read", "other", "", "void");
    t.holds(t.member("api:Gauge", "secret", "property", { hidden: true }), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "old", "property", { deprecated: true }), "read", "other", "", "string");
  });
  assert.deepEqual([skipped(result, "appendTo"), skipped(result, "secret"), skipped(result, "old")], ["EJ2 base plumbing", "@hidden", "@deprecated"]);
});

invariant("A name that clashes with a declaration door takes the suffix Value and writes its JavaScript name.", () => {
  const result = gauge((t) => t.holds(t.member("api:Gauge", "readOnly"), "read", "other", "", "boolean"));
  assert.deepEqual(lines(result), ["public Property<bool> ReadOnlyValue => Property<bool>(name: \"readOnly\");"]);
});

invariant("A number is an int when its name counts or indexes, and a double otherwise.", () => {
  assert.deepEqual([integer("itemsCount"), integer("rowIndex"), integer("pageSize"), integer("getRowIndexByPrimaryKey"), integer("rowIndexes"), integer("value"), integer("min"), integer("indexOf")], [true, true, true, true, true, false, false, false]);
});

invariant("A JavaScript name is written when camel case of the C# name differs from it.", () => {
  assert.deepEqual([camel("ZIndex"), camel("HtmlAttributes"), camel("HTMLAttributes")], ["zIndex", "htmlAttributes", "htmlAttributes"]);
});

invariant("Two or more string literals are an enum named by EJ2's alias, else by the member.", () => {
  const result = gauge((t) => { const id = t.member("api:Gauge", "mode"); t.holds(id, "read", "other", "", "\"Full\"", 0); t.holds(id, "read", "other", "", "\"half-star\"", 1); });
  assert.deepEqual([lines(result)[0], result.enums[0].name, result.enums[0].values.map((value) => value.cs)], ["public Property<FusionGaugeMode> Mode => Property<FusionGaugeMode>();", "FusionGaugeMode", ["Full", "HalfStar"]]);
  assert.equal(enumMember("2x"), "Value2x");
  const aliased = gauge((t) => { const id = t.member("api:Gauge", "direction", "property", { typeText: "SortDirection" }); t.holds(id, "read", "other", "", "\"Ascending\"", 0); t.holds(id, "read", "other", "", "\"Descending\"", 1); });
  assert.deepEqual([lines(aliased)[0], aliased.enums.map((entry) => entry.name)], ["public Property<FusionGaugeSortDirection> Direction => Property<FusionGaugeSortDirection>();", ["FusionGaugeSortDirection"]]);
});

invariant("A member that reads null takes a nullable type, and one that refuses a null write is read only.", () => {
  const result = gauge((t) => {
    t.holds(t.member("api:Gauge", "label", "property", { readsNull: true, writesNull: true, optional: true }), "read", "other", "", "string");
    t.holds(t.member("api:Gauge", "shown", "property", { readsNull: true }), "read", "other", "", "string");
  });
  assert.deepEqual(lines(result), ["public Property<string?> Label => Property<string?>(optional: true);", "public ReadOnly<string?> Shown => ReadOnly<string?>();"]);
});

invariant("A payload member EJ2 types as a union keeps a door per branch when the probe saw more than one kind.", () => {
  const result = gauge((t) => {
    t.type("api:ChangeArgs", "ChangeArgs");
    const width = t.member("api:ChangeArgs", "width");
    t.holds(width, "read", "other", "", "string", 0);
    t.holds(width, "read", "other", "", "number", 1);
    const id = t.member("api:Gauge", "change", "property", { callable: true });
    t.holds(id, "read", "function", "api:Fn");
    const signature = t.signature(id);
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "args", 0), "value", "object", "api:ChangeArgs", "");
  }, "probe\t1\nmember\tapi\tChangeArgs\twidth\tproperty\tfalse\tfalse\tfalse\tmixed:number|string");
  assert.deepEqual(lines(result).filter((line) => line.includes("Width")), ["public WriteOnly<string> Width => WriteOnly<string>();", "public WriteOnly<double> WidthNumber => WriteOnly<double>(name: \"width\");"]);
});

invariant("A union of scalars with a string is written once per branch.", () => {
  const result = gauge((t) => { const id = t.member("api:Gauge", "width"); t.holds(id, "read", "other", "", "string", 0); t.holds(id, "read", "other", "", "number", 1); });
  assert.deepEqual(lines(result), ["public WriteOnly<string> Width => WriteOnly<string>();", "public WriteOnly<double> WidthNumber => WriteOnly<double>(name: \"width\");"]);
});

invariant("Untyped data under a ROWS name is the caller's rows, as a property, an argument and a return.", () => {
  const result = gauge((t) => {
    t.holds(t.member("api:Gauge", "dataSource"), "read", "other", "", "Object[]".replace("[]", ""), 0);
    const method = t.member("api:Gauge", "getRow", "method", { callable: true });
    const signature = t.signature(method);
    t.holds(signature, "returns", "other", "", "any");
    t.holds(t.parameter(signature, "item", 0), "value", "other", "", "Object");
  });
  assert.deepEqual(lines(result), ["public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>();", "public MethodResult<TRow?> GetRow<TRow>(Arg<TRow> item) => Method<TRow?>([item]);"]);
});

invariant("An object a component holds is a nested mirror of its type, read as a live object.", () => {
  const result = gauge((t) => { t.type("api:Range", "Range"); t.holds(t.member("api:Range", "low"), "read", "other", "", "number"); t.holds(t.member("api:Gauge", "range"), "read", "object", "api:Range"); });
  assert.deepEqual(lines(result), ["public RangeObject Range => LiveObject<RangeObject>();", "public Property<double> Low => Property<double>();"]);
  assert.deepEqual(result.classes.map((entry) => [entry.name, entry.mirror]), [["RangeObject", "Range"]]);
});

invariant("A member that holds a promise has no door.", () => {
  const result = gauge((t) => { const id = t.member("api:Gauge", "ready"); t.row("holds-promise", id); t.holds(id, "read", "other", "", "number"); });
  assert.match(skipped(result, "ready"), /promise/);
});

invariant("A method writes one overload per usable branch and per optional arity.", () => {
  const result = gauge((t) => {
    const signature = t.signature(t.member("api:Gauge", "move", "method", { callable: true }));
    const to = t.parameter(signature, "to", 0);
    t.holds(to, "value", "other", "", "string", 0);
    t.holds(to, "value", "other", "", "number", 1);
    t.holds(t.parameter(signature, "animate", 1, true), "value", "other", "", "boolean");
  });
  assert.deepEqual(lines(result), ["public void Move(Arg<string> to, Arg<bool> animate) => Method([to, animate]);", "public void Move(Arg<double> to, Arg<bool> animate) => Method([to, animate]);", "public void Move(Arg<string> to) => Method([to]);", "public void Move(Arg<double> to) => Method([to]);"]);
});

invariant("An object argument that is not plain data is a typed source, never a live handle.", () => {
  const result = gauge((t) => { t.type("api:Query", "Query"); const signature = t.signature(t.member("api:Gauge", "filter", "method", { callable: true })); t.holds(t.parameter(signature, "query", 0), "value", "object", "api:Query"); });
  assert.equal(lines(result)[0], "public void Filter(TypedSource<Query> query) => Method([(Arg<Query>)query]);");
});

invariant("A method the probe saw return its receiver is read as a value.", () => {
  const build = (t) => { t.type("api:Query", "Query"); t.holds(t.member("api:Gauge", "query"), "read", "object", "api:Query"); for (const name of ["take", "clone"]) { const signature = t.signature(t.member("api:Query", name, "method", { callable: true })); t.holds(signature, "returns", "object", "api:Query"); } };
  const result = gauge(build, "probe\t1\nfluent\tapi\tQuery\ttake\ttrue\nfluent\tapi\tQuery\tclone\tfalse");
  assert.deepEqual(lines(result).filter((line) => /Take|Clone/.test(line)), ["public QueryObject Clone() => ReturnedObject<QueryObject>();", "public MethodResult<QueryObject> Take() => Method<QueryObject>();"]);
});

invariant("An event's payload is its named type, else what the probe saw, else no door.", () => {
  const result = gauge((t) => {
    t.type("api:ChangeArgs", "ChangeArgs");
    t.holds(t.member("api:ChangeArgs", "value"), "read", "other", "", "number");
    for (const [name, payload] of [["change", ["object", "api:ChangeArgs", ""]], ["tick", ["other", "", "any"]], ["idle", ["other", "", "any"]]]) {
      const id = t.member("api:Gauge", name, "property", { callable: true });
      t.holds(id, "read", "function", "api:Fn");
      const signature = t.signature(id);
      t.holds(signature, "returns", "other", "", "void");
      t.holds(t.parameter(signature, "args", 0), "value", ...payload);
    }
  }, "probe\t1\ntype\tapi\tGauge.tick\nmember\tapi\tGauge.tick\tcount\tproperty\tfalse\tfalse\tfalse\tnumber");
  assert.deepEqual(lines(result).filter((line) => line.includes("Event")), ["public Event<ChangeArgs> Change => Event<ChangeArgs>();", "public Event<TickEventArgs> Tick => Event<TickEventArgs>();"]);
  assert.equal(skipped(result, "idle"), "its payload has no type and the probe saw none");
});

invariant("A template is text, and a callback once the probe saw it called.", () => {
  const build = (t) => { t.row("type", "lib:Function", "lib.es5", "Function", "interface", "Function"); const id = t.member("api:Gauge", "itemTemplate"); t.holds(id, "read", "other", "", "string", 0); t.holds(id, "read", "object", "lib:Function", "", 1); };
  assert.deepEqual(lines(gauge(build)), ["public WriteOnly<string> ItemTemplate => WriteOnly<string>();"]);
  assert.deepEqual(lines(gauge(build, "probe\t1\nargument\titemTemplate\t0\trow\tfalse\nargument\titemTemplate\t2\tstring\tfalse")), [
    "public WriteOnly<string> ItemTemplate => WriteOnly<string>();",
    "public Callback<ItemTemplateArgs, string> ItemTemplateCallback => Callback<ItemTemplateArgs, string>(name: \"itemTemplate\");",
    "public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);",
    "public ReadOnly<string> PropName => Argument<string>(2);",
  ]);
});

invariant("A null write the types refuse needs the slice to name it and the probe to see it kept.", () => {
  const build = (t) => t.holds(t.member("api:Gauge", "noRecordsTemplate"), "read", "other", "", "string");
  assert.equal(lines(gauge(build))[0], "public Property<string> NoRecordsTemplate => Property<string>();");
  assert.equal(lines(gauge(build, "probe\t1\ntakes-null\tapi\tGauge\tnoRecordsTemplate"))[0], "public Property<string?> NoRecordsTemplate => Property<string?>();");
});

invariant("A summary is the first sentence of EJ2's text, escaped.", () => {
  assert.equal(summary("Sets the <b>value</b> of {@link Rating}. More text.", "x"), "Sets the value of Rating.");
  assert.equal(summary("", "Mirrors EJ2's value."), "Mirrors EJ2's value.");
});

function generic(build, probe) {
  const rows = [["type", "api:Pick", "api", "Pick", "interface", "Pick"], ["type", "api:Range", "api", "Range", "interface", "Range"], ["member", "api:Range.low", "api:Range", "low", "property", false, false, false, false], ["holds", "r/0", "member", "api:Range.low", "read", 0, "other", "", "number"]];
  build((...columns) => rows.push(columns));
  const model = parseTable(rows.map((row) => row.join("\t")).join("\n"));
  return generate(model, { slice: "FusionPick", root: { module: "api", name: "Pick" }, summary: "A pick.", generic: "TValue", input: null }, readProbe(probe));
}

invariant("A TypeScript enum is an enum named by the slice and the enum.", () => {
  const result = gauge((t) => { t.type("api:Size", "Size", "enum"); t.row("enum-member", "api:Size", "Small", "\"S\""); t.row("enum-member", "api:Size", "Large", "\"L\""); t.holds(t.member("api:Gauge", "size"), "read", "object", "api:Size"); });
  assert.deepEqual([lines(result), result.enums.map((entry) => [entry.name, entry.values.map((value) => value.js)])], [["public Property<FusionGaugeSize> Size => Property<FusionGaugeSize>();"], [["FusionGaugeSize", ["\"S\"", "\"L\""]]]]);
});

invariant("A DOM element is a mirror of its DOM type holding only the closed list.", () => {
  const result = gauge((t) => {
    t.row("type", "lib.dom:HTMLElement", "lib.dom", "HTMLElement", "interface", "HTMLElement");
    for (const [name, text] of [["textContent", "string"], ["offsetWidth", "number"], ["innerHTML", "string"]]) t.holds(t.member("lib.dom:HTMLElement", name, "readonly"), "read", "other", "", text);
    t.holds(t.member("api:Gauge", "element", "readonly"), "read", "object", "lib.dom:HTMLElement");
  });
  assert.deepEqual(lines(result), ["public HTMLElement Element => LiveObject<HTMLElement>();", "public ReadOnly<double> OffsetWidth => ReadOnly<double>();", "public ReadOnly<string> TextContent => ReadOnly<string>();"]);
});

invariant("A method EJ2 types as returning a promise uses MethodAsync.", () => {
  const result = gauge((t) => { const signature = t.signature(t.member("api:Gauge", "refresh", "method", { callable: true }), "promise"); t.holds(signature, "returns", "other", "", "void"); });
  assert.deepEqual(lines(result), ["public void Refresh() => MethodAsync();"]);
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
  const result = gauge((t) => {
    t.row("type", "lib.dom:MouseEvent", "lib.dom", "MouseEvent", "interface", "MouseEvent");
    t.holds(t.member("lib.dom:MouseEvent", "clientX", "readonly"), "read", "other", "", "number");
    const id = t.member("api:Gauge", "resizing", "property", { callable: true });
    t.holds(id, "read", "function", "api:Fn");
    const signature = t.signature(id);
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "args", 0), "value", "other", "", "any");
  }, "probe\t1\nargument\tresizing\t0\tevent:MouseEvent\tfalse");
  assert.deepEqual(lines(result), ["public Event<MouseEvent> Resizing => Event<MouseEvent>();", "public ReadOnly<double> ClientX => ReadOnly<double>();"]);
});

invariant("The probe fills a payload member EJ2's type lacks, and a seeded row overrides EJ2's type.", () => {
  const result = gauge((t) => {
    t.type("api:SelectArgs", "SelectArgs");
    t.type("api:Fields", "Fields");
    t.holds(t.member("api:Fields", "text"), "read", "other", "", "string");
    t.holds(t.member("api:SelectArgs", "itemData"), "read", "object", "api:Fields");
    const id = t.member("api:Gauge", "select", "property", { callable: true });
    t.holds(id, "read", "function", "api:Fn");
    const signature = t.signature(id);
    t.holds(signature, "returns", "other", "", "void");
    t.holds(t.parameter(signature, "args", 0), "value", "object", "api:SelectArgs");
  }, "probe\t1\nmember\tapi\tSelectArgs\titemData\tproperty\tfalse\tfalse\tfalse\trow\nmember\tapi\tSelectArgs\tname\tproperty\tfalse\tfalse\tfalse\tstring");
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
  }, "probe\t1\nmember\tapi\tChangeArgs\tvalue\tproperty\tfalse\tfalse\tfalse\tvalue");
  const config = { slice: "FusionPick", root: { module: "api", name: "Pick" }, summary: "A pick.", generic: "TValue", input: { value: "value", committedBy: "change" } };
  const text = render(result, config);
  assert.match(text, /public sealed class FusionPick<TValue> : FusionComponent, IInputComponent/);
  assert.match(text, /public FusionPick\.RangeObject Range => LiveObject<FusionPick\.RangeObject>\(\);/);
  assert.match(text, /public static class FusionPick\n\{\n[\s\S]*public sealed class RangeObject : JsObject/);
  assert.match(text, /public sealed class ChangeArgs : JsObject\n    \{[\s\S]*public Property<TValue> Value => Property<TValue>\(\);/);
});

invariant("The shared DataManager gets no door on a component.", () => {
  const result = gauge((t) => {
    t.row("type", "dm:DataManager", "@syncfusion/ej2-data", "DataManager", "class", "DataManager");
    t.holds(t.member("api:Gauge", "source"), "read", "object", "dm:DataManager");
    const signature = t.signature(t.member("api:Gauge", "bind", "method", { callable: true }));
    t.holds(t.parameter(signature, "manager", 0), "value", "object", "dm:DataManager");
  });
  assert.deepEqual([lines(result), skipped(result, "source"), skipped(result, "bind")], [[], SHARED_REASON, SHARED_REASON]);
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
  assert.deepEqual(result.enums.map((entry) => entry.name), ["FusionGaugeEditSettingsMode", "FusionGaugeFilterSettingsMode"]);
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
  assert.deepEqual(result.classes.map((entry) => entry.name), ["ToolbarObject", "GridsToolbar"]);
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
  assert.match(render(result, { slice: "FusionGauge", root: { module: "api", name: "Gauge" }, summary: "A gauge.", generic: null, input: null }), /public sealed class FusionGaugeIndex\n\{\n    \/\/\/ <summary>EJ2's cellIndex.<\/summary>\n    \[JsonPropertyName\("cellIndex"\)\]\n    \[JsonIgnore\(Condition = JsonIgnoreCondition.WhenWritingNull\)\]\n    public int\? CellIndex \{ get; init; \}/);
});

invariant("An async return keeps values, row lists and records, and never a single untyped row.", () => {
  const result = gauge((t) => {
    t.row("type", "lib:Object", "lib.es5", "Object", "interface", "Object");
    t.holds(t.signature(t.member("api:Gauge", "getRecords", "method", { callable: true }), "mixed"), "returns", "items", "lib:Object");
    t.holds(t.signature(t.member("api:Gauge", "export", "method", { callable: true }), "promise"), "returns", "other", "", "any");
  });
  assert.deepEqual(lines(result), ["public void Export() => MethodAsync();", "public MethodResult<IReadOnlyList<TRow>> GetRecords<TRow>() => MethodAsync<IReadOnlyList<TRow>>();"]);
});

invariant("A parameter that names fields takes one Field, never a list of strings.", () => {
  const result = gauge((t) => {
    const keys = t.parameter(t.signature(t.member("api:Gauge", "hideColumns", "method", { callable: true })), "keys", 0);
    t.holds(keys, "value", "other", "", "string", 0);
    t.holds(keys, "value", "items", "", "string", 1);
  });
  assert.deepEqual(lines(result), ["public void HideColumns(Arg<Field> keys) => Method([keys]);"]);
});

invariant("The slice names an untyped return's EJ2 type under returns.", () => {
  const build = (t) => {
    t.row("type", "lib:Object", "lib.es5", "Object", "interface", "Object");
    t.type("api:Changes", "Changes", "alias");
    t.holds(t.member("api:Changes", "addedRecords", "property", { optional: true }), "read", "items", "lib:Object");
    t.holds(t.signature(t.member("api:Gauge", "getChanges", "method", { callable: true })), "returns", "other", "", "any");
  };
  assert.deepEqual(lines(gauge(build)), ["public MethodResult<TRow?> GetChanges<TRow>() => Method<TRow?>();"]);
  assert.deepEqual(lines(gauge(build, "probe\t1", { returns: { getChanges: "Changes" } })), ["public MethodResult<FusionGaugeChanges<TRow>> GetChanges<TRow>() => Method<FusionGaugeChanges<TRow>>();"]);
});

invariant("The slice states an enum for a string parameter under literals, from EJ2's own table.", () => {
  const result = gauge((t) => t.holds(t.parameter(t.signature(t.member("api:Gauge", "filter", "method", { callable: true })), "op", 0), "value", "other", "", "string"), "probe\t1", { literals: { "filter.op": { from: "data.DataUtil.fnOperators", values: { Equal: "equal", NotEqual: "notequal" } } } });
  assert.deepEqual([lines(result), result.enums.map((entry) => [entry.name, entry.values.map((value) => value.cs + "=" + value.js)])], [["public void Filter(Arg<FusionGaugeOp> op) => Method([op]);"], [["FusionGaugeOp", ["Equal=equal", "NotEqual=notequal"]]]]);
});

invariant("The slice pins a trailing parameter under fixed, and the door no longer takes it.", () => {
  const result = gauge((t) => {
    const signature = t.signature(t.member("api:Gauge", "hide", "method", { callable: true }));
    t.holds(t.parameter(signature, "label", 0), "value", "other", "", "string");
    t.holds(t.parameter(signature, "by", 1, true), "value", "other", "", "string");
  }, "probe\t1", { fixed: { "hide.by": "field" } });
  assert.deepEqual(lines(result), ["public void Hide(Arg<string> label) => Method([label, Fixed(\"field\")]);"]);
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

invariant("A Function is a template only beside a string or under a Template name.", () => {
  const result = gauge((t) => {
    t.row("type", "lib:Function", "lib.es5", "Function", "interface", "Function");
    t.holds(t.member("api:Gauge", "handler"), "read", "object", "lib:Function");
    t.holds(t.member("api:Gauge", "rowTemplate"), "read", "object", "lib:Function");
  });
  assert.deepEqual([lines(result), skipped(result, "handler")], [["public WriteOnly<string> RowTemplate => WriteOnly<string>();"], "a Function EJ2 gives no signature"]);
});

invariant("A payload value with exactly a seeded row's keys is a row, edited or not, and a list of them is rows.", () => {
  const seeded = { held: [], rows: [{ id: 1, name: "Ada" }] };
  assert.deepEqual([describe({ id: 1, name: "Ada" }, 0, seeded).type, describe({ name: "Adan", id: 1 }, 0, seeded).type, describe([{ id: 1, name: "Ada" }, { id: 2, name: "Ben" }], 0, seeded).type, describe({ id: 2 }, 0, seeded).type, describe({ id: 1, name: "Ada", ward: "North" }, 0, seeded).type], ["row", "row", "rows", "object", "object"]);
});

invariant("A value whose key holds value and equals a value the component held is TValue.", () => {
  const seeded = { held: ["apple"], rows: [] };
  assert.deepEqual([describe("apple", 1, seeded, "itemValue").type, describe("apple", 1, seeded, "text").type, describe("pear", 1, seeded, "value").type], ["value", "string", "string"]);
});

invariant("An event or template the probe saw no call of needs its reason under unraisable, and a reason for one it saw is refused.", () => {
  assert.deepEqual(unraisedProblems(["open", "close", "drop"], ["open"], { close: "the page's code raises it", open: "a stale reason", shake: "no such event" }), [
    "drop was not raised, and unraisable gives no reason",
    "open was raised, so unraisable cannot name it",
    "shake is no event or template the probe watches",
  ]);
});

invariant("An object deeper than two levels is recorded as an object with no members.", () => {
  assert.deepEqual(describe({ a: { b: { c: 1 } } }, 0, { held: [], rows: [] }), { type: "object", members: { a: { type: "object", members: { b: { type: "object" } } } } });
});

test("every line of references/invariants.md is a test here, and every test a line", () => {
  const doc = readFileSync(new URL("../references/invariants.md", import.meta.url), "utf8").split("## What does a probe run hold?")[0];
  assert.deepEqual([...doc.matchAll(/^- (.+)$/gm)].map((match) => match[1].replace(/\x60/g, "")).sort(), held.slice().sort());
});
