import { COMPONENT } from "./ej2.ts";
import { refusal } from "./reasons.ts";

interface TableType {
  readonly id: string;
  readonly module: string;
  readonly name: string;
  readonly bare: string;
  readonly kind: string;
  readonly text: string;
}

export interface TableMember {
  readonly id: string;
  readonly owner: string;
  readonly name: string;
  readonly kind: string;
  readonly optional: boolean;
  readonly readsNull: boolean;
  readonly writesNull: boolean;
  readonly callable: boolean;
}

export interface TableHold {
  readonly kind: string;
  readonly ref: string;
  readonly text: string;
}

interface TableSignature {
  readonly id: string;
  readonly ordinal: number;
  readonly mode: string;
  readonly readsNull: boolean;
}

interface ParameterRow {
  readonly id: string;
  readonly position: number;
  readonly optional: boolean;
  readonly rest: boolean;
}

export interface TableParameter extends ParameterRow {
  readonly name: string;
  readonly typeText: string;
}

interface Documented {
  readonly text: string;
  readonly hidden: boolean;
  readonly deprecated: boolean;
  readonly typeText: string;
}

interface EnumValue {
  readonly name: string;
  readonly value: string;
}

export interface ContractTable {
  readonly types: ReadonlyMap<string, TableType>;
  readonly names: ReadonlyMap<string, readonly string[]>;
  readonly namespaces: ReadonlyMap<string, string>;
  readonly bases: ReadonlyMap<string, readonly string[]>;
  readonly members: ReadonlyMap<string, readonly TableMember[]>;
  readonly privates: ReadonlyMap<string, readonly string[]>;
  readonly holds: ReadonlyMap<string, readonly TableHold[]>;
  readonly signatures: ReadonlyMap<string, readonly TableSignature[]>;
  readonly parameters: ReadonlyMap<string, readonly ParameterRow[]>;
  readonly parameterNames: ReadonlyMap<string, { readonly name: string; readonly typeText: string }>;
  readonly documented: ReadonlyMap<string, Documented>;
  readonly named: ReadonlyMap<string, readonly string[]>;
  readonly enums: ReadonlyMap<string, readonly EnumValue[]>;
  readonly promised: ReadonlySet<string>;
  readonly defaultNull: ReadonlySet<string>;
}

const digits = "0123456789";
const vendorPrefix = "@syncfusion/ej2-";

function unescaped(text: string): string {
  let result = "";
  let escaping = false;
  for (const character of text) {
    if (escaping) {
      escaping = false;
      if (character === "\n" || character === "\r" || character === " " || character === " ") result += "\\" + character;
      else result += character === "t" ? "\t" : character === "n" ? "\n" : character === "r" ? "\r" : character;
    } else if (character === "\\") escaping = true;
    else result += character;
  }
  return escaping ? result + "\\" : result;
}

function bareName(name: string): string {
  const at = name.lastIndexOf("#");
  const suffix = name.slice(at + 1);
  return at >= 0 && suffix.length > 0 && Array.from(suffix).every((character) => digits.includes(character)) ? name.slice(0, at) : name;
}

function pushed<Value>(map: Map<string, Value[]>, key: string, value: Value): void {
  const list = map.get(key) ?? [];
  list.push(value);
  map.set(key, list);
}

