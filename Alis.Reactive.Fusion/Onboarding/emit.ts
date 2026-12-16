import { xml } from "./docs.ts";
import { BROWSER_FILE } from "./ej2.ts";
import { doorParameters, mentions, mirrorsOf, typesOf, type Branch, type CsType, type Door, type Owner, type SliceModel, type Skip } from "./ir.ts";
import { camel, parameter } from "./names.ts";
import { composedSkipTexts, skipTexts } from "./reasons.ts";

function typeText(model: SliceModel, type: CsType): string {
  const name = type.kind === "named" ? type.name + (type.args.length > 0 ? "<" + type.args.map((arg) => typeText(model, arg)).join(", ") + ">" : "") : (model.unions[type.id] ?? "");
  return type.nullable ? name + "?" : name;
}

interface Written {
  readonly line: string;
  readonly form: string;
}

function written(model: SliceModel, door: Door, mirror: (name: string) => string): Written {
  const named = camel(door.cs) === door.js ? [] : ["name: \"" + door.js + "\""];
  const flags = (optional: boolean, nullable: boolean): readonly string[] => [...named, ...(optional ? ["optional: true"] : []), ...(nullable ? ["nullable: true"] : [])];
  switch (door.kind) {
    case "Property":
    case "ReadOnly":
    case "WriteOnly": {
      const form = door.kind + "<" + typeText(model, door.type) + ">";
      return { line: "public " + form + " " + door.cs + (door.rowGeneric ? "<TRow>()" : "") + " => " + form + "(" + flags(door.optional, false).join(", ") + ");", form };
    }
    case "LiveObject":
      return { line: "public " + mirror(door.mirror) + " " + door.cs + " => LiveObject<" + mirror(door.mirror) + ">(" + flags(door.optional, door.nullable).join(", ") + ");", form: "LiveObject<" + door.mirror + ">" };
    case "LiveSource": {
      const held = door.nullable ? "?" : "";
      const form = "ReadOnly<" + mirror(door.mirror) + held + ">";
      return { line: "public " + form + " " + door.cs + " => " + form + "(" + flags(door.optional, false).join(", ") + ");", form: "ReadOnly<" + door.mirror + held + ">" };
    }
    case "LiveObjects":
      return {
        line: "public LiveObjects<" + mirror(door.mirror) + "> " + door.cs + " => LiveObjects<" + mirror(door.mirror) + ">(" + flags(door.optional, door.nullable).join(", ") + ");",
        form: "LiveObjects<" + door.mirror + ">",
      };
    case "Event": {
      const declared = door.payload === null ? "Event" : "Event<" + mirror(door.payload) + ">";
      return { line: "public " + declared + " " + door.cs + " => " + declared + "(" + named.join(", ") + ");", form: door.payload === null ? "Event" : "Event<" + door.payload + ">" };
    }
    case "Callback": {
      const declared = "Callback<" + mirror(door.payload) + ", " + typeText(model, door.answer) + ">";
      return { line: "public " + declared + " " + door.cs + " => " + declared + "(" + flags(door.optional, false).join(", ") + ");", form: "Callback<" + door.payload + ", " + typeText(model, door.answer) + ">" };
    }
    case "Argument": {
      const type = typeText(model, door.type);
      const generic = door.type.kind === "named" && door.type.name === "TRow";
      return { line: "public ReadOnly<" + type + "> " + door.cs + (generic ? "<TRow>()" : "") + " => Argument<" + type + ">(" + String(door.position) + ");", form: "Argument" };
    }
    case "Method":
    case "MethodAsync":
    case "MethodResult":
    case "MethodResultAsync":
    case "FluentMethod":
    case "ReturnedObject":
    case "ReturnedObjects": {
      const list = door.parameters.map((each) => (each.kind === "arg" ? "Arg<" + typeText(model, each.type) + "> " : "TypedSource<" + mirror(each.mirror) + (each.nullable ? "?" : "") + "> ") + parameter(each.name));
      const passed = door.parameters.map((each) => (each.kind === "arg" ? "" : "(Arg<" + mirror(each.mirror) + (each.nullable ? "?" : "") + ">)") + parameter(each.name));
      const pins = door.pins.map((pin) => "Fixed(" + JSON.stringify(pin) + ")");
      const array = passed.length === 0 && pins.length === 0 ? [] : ["[" + [...passed, ...pins].join(", ") + "]"];
      const head = door.cs + (door.rowGeneric ? "<TRow>" : "") + "(" + list.join(", ") + ")";
      const calls = (declared: string, called: string, nullable: boolean): string => "public " + declared + " " + head + " => " + called + "(" + [...array, ...flags(door.optional, nullable)].join(", ") + ");";
      switch (door.kind) {
        case "Method":
        case "MethodAsync":
          return { line: calls("void", door.kind, false), form: door.kind };
        case "MethodResult":
        case "MethodResultAsync": {
          const form = (door.kind === "MethodResult" ? "Method<" : "MethodAsync<") + typeText(model, door.type) + ">";
          return { line: calls("MethodResult<" + typeText(model, door.type) + ">", form, false), form };
        }
        case "FluentMethod":
          return { line: calls("MethodResult<" + mirror(door.mirror) + ">", "Method<" + mirror(door.mirror) + ">", false), form: "Method<" + door.mirror + ">" };
        case "ReturnedObject":
          return { line: calls(mirror(door.mirror), "ReturnedObject<" + mirror(door.mirror) + ">", door.nullable), form: "ReturnedObject<" + door.mirror + ">" };
        case "ReturnedObjects":
          return { line: calls("LiveObjects<" + mirror(door.mirror) + ">", "ReturnedObjects<" + mirror(door.mirror) + ">", door.nullable), form: "ReturnedObjects<" + door.mirror + ">" };
      }
    }
  }
}

