import type { Context } from "./context.ts";
import { summary } from "./docs.ts";
import { ROWS } from "./ej2.ts";
import { mentions, named, type Branch, type CsType, type DataRecord, type Skip } from "./ir.ts";
import { alias, identifier, modulePascal, parameter, pascal } from "./names.ts";
import { refusal } from "./reasons.ts";
import { branches, shape, widened } from "./shapes.ts";
import { documentedOf, holdsOf, membersOf, namedOf } from "./table.ts";

const upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

function typeOf(record: DataRecord): CsType {
  return named(record.name, record.generic ? [named("TRow")] : []);
}

function valueType(context: Context, branch: Branch): CsType | null {
  switch (branch.kind) {
    case "value":
    case "values":
    case "row":
    case "rows":
      return branch.type;
    case "object":
      return recordOf(context, branch.ref);
    case "objects": {
      const record = recordOf(context, branch.ref);
      return record === null ? null : named("IReadOnlyList", [record]);
    }
    case "element":
    case "elements":
    case "weak":
    case "self":
    case "function":
    case "promise":
    case "template":
    case "other":
      return null;
  }
}

function unformed(js: string, found: readonly Branch[]): Skip {
  const [only] = found;
  if (found.length === 0 || only === undefined) return { kind: "skip", owner: "", js, reason: "noValue" };
  return found.length === 1 ? { kind: "skip", owner: "", js, reason: "holds", branch: only } : { kind: "skip", owner: "", js, reason: "union", branches: found };
}

export function recordOf(context: Context, ref: string): CsType | null {
  if (context.records.has(ref)) {
    const known = context.records.get(ref) ?? null;
    return known === null ? null : typeOf(known);
  }
  const type = context.table.types.get(ref);
  if (type === undefined || (type.kind !== "interface" && type.kind !== "alias") || context.building.has(ref)) return null;
  context.building.add(ref);
  const members: DataRecord["members"][number][] = [];
  const left: Skip[] = [];
  let plain = true;
  for (const member of membersOf(context.table, ref)) {
    const documented = documentedOf(context.table, member.id);
    if (documented.hidden || documented.deprecated) {
      left.push({ kind: "skip", owner: "", js: member.name, reason: documented.hidden ? "hidden" : "deprecated" });
      continue;
    }
    if (!identifier(member.name)) {
      if (member.optional) {
        left.push({ kind: "skip", owner: "", js: member.name, reason: "notIdentifier" });
        continue;
      }
      plain = false;
      break;
    }
    if (member.kind === "method" || member.callable) {
      plain = false;
      break;
    }
    const parts = widened(context.table, shape(context.table, holdsOf(context.table, member.id, "read"), context.rootId).parts, documented.typeText, namedOf(context.table, member.id));
    const found = branches(context, parts, member.name, { alias: alias(documented.typeText), owner: type.bare });
    const rows = ROWS.has(member.name) ? found.find((branch) => branch.kind === "rows" || branch.kind === "row") : undefined;
    const [only] = found;
    const cs = rows !== undefined ? valueType(context, rows) : found.length === 1 && only !== undefined ? valueType(context, only) : null;
    if (cs === null && member.optional) {
      left.push(unformed(member.name, found));
      continue;
    }
    if (cs === null) {
      plain = false;
      break;
    }
    members.push({ js: member.name, cs: pascal(member.name), type: cs, optional: member.optional || member.readsNull, doc: summary(documented.text, "EJ2's " + member.name + ".") });
  }
  const firsts = new Map<string, string>();
  for (const member of members.toSorted((left, right) => (left.js < right.js ? -1 : left.js > right.js ? 1 : 0))) if (!firsts.has(member.cs)) firsts.set(member.cs, member.js);
  members.splice(0, members.length, ...members.map((member) => (firsts.get(member.cs) === member.js ? member : { ...member, cs: parameter(member.js) })));
  context.building.delete(ref);
  if (!plain || members.length === 0) {
    context.records.set(ref, null);
    return null;
  }
  const bare = type.bare.startsWith("I") && upper.includes(type.bare.charAt(1)) && type.bare.length > 1 ? type.bare.slice(1) : type.bare;
  const slice = context.config.slice;
  const name = [slice + bare, slice + modulePascal(type.module) + bare].find((candidate) => ![...context.records.values()].some((entry) => entry !== null && entry.name === candidate));
  if (name === undefined) throw refusal("recordsShareName", slice + bare);
  const record: DataRecord = {
    name,
    generic: members.some((member) => mentions(member.type, "TRow")),
    module: type.module,
    mirror: type.name,
    doc: summary(documentedOf(context.table, ref).text, "A value EJ2 takes or answers as " + type.name + ", built in C#."),
    members,
  };
  context.records.set(ref, record);
  for (const skipped of left) context.verdicts.push({ ...skipped, owner: name });
  return typeOf(record);
}

export function recordList(context: Context): readonly DataRecord[] {
  return [...context.records.values()].filter((entry) => entry !== null).toSorted((left, right) => (left.name < right.name ? -1 : 1));
}