export function parseTable(text: string): ContractTable {
  const types = new Map<string, TableType>();
  const names = new Map<string, string[]>();
  const namespaces = new Map<string, string>();
  const bases = new Map<string, string[]>();
  const members = new Map<string, TableMember[]>();
  const privates = new Map<string, string[]>();
  const holds = new Map<string, TableHold[]>();
  const signatures = new Map<string, TableSignature[]>();
  const parameters = new Map<string, ParameterRow[]>();
  const parameterNames = new Map<string, { readonly name: string; readonly typeText: string }>();
  const documented = new Map<string, Documented>();
  const named = new Map<string, string[]>();
  const enums = new Map<string, EnumValue[]>();
  const promised = new Set<string>();
  const defaultNull = new Set<string>();
  for (const line of text.split("\n")) {
    const [kind = "", c1 = "", c2 = "", c3 = "", c4 = "", c5 = "", c6 = "", c7 = "", c8 = ""] = line.split("\t").map(unescaped);
    switch (kind) {
      case "type":
        types.set(c1, { id: c1, module: c2, name: c3, bare: bareName(c3), kind: c4, text: c5 });
        pushed(names, c2 + "|" + c3, c1);
        namespaces.set(c2.startsWith(vendorPrefix) ? c2.slice(vendorPrefix.length).split("-").join("") : c2, c2);
        break;
      case "base": {
        const list = bases.get(c1) ?? [];
        list[Number(c2)] = c3;
        bases.set(c1, list);
        break;
      }
      case "member":
        pushed(members, c2, { id: c1, owner: c2, name: c3, kind: c4, optional: c5 === "true", readsNull: c6 === "true", writesNull: c7 === "true", callable: c8 === "true" });
        break;
      case "private":
        pushed(privates, c2, c3);
        break;
      case "holds":
        pushed(holds, c3 + "|" + c4, { kind: c6, ref: c7, text: c8 });
        break;
      case "signature":
        pushed(signatures, c3, { id: c1, ordinal: Number(c4), mode: c5, readsNull: c6 === "true" });
        break;
      case "parameter":
        pushed(parameters, c2, { id: c1, position: Number(c3), optional: c4 === "true", rest: c5 === "true" });
        break;
      case "parameter-name":
        parameterNames.set(c1, { name: c2, typeText: c3 });
        break;
      case "documented":
        documented.set(c1, { text: c2, hidden: c3 === "true", deprecated: c4 === "true", typeText: c5 });
        break;
      case "names":
        pushed(named, c1, c3);
        break;
      case "enum-member":
        pushed(enums, c1, { name: c2, value: c3 });
        break;
      case "holds-promise":
        promised.add(c1);
        break;
      case "default-null":
        if (c5 === "true" || c6 === "true") defaultNull.add(c1);
        break;
    }
  }
  const ordered = new Map([...bases].map(([id, list]) => [id, list.filter((base) => base.length > 0)]));
  return { types, names, namespaces, bases: ordered, members, privates, holds, signatures, parameters, parameterNames, documented, named, enums, promised, defaultNull };
}

export function typeId(table: ContractTable, module: string, name: string): string {
  const ids = table.names.get(module + "|" + name) ?? [];
  const [only] = ids;
  if (ids.length === 0 && ![...table.types.values()].some((type) => type.module === module)) throw refusal("moduleUncontracted", module, name);
  if (ids.length !== 1 || only === undefined) throw refusal("typeCount", module, name, ids.length);
  return only;
}

export function pathType(table: ContractTable, module: string, path: readonly string[]): string | undefined {
  const [first, ...rest] = path;
  const ids = first === undefined ? [] : (table.names.get(module + "|" + first) ?? []);
  const [only] = ids;
  if (ids.length !== 1 || only === undefined) return undefined;
  return walkedPath(table, only, rest);
}

export function walkedPath(table: ContractTable, start: string, path: readonly string[]): string | undefined {
  return path.reduce((id: string | undefined, property) => {
    if (id === undefined) return undefined;
    const refs = membersOf(table, id)
      .filter((member) => member.name === property && !documentedOf(table, member.id).hidden)
      .flatMap((member) => holdsOf(table, member.id, "read").flatMap((hold) => (hold.kind === "object" && hold.ref !== "" ? [hold.ref] : [])));
    const [ref] = refs;
    return refs.length === 1 ? ref : undefined;
  }, start);
}