function branchText(model: SliceModel, branch: Branch): string {
  switch (branch.kind) {
    case "value":
    case "values":
    case "row":
    case "rows":
      return branch.kind + " " + typeText(model, branch.type);
    case "object":
    case "objects":
    case "element":
    case "elements":
      return branch.kind + " " + branch.ref;
    case "other":
      return branch.text.length === 0 ? branch.kind : branch.kind + " " + branch.text;
    case "weak":
    case "self":
    case "function":
    case "promise":
    case "template":
      return branch.kind;
  }
}

function skipText(model: SliceModel, skipped: Skip): string {
  if (skipped.reason === "union") return composedSkipTexts.union(skipped.branches.map((branch) => branchText(model, branch)).join(", "));
  if (skipped.reason === "holds") return composedSkipTexts.holds(branchText(model, skipped.branch));
  if (skipped.reason === "unwrittenBranch") return composedSkipTexts.unwrittenBranch(branchText(model, skipped.branch));
  if (skipped.reason === "parameterHidden") return composedSkipTexts.parameterHidden(skipped.parameter);
  if (skipped.reason === "parameterUnusable") return composedSkipTexts.parameterUnusable(skipped.parameter);
  if (skipped.reason === "argumentHolds") return composedSkipTexts.argumentHolds(skipped.position, skipped.observed);
  if (skipped.reason === "probeSaw") return composedSkipTexts.probeSaw(skipped.observed);
  if (skipped.reason === "unheard") return composedSkipTexts.unheard(skipped.text);
  if (skipped.reason === "hand") return composedSkipTexts.hand(skipped.text);
  return skipTexts[skipped.reason];
}

export function coverage(model: SliceModel): string {
  const rows = model.verdicts.map((verdict): readonly string[] => {
    if (verdict.kind === "skip") return [verdict.owner, verdict.reason === "neverCalled" ? verdict.js + " as a function" : verdict.js, "skip", skipText(model, verdict)];
    if (verdict.kind === "overloads") return [verdict.owner, verdict.js, "door", String(verdict.count) + " overload" + (verdict.count === 1 ? "" : "s")];
    return [verdict.owner, verdict.js, "door", written(model, verdict, (name) => name).form];
  });
  return ["coverage\t1", ...rows.map((row) => row.join("\t"))].join("\n") + "\n";
}

