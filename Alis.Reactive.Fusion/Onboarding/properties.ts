import { door, nested, skip, stated, type ClassEntry, type Context } from "./context.ts";
import { summary } from "./docs.ts";
import { BROWSER_FILE, ELEMENT_MEMBERS, EVENT_MEMBERS, FILE_TYPES, PLUMBING, ROWS } from "./ej2.ts";
import { callable, template } from "./events.ts";
import { mentions, named, orNull, sameType, type Branch, type CsType, type Door } from "./ir.ts";
import { method } from "./methods.ts";
import { alias, csName, identifier } from "./names.ts";
import { refusal } from "./reasons.ts";
import { recordOf } from "./records.ts";
import { declareSeen } from "./seen.ts";
import { branches, isTemplate, shape, sharedOnly, untypedFunction, widened, type Part } from "./shapes.ts";
import { documentedOf, hiddenWithBehavior, holdsOf, namedOf, typeId, type TableMember } from "./table.ts";

type Access = "Property" | "ReadOnly" | "WriteOnly";

interface Pair {
  readonly first: Branch;
  readonly second: Branch;
  readonly suffix: string;
}

const formOrder = ["string", "value", "values", "element", "elements", "object", "objects"];
const valueSuffix: ReadonlyMap<string, string> = new Map([
  ["double", "Number"],
  ["int", "Number"],
  ["bool", "Boolean"],
  ["DateTime", "Date"],
]);
const formSuffix: ReadonlyMap<string, string> = new Map([
  ["values", "List"],
  ["element", "Element"],
  ["elements", "Elements"],
  ["object", "Object"],
  ["objects", "Objects"],
]);
const scalarSuffix: ReadonlyMap<string, string> = new Map([
  ["string", ""],
  ["double", "Number"],
  ["int", "Number"],
  ["bool", "Boolean"],
  ["DateTime", "Date"],
]);
const observedScalar: ReadonlyMap<string, string> = new Map([
  ["string", "string"],
  ["double", "number"],
  ["int", "number"],
  ["bool", "boolean"],
  ["DateTime", "date"],
]);
const stringType = named("string");
const upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

function scalarName(type: CsType): string {
  return type.kind === "named" && type.args.length === 0 && !type.nullable ? type.name : "";
}

function twoForms(found: readonly Branch[]): Pair | null {
  if (found.length !== 2 || found.every((branch) => branch.kind === "value")) return null;
  const rank = (branch: Branch): number => formOrder.indexOf(branch.kind === "value" && sameType(branch.type, stringType) ? "string" : branch.kind);
  if (found.some((branch) => rank(branch) === -1)) return null;
  const [first, second] = found.toSorted((left, right) => rank(left) - rank(right));
  if (first === undefined || second === undefined) return null;
  const suffix = second.kind === "value" ? valueSuffix.get(scalarName(second.type)) : formSuffix.get(second.kind);
  return suffix === undefined || rank(first) === rank(second) ? null : { first, second, suffix };
}

function observedForm(branch: Branch): string | undefined {
  switch (branch.kind) {
    case "value":
      return observedScalar.get(scalarName(branch.type));
    case "values":
    case "objects":
      return "array";
    case "element":
    case "elements":
    case "object":
      return branch.kind;
    case "function":
    case "other":
    case "promise":
    case "row":
    case "rows":
    case "self":
    case "template":
    case "weak":
      return undefined;
  }
}

function unread(context: Context, member: TableMember, owner: ClassEntry, branch: Branch, cs: string, doc: string, writesNull: boolean, observed: string): readonly Door[] {
  const writable = member.kind !== "readonly" && (branch.kind === "value" || branch.kind === "values" || ((branch.kind === "object" || branch.kind === "objects") && recordOf(context, branch.ref) !== null));
  if (!writable) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "probeSaw", observed });
  return form(context, member, owner, branch, cs, doc, "WriteOnly", "WriteOnly", writesNull, writesNull);
}

function single(context: Context, member: TableMember, owner: ClassEntry, branch: Branch, cs: string, doc: string, kind: Access, access: Access, nullable: boolean): readonly Door[] {
  const fields = { owner: owner.name, js: member.name, cs, doc, optional: member.optional };
  switch (branch.kind) {
    case "value":
    case "values":
      return door(context, { kind: access, ...fields, type: orNull(branch.type, nullable), rowGeneric: false });
    case "row":
      return door(context, { kind: access, ...fields, type: orNull(branch.type, nullable), rowGeneric: true });
    case "rows":
      return door(context, { kind, ...fields, type: branch.type, rowGeneric: true });
    case "object":
    case "objects":
    case "element":
    case "elements": {
      const mapped = stated(context, "arguments", context.table.types.get(branch.ref)?.name ?? "");
      if (mapped !== undefined && owner === context.root) return door(context, { kind: "WriteOnly", ...fields, type: mapped, rowGeneric: true });
      if (member.kind === "writeonly") return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "writeOnlyObject" });
      if (hiddenWithBehavior(context.table, branch.ref)) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "hiddenLive" });
      const mirror = nested(context, branch.ref, branch.kind === "object" || branch.kind === "objects" ? (branch.domEvent ? EVENT_MEMBERS : null) : ELEMENT_MEMBERS);
      if (mirror === null) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "twin" });
      return door(context, { kind: branch.kind === "object" || branch.kind === "element" ? "LiveObject" : "LiveObjects", ...fields, mirror, nullable });
    }
    case "weak":
      return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "untyped" });
    case "promise":
      return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "promise" });
    case "self":
      return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "self" });
    case "function":
    case "template":
    case "other":
      return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "holds", branch });
  }
}