export function chainTypes(table: ContractTable, chained: string): readonly string[] {
  const [namespace = "", exported = "", ...path] = chained.split(".");
  const module = table.namespaces.get(namespace);
  if (module === undefined) return [];
  const classes = (table.names.get(module + "|" + exported) ?? []).filter((id) => table.types.get(id)?.kind === "class");
  return path.reduce(
    (types: readonly string[], property) =>
      types.flatMap((id) =>
        membersOf(table, id)
          .filter((member) => member.name === property && !documentedOf(table, member.id).hidden)
          .flatMap((member) => holdsOf(table, member.id, "read").flatMap((hold) => ((hold.kind === "object" || hold.kind === "items") && hold.ref !== "" ? [hold.ref] : []))),
      ),
    classes,
  );
}

interface Walked {
  readonly name: string;
  readonly member: TableMember | null;
}

function walked(table: ContractTable, id: string, seen: Set<string>): readonly Walked[] {
  if (seen.has(id)) return [];
  seen.add(id);
  const own: readonly Walked[] = [...(table.members.get(id) ?? []).map((member) => ({ name: member.name, member })), ...(table.privates.get(id) ?? []).map((name) => ({ name, member: null }))];
  const names = new Set(own.map((entry) => entry.name));
  const all = [...own];
  for (const base of table.bases.get(id) ?? []) {
    for (const entry of walked(table, base, seen)) {
      if (!names.has(entry.name)) {
        names.add(entry.name);
        all.push(entry);
      }
    }
  }
  return all;
}

export function membersOf(table: ContractTable, id: string): readonly TableMember[] {
  return walked(table, id, new Set())
    .flatMap((entry) => (entry.member === null ? [] : [entry.member]))
    .toSorted((left, right) => (left.name < right.name ? -1 : left.name > right.name ? 1 : 0));
}

export function privatesOf(table: ContractTable, id: string): readonly string[] {
  return walked(table, id, new Set())
    .flatMap((entry) => (entry.member === null ? [entry.name] : []))
    .toSorted((left, right) => (left < right ? -1 : left > right ? 1 : 0));
}

export function parametersOf(table: ContractTable, signatureId: string): readonly TableParameter[] {
  return (table.parameters.get(signatureId) ?? [])
    .toSorted((left, right) => left.position - right.position)
    .map((parameter) => ({ ...parameter, name: "", typeText: "", ...table.parameterNames.get(parameter.id) }));
}

export function signaturesOf(table: ContractTable, memberId: string): readonly TableSignature[] {
  return (table.signatures.get(memberId) ?? []).toSorted((left, right) => left.ordinal - right.ordinal);
}

export function holdsOf(table: ContractTable, ownerId: string, slot: string): readonly TableHold[] {
  return table.holds.get(ownerId + "|" + slot) ?? [];
}

export function namedOf(table: ContractTable, id: string): readonly string[] {
  return table.named.get(id) ?? [];
}

export function documentedOf(table: ContractTable, id: string): Documented {
  return table.documented.get(id) ?? { text: "", hidden: false, deprecated: false, typeText: "" };
}

export function extendsComponent(table: ContractTable, id: string, seen = new Set<string>()): boolean {
  const type = table.types.get(id);
  if (type !== undefined && type.module + "|" + type.bare === COMPONENT) return true;
  if (seen.has(id)) return false;
  seen.add(id);
  return (table.bases.get(id) ?? []).some((base) => extendsComponent(table, base, seen));
}

export function declaredTwice(table: ContractTable, ref: string): boolean {
  const type = table.types.get(ref);
  return type !== undefined && (table.names.get(type.module + "|" + type.name) ?? []).length > 1;
}

export function hiddenWithBehavior(table: ContractTable, ref: string): boolean {
  return (
    documentedOf(table, ref).hidden &&
    membersOf(table, ref).some((member) => {
      const documented = documentedOf(table, member.id);
      return !documented.hidden && !documented.deprecated && (member.kind === "method" || member.callable);
    })
  );
}
