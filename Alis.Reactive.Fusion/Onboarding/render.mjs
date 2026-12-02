import { pascal, summary, xml } from "./rules.mjs";

export function render(result, config) {
  const out = [];
  const indent = (depth) => "    ".repeat(depth);
  const write = (depth, text) => out.push(text.length === 0 ? "" : indent(depth) + text);
  const members = (list, depth) => list.forEach((member, index) => {
    if (index > 0) write(depth, "");
    write(depth, "/// <summary>" + member.doc + "</summary>");
    write(depth, member.line);
  });
  const valueBound = new Set();
  if (config.generic === "TValue") {
    const mentions = (entry, name) => entry.members.some((member) => new RegExp("(^|[^A-Za-z0-9])" + name + "([^A-Za-z0-9]|$)").test(member.line));
    for (let grew = true; grew;) {
      grew = false;
      for (const entry of result.classes) {
        if (valueBound.has(entry)) continue;
        if (mentions(entry, "TValue") || [...valueBound].some((other) => mentions(entry, other.name))) { valueBound.add(entry); grew = true; }
      }
    }
  }
  const twin = config.generic === "TValue" ? result.classes.filter((entry) => !valueBound.has(entry)) : [];
  for (const entry of [result.root, ...valueBound]) {
    for (const member of entry.members) {
      for (const other of twin) member.line = member.line.replace(new RegExp("(^|[^A-Za-z0-9.\"])" + other.name + "(?=[^A-Za-z0-9\"]|$)", "g"), (_, before) => before + config.slice + "." + other.name);
    }
  }
  const lines = [result.root, ...result.classes].flatMap((entry) => entry.members.map((member) => member.line)).join("\n");
  const usings = [
    [/DateTime/.test(lines), "System"],
    [/IReadOnlyList</.test(lines) || result.records.some((entry) => entry.members.some((member) => member.type.includes("IReadOnlyList<"))), "System.Collections.Generic"],
    [result.enums.some((entry) => !entry.numeric) || result.records.length > 0, "System.Text.Json.Serialization"],
    [true, "Alis.Reactive.Declarations"],
    [/ChildElement/.test(lines), "Alis.Reactive.Elements"],
    [Boolean(config.input), "Alis.Reactive.InputsAndIds"],
    [/Arg</.test(lines), "Alis.Reactive.ValuesAndSources"],
  ];
  for (const [used, name] of usings) if (used) out.push("using " + name + ";");
  out.push("", "namespace Alis.Reactive.Fusion.FusionComponents;", "");
  write(0, "/// <summary>");
  write(0, "/// " + xml(config.summary));
  write(0, "/// </summary>");
  write(0, "[Mirrors(\"" + config.root.module + "\", \"" + config.root.name + "\")]");
  const generic = config.generic === "TValue" ? "<TValue>" : "";
  write(0, "public sealed class " + config.slice + generic + " : FusionComponent" + (config.input ? ", IInputComponent" : ""));
  write(0, "{");
  members(result.root.members, 1);
  if (config.input) {
    write(1, "");
    write(1, "ComponentInput IInputComponent.Input => ComponentInput.Of(" + pascal(config.input.value) + ", committedBy: " + pascal(config.input.committedBy) + ");");
  }
  const nestedClass = (entry) => {
    write(1, "");
    write(1, "/// <summary>" + summary(entry.doc, "What EJ2 passes or holds as " + entry.mirror + ".") + "</summary>");
    write(1, "[Mirrors(\"" + entry.module + "\", \"" + entry.mirror + "\")]");
    write(1, "public sealed class " + entry.name + " : JsObject");
    write(1, "{");
    members(entry.members, 2);
    write(1, "}");
  };
  for (const entry of result.classes.filter((other) => !twin.includes(other))) nestedClass(entry);
  write(0, "}");
  if (twin.length > 0) {
    write(0, "");
    write(0, "/// <summary>");
    write(0, "/// The EJ2 objects <see cref=\"" + config.slice + "{TValue}\"/> reads and passes that do not depend on its value type.");
    write(0, "/// </summary>");
    write(0, "public static class " + config.slice);
    write(0, "{");
    twin.forEach(nestedClass);
    write(0, "}");
  }
  for (const entry of result.records) {
    write(0, "");
    write(0, "/// <summary>" + summary(entry.doc, "A value EJ2 takes or answers as " + entry.mirror + ", built in C#.") + "</summary>");
    if (entry.generic) write(0, "/// <typeparam name=\"TRow\">The class of the rows.</typeparam>");
    write(0, "[Mirrors(\"" + entry.module + "\", \"" + entry.mirror + "\")]");
    write(0, "public sealed class " + entry.name + (entry.generic ? "<TRow>" : ""));
    write(0, "{");
    entry.members.forEach((member, index) => {
      if (index > 0) write(1, "");
      write(1, "/// <summary>" + member.doc + "</summary>");
      write(1, "[JsonPropertyName(\"" + member.name + "\")]");
      if (member.optional) write(1, "[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]");
      write(1, "public " + (member.optional ? "" : "required ") + member.type + (member.optional ? "?" : "") + " " + member.cs + " { get; init; }");
    });
    write(0, "}");
  }
  for (const entry of result.enums) {
    write(0, "");
    write(0, "/// <summary>" + summary(entry.doc, "The values EJ2 takes here, written by name.") + "</summary>");
    if (!entry.numeric) write(0, "[JsonConverter(typeof(JsonStringEnumConverter<" + entry.name + ">))]");
    write(0, "public enum " + entry.name);
    write(0, "{");
    entry.values.forEach((value, index) => {
      if (index > 0) write(1, "");
      write(1, "/// <summary>EJ2's " + xml(value.js) + ".</summary>");
      if (entry.numeric) write(1, value.cs + " = " + value.js + ",");
      else { write(1, "[JsonStringEnumMemberName(\"" + value.js + "\")]"); write(1, value.cs + ","); }
    });
    write(0, "}");
  }
  return out.join("\n") + "\n";
}

export function coverage(result) {
  return ["coverage\t1", ...result.coverage.map((row) => row.join("\t"))].join("\n") + "\n";
}