export function declaration(model: SliceModel): string {
  const out: string[] = [];
  const write = (depth: number, text: string): void => {
    out.push(text.length === 0 ? "" : "    ".repeat(depth) + text);
  };
  const twins = model.classes.filter((entry) => model.generic && !entry.valueBound);
  const twinNames = new Set(twins.map((entry) => entry.name));
  const members = (owner: Owner, depth: number): void => {
    const mirror = (name: string): string => (owner.valueBound && twinNames.has(name) ? model.slice + "." + name : name);
    for (const [index, door] of owner.doors.entries()) {
      if (index > 0) write(depth, "");
      write(depth, "/// <summary>" + door.doc + "</summary>");
      write(depth, written(model, door, mirror).line);
    }
  };
  const doorTypes = [model.root, ...model.classes].flatMap((owner) => owner.doors.flatMap(typesOf));
  const recordTypes = model.records.flatMap((record) => record.members.map((member) => member.type));
  const holds = (name: string): boolean => [...doorTypes, ...recordTypes].some((type) => mentions(type, name));
  const takesArguments = [model.root, ...model.classes].some((owner) => owner.doors.some((door) => doorParameters(door).length > 0));
  const usings: readonly (readonly [boolean, string])[] = [
    [holds("DateTime"), "System"],
    [holds("IReadOnlyList") || holds("IReadOnlyDictionary"), "System.Collections.Generic"],
    [model.enums.some((entry) => !entry.numeric) || model.records.length > 0, "System.Text.Json.Serialization"],
    [true, "Alis.Reactive.Declarations"],
    [model.input !== null, "Alis.Reactive.InputsAndIds"],
    [[model.root, ...model.classes].some((owner) => owner.doors.some((door) => mirrorsOf(door).includes(BROWSER_FILE))), "Alis.Reactive.RequestsAndResponses"],
    [takesArguments, "Alis.Reactive.ValuesAndSources"],
  ];
  for (const [used, name] of usings) if (used) out.push("using " + name + ";");
  out.push("", "namespace Alis.Reactive.Fusion.FusionComponents;", "");
  write(0, "/// <summary>");
  write(0, "/// " + model.root.doc);
  write(0, "/// </summary>");
  write(0, "[Mirrors(\"" + model.root.module + "\", \"" + model.root.mirror + "\")]");
  write(0, "public sealed " + (model.partial ? "partial " : "") + "class " + model.slice + (model.generic ? "<TValue>" : "") + " : FusionComponent" + (model.input === null ? "" : ", IInputComponent"));
  write(0, "{");
  members(model.root, 1);
  if (model.input !== null) {
    write(1, "");
    write(1, "ComponentInput IInputComponent.Input => ComponentInput.Of(" + model.input.value.cs + ", committedBy: " + model.input.committedBy.cs + ");");
  }
  const nestedClass = (entry: Owner): void => {
    write(1, "");
    write(1, "/// <summary>" + entry.doc + "</summary>");
    write(1, "[Mirrors(\"" + entry.module + "\", \"" + entry.mirror + "\")]");
    write(1, "public sealed class " + entry.name + (entry.evented ? " : EventedObject" : " : JsObject"));
    write(1, "{");
    if (entry.evented) {
      write(2, "/// <inheritdoc />");
      write(2, "protected override EventListening Listening => EventListening.CallbackProperties;");
      if (entry.doors.length > 0) write(2, "");
    }
    members(entry, 2);
    write(1, "}");
  };
  for (const entry of model.classes.filter((other) => !twinNames.has(other.name))) nestedClass(entry);
  write(0, "}");
  if (twins.length > 0) {
    write(0, "");
    write(0, "/// <summary>");
    write(0, "/// The EJ2 objects <see cref=\"" + model.slice + "{TValue}\"/> reads and passes that do not depend on its value type.");
    write(0, "/// </summary>");
    write(0, "public static class " + model.slice);
    write(0, "{");
    twins.forEach(nestedClass);
    write(0, "}");
  }
  for (const record of model.records) {
    write(0, "");
    write(0, "/// <summary>" + record.doc + "</summary>");
    if (record.generic) write(0, "/// <typeparam name=\"TRow\">The class of the rows.</typeparam>");
    write(0, "[Mirrors(\"" + record.module + "\", \"" + record.mirror + "\")]");
    write(0, "public sealed class " + record.name + (record.generic ? "<TRow>" : ""));
    write(0, "{");
    for (const [index, member] of record.members.entries()) {
      if (index > 0) write(1, "");
      write(1, "/// <summary>" + member.doc + "</summary>");
      write(1, "[JsonPropertyName(\"" + member.js + "\")]");
      if (member.optional) write(1, "[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]");
      write(1, "public " + (member.optional ? "" : "required ") + typeText(model, member.type) + (member.optional ? "?" : "") + " " + member.cs + " { get; init; }");
    }
    write(0, "}");
  }
  for (const entry of model.enums) {
    write(0, "");
    write(0, "/// <summary>" + entry.doc + "</summary>");
    if (!entry.numeric) write(0, "[JsonConverter(typeof(JsonStringEnumConverter<" + entry.name + ">))]");
    write(0, "public enum " + entry.name);
    write(0, "{");
    for (const [index, value] of entry.values.entries()) {
      if (index > 0) write(1, "");
      write(1, "/// <summary>EJ2's " + xml(value.js) + ".</summary>");
      if (entry.numeric) write(1, value.cs + " = " + value.js + ",");
      else {
        write(1, "[JsonStringEnumMemberName(\"" + value.js + "\")]");
        write(1, value.cs + ",");
      }
    }
    write(0, "}");
  }
  return out.join("\n") + "\n";
}