function form(context: Context, member: TableMember, owner: ClassEntry, branch: Branch, cs: string, doc: string, kind: Access, access: Access, nullable: boolean, writesNull: boolean): readonly Door[] {
  const record = (branch.kind === "object" || branch.kind === "objects") && member.kind !== "readonly" ? recordOf(context, branch.ref) : null;
  if (record === null) return single(context, member, owner, branch, cs, doc, kind, access, nullable);
  const type = branch.kind === "objects" ? named("IReadOnlyList", [record]) : record;
  return door(context, { kind: "WriteOnly", owner: owner.name, js: member.name, cs, doc, optional: member.optional, type: orNull(type, writesNull), rowGeneric: mentions(record, "TRow") });
}

export function declare(context: Context, member: TableMember, owner: ClassEntry): readonly Door[] {
  const { table, config, probe, root } = context;
  const documented = documentedOf(table, member.id);
  const skipped = (reason: "hidden" | "deprecated" | "plumbing" | "notIdentifier" | "shared" | "promise" | "untypedFunction" | "noValue"): readonly Door[] =>
    skip(context, { kind: "skip", owner: owner.name, js: member.name, reason });
  if (documented.hidden) return skipped("hidden");
  if (documented.deprecated) return skipped("deprecated");
  if (owner === root && PLUMBING.has(member.name)) return skipped("plumbing");
  if (!identifier(member.name)) return skipped("notIdentifier");
  const cs = csName(member.name, owner.name);
  const doc = summary(documented.text, "Mirrors EJ2's " + member.name + ".");
  if (member.kind === "method") return method(context, member, owner, cs, doc);
  const value = shape(table, holdsOf(table, member.id, member.kind === "writeonly" ? "write" : "read"), context.rootId);
  if (sharedOnly(value.parts)) return skipped("shared");
  if (table.promised.has(member.id)) return skipped("promise");
  if (value.parts.some((p) => p.kind === "function")) return callable(context, member, owner, cs, doc);
  if (untypedFunction(value.parts, member.name)) return skipped("untypedFunction");
  if (isTemplate(value.parts, member.name)) return template(context, member, owner, cs, doc);
  if ((config.files ?? []).includes(member.name)) {
    const fileTyped = (part: Part): boolean => (part.kind === "other" && FILE_TYPES.includes(part.text)) || (part.kind === "object" && FILE_TYPES.includes(table.types.get(part.ref)?.name ?? ""));
    if (!value.parts.some(fileTyped)) throw new Error(owner.name + "." + member.name + " is no Blob or File EJ2 declares; remove it from files");
    const seenFile = (probe.members.get(owner.module + "|" + owner.mirror) ?? []).find((other) => other.name === member.name);
    return door(context, { kind: "LiveObject", owner: owner.name, js: member.name, cs, doc, mirror: BROWSER_FILE, optional: member.optional, nullable: value.parts.some((part) => !fileTyped(part)) || member.readsNull || seenFile?.readsNull === true });
  }
  const declaredKind: Access = member.kind === "readonly" ? "ReadOnly" : member.kind === "writeonly" ? "WriteOnly" : "Property";
  const heldNull = member.readsNull || table.defaultNull.has(member.id);
  if (owner === root && context.valueTyped.has(member.name)) {
    context.valueTyped.delete(member.name);
    return door(context, { kind: declaredKind, owner: owner.name, js: member.name, cs, doc, type: named("TValue", [], heldNull), rowGeneric: false, optional: member.optional });
  }
  const input = config.input ?? null;
  if (input !== null && owner === root && member.name === input.value && config.generic === "TValue") {
    return door(context, { kind: "Property", owner: owner.name, js: member.name, cs, doc, type: named("TValue", [], heldNull), rowGeneric: false, optional: member.optional });
  }
  const branched = branches(context, widened(table, value.parts, documented.typeText, namedOf(table, member.id)), member.name, { alias: alias(documented.typeText), owner: owner.bare });
  const found: readonly Branch[] =
    branched.length > 1 && branched.every((branch) => branch.kind === "element")
      ? [{ kind: "element", ref: typeId(table, "lib.dom", "HTMLElement") }]
      : branched.length > 1 && branched.every((branch) => branch.kind === "object" && branch.domEvent)
        ? [{ kind: "object", ref: typeId(table, "lib.dom", "Event"), domEvent: true }]
        : branched;
  const seen = (probe.members.get(owner.module + "|" + owner.mirror) ?? []).find((other) => other.name === member.name);
  const confirmsUnion = found.length > 1 && seen?.observed.startsWith("mixed:") === true;
  const rowOrRows = ROWS.has(member.name) && found.length === 2 && found.some((branch) => branch.kind === "row") && found.some((branch) => branch.kind === "rows");
  const pair = twoForms(found);
  const inputUnion = owner === root && input?.value === member.name && found.length > 1 && found.every((branch) => branch.kind === "value");
  const declaredRow = found.length > 0 && found.every((branch) => branch.kind === "row" || branch.kind === "rows") && (value.parts.some((p) => p.kind === "object") || seen?.observed === "mixed:object|row");
  const [declared] = found;
  const scalarSeenLive = found.length === 1 && declared?.kind === "value" && declared.type.kind === "named" && declared.type.args.length === 0 && (seen?.observed === "object" || seen?.observed === "element");
  const seenDecides =
    seen !== undefined &&
    !declaredRow &&
    (owner !== root || inputUnion) &&
    !rowOrRows &&
    pair === null &&
    (["row", "rows", "value"].includes(seen.observed) || scalarSeenLive || (found.length !== 1 && !confirmsUnion) || found.every((branch) => branch.kind === "weak" || branch.kind === "row" || branch.kind === "rows"));
  if (seenDecides) return declareSeen(context, { ...seen, readsNull: seen.readsNull || heldNull, optional: member.optional, refusesNull: !member.writesNull }, owner);
  const takesNull = owner === root && probe.takesNull.has(config.root.module + "|" + config.root.name + "|" + member.name);
  const nullable = heldNull || takesNull || seen?.readsNull === true;
  const liveNullable = (branch: Branch): boolean => nullable || (seen?.optional === true && ["object", "objects", "element", "elements"].includes(branch.kind));
  const access: Access = nullable && !member.writesNull && !takesNull && declaredKind === "Property" ? "ReadOnly" : declaredKind;
  const rowList = named("IReadOnlyList", [named("TRow")]);
  const plain = { owner: owner.name, js: member.name, doc, optional: member.optional };
  if (rowOrRows) {
    return [
      ...door(context, { kind: access, ...plain, cs, type: named("TRow", [], nullable), rowGeneric: true }),
      ...door(context, { kind: declaredKind, ...plain, cs: cs + "Rows", type: rowList, rowGeneric: true }),
    ];
  }
  if (ROWS.has(member.name) && (value.parts.some((p) => p.items && p.kind === "weak") || found.some((branch) => branch.kind === "rows"))) {
    const records = found.flatMap((branch) => {
      if (branch.kind !== "object") return [];
      const record = recordOf(context, branch.ref);
      const type = table.types.get(branch.ref);
      if (record === null || type === undefined) return [];
      const bare = type.name.startsWith("I") && type.name.length > 1 && upper.includes(type.name.charAt(1)) ? type.name.slice(1) : type.name;
      return [{ cs: cs + bare, type: record }];
    });
    return [
      ...door(context, { kind: access, ...plain, cs, type: orNull(rowList, nullable), rowGeneric: true }),
      ...records.flatMap((record) => door(context, { kind: "WriteOnly", ...plain, cs: record.cs, type: record.type, rowGeneric: true })),
    ];
  }
  const scalars = found.flatMap((branch) => (branch.kind === "value" ? [branch.type] : []));
  if (found.length > 1 && member.kind !== "readonly" && scalars.length === found.length && scalars.some((type) => sameType(type, stringType))) {
    return scalars.flatMap((type) => {
      const suffix = scalarSuffix.get(scalarName(type));
      if (suffix === undefined) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "unwrittenBranch", branch: { kind: "value", type } });
      return door(context, { kind: "WriteOnly", ...plain, cs: cs + suffix, type: orNull(type, takesNull), rowGeneric: false });
    });
  }
  if (pair !== null) {
    const second = cs + pair.suffix;
    if (owner === root && context.classNames.has(second)) throw refusal("doorClassShareName", member.name, second);
    if (owner === root) context.taken.add(second);
    const writesNull = takesNull || member.writesNull;
    const observed = new Set([...(seen === undefined ? [] : [seen.observed]), ...(context.observedAt.get(owner.key)?.get(member.name) ?? [])]);
    const [kind] = observed;
    const matched = [pair.first, pair.second].filter((branch) => observedForm(branch) === kind);
    const read = observed.size === 1 && matched.length === 1 ? matched[0] : undefined;
    const written = (branch: Branch, name: string): readonly Door[] =>
      read === undefined || kind === undefined || branch === read ? form(context, member, owner, branch, name, doc, declaredKind, access, liveNullable(branch), writesNull) : unread(context, member, owner, branch, name, doc, writesNull, kind);
    return [...written(pair.first, cs), ...written(pair.second, second)];
  }
  const [only] = found;
  if (found.length !== 1 || only === undefined) {
    return found.length === 0 ? skipped("noValue") : skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "union", branches: found });
  }
  return single(context, member, owner, only, cs, doc, declaredKind, access, liveNullable(only));
}
