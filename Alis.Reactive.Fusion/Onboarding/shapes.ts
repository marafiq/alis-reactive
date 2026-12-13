import type { Context } from "./context.ts";
import { FIELD_MODELS, INTEGERS, ROWS, SHARED } from "./ej2.ts";
import { enumOf, enumOfType, type Naming } from "./enums.ts";
import { named, sameType, type Branch, type CsType } from "./ir.ts";
import { documentedOf, holdsOf, membersOf, namedOf, parametersOf, signaturesOf, type ContractTable, type TableHold } from "./table.ts";

export type Part =
  | { readonly kind: "self" | "weak" | "promise" | "template" | "shared"; readonly items: boolean }
  | { readonly kind: "function" | "enum" | "element" | "domevent" | "object"; readonly ref: string; readonly items: boolean }
  | { readonly kind: "scalar"; readonly text: "string" | "number" | "boolean" | "Date"; readonly items: boolean }
  | { readonly kind: "map"; readonly text: "string" | "number" | "boolean"; readonly items: boolean }
  | { readonly kind: "literal" | "other"; readonly text: string; readonly items: boolean };

const letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
const upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
const digits = "0123456789";
const domTypes: ReadonlySet<string> = new Set(["Element", "SVGElement", "Node", "EventTarget", "ShadowRoot", "DocumentFragment"]);
const weakTexts: ReadonlySet<string> = new Set(["any", "unknown", "Object", "object", "{}", "{ [key: string]: Object; }", "{ [key: string]: any; }", "{ [key: string]: unknown; }"]);
const widening: ReadonlySet<string> = new Set(["string", "null", "undefined"]);
const weakLists: ReadonlySet<string> = new Set(["{ [key: string]: Object; }[]", "{ [key: string]: any; }[]", "{ [key: string]: unknown; }[]"]);
const integerWords = ["Index", "Indexes", "Count"];
const listEnding = "[]";
const templateEnding = "Template";

function lettersOnly(text: string): boolean {
  return text.length > 0 && Array.from(text).every((character) => letters.includes(character));
}

function isDom(name: string): boolean {
  const html = name.startsWith("HTML") && name.endsWith("Element") && name.length >= "HTMLElement".length && Array.from(name.slice(4, -7)).every((character) => letters.includes(character));
  return html || domTypes.has(name);
}

function isDomEvent(name: string): boolean {
  return name === "DataTransfer" || (lettersOnly(name) && (name.endsWith("Event") || name.startsWith("Touch")));
}

function quoted(text: string): boolean {
  const first = text.charAt(0);
  return text.length >= 2 && (first === "\"" || first === "'") && text.endsWith(first);
}

function numberText(text: string): boolean {
  const first = text.charAt(text.startsWith("-") ? 1 : 0);
  return first.length === 1 && digits.includes(first);
}

function namedType(table: ContractTable, name: string, kinds: readonly string[]): string | undefined {
  const ids = [...table.types.values()].filter((type) => kinds.includes(type.kind) && type.bare === name && !type.module.startsWith("lib.")).map((type) => type.id);
  const [only] = ids;
  return ids.length === 1 ? only : undefined;
}

function isElement(table: ContractTable, ref: string): boolean {
  const names = new Set(membersOf(table, ref).map((member) => member.name));
  return names.has("tagName") && names.has("getAttribute");
}

function listed(part: Part | null, items: boolean): Part | null {
  return part === null ? null : { ...part, items };
}

function written(table: ContractTable, text: string, rootId: string, declaredBy: string): Part | null {
  if (text === "void") return null;
  if (text === "string" || text === "number" || text === "boolean") return { kind: "scalar", text, items: false };
  if (quoted(text)) return { kind: "literal", text: text.slice(1, -1), items: false };
  if (numberText(text)) return { kind: "scalar", text: "number", items: false };
  if (text === "true" || text === "false") return { kind: "scalar", text: "boolean", items: false };
  if (weakTexts.has(text)) return { kind: "weak", items: false };
  if (weakLists.has(text)) return { kind: "weak", items: true };
  const item = text.endsWith(listEnding) ? text.slice(0, -listEnding.length) : "";
  const isList = lettersOnly(item);
  if (isList && item === "Date") return { kind: "scalar", text: "Date", items: true };
  const listedType = isList ? namedType(table, item, ["interface", "class", "alias"]) : undefined;
  if (listedType !== undefined) return listed(part(table, { kind: "object", ref: listedType, text: "" }, rootId), true);
  const [enumName = "", memberName = "", ...rest] = text.split(".");
  const enumType = rest.length === 0 && lettersOnly(enumName) && lettersOnly(memberName) && table.types.get(declaredBy)?.kind === "enum" ? declaredBy : undefined;
  if (enumType !== undefined) return { kind: "enum", ref: enumType, items: false };
  return { kind: "other", text, items: false };
}

function declared(table: ContractTable, hold: TableHold, rootId: string): Part | null {
  const items = hold.kind === "items";
  if (hold.ref.length === 0 || hold.text.length > 0) {
    const inner = written(table, hold.text, rootId, hold.ref);
    return items && inner?.items === true ? { kind: "other", text: hold.text + listEnding, items: false } : listed(inner, items);
  }
  if (hold.ref === rootId) return { kind: "self", items };
  const type = table.types.get(hold.ref);
  const name = type?.bare ?? "";
  const module = type?.module ?? "";
  if (module.startsWith("lib.")) {
    if (name === "Date") return { kind: "scalar", text: "Date", items };
    if (name === "Promise" || name === "PromiseLike") return { kind: "promise", items };
    if (name === "Object" || name === "{}" || name === "Record") return { kind: "weak", items };
    if (name === "Function") return { kind: "template", items };
    if (isDom(name)) return { kind: "element", ref: hold.ref, items };
    if (isDomEvent(name)) return { kind: "domevent", ref: hold.ref, items };
    return { kind: "other", text: name, items };
  }
  if (name === "{}") {
    const indexed = table.members.get(hold.ref) ?? [];
    if (!indexed.every((member) => member.name === "[index]")) return { kind: "other", text: "an object type EJ2 does not name, which the vendor contract cannot hold", items };
    const values = indexed.flatMap((member) => holdsOf(table, member.id, "read")).map((value) => part(table, value, rootId));
    const [value] = values;
    return values.length === 1 && value?.kind === "scalar" && value.text !== "Date" && !value.items ? { kind: "map", text: value.text, items } : { kind: "weak", items };
  }
  if (type !== undefined && SHARED.has(type.module + "|" + name)) return { kind: "shared", items };
  if (type?.kind === "enum") return { kind: "enum", ref: hold.ref, items };
  if (isElement(table, hold.ref)) return { kind: "element", ref: hold.ref, items };
  if (type?.kind === "listed") return { kind: "other", text: type.text, items };
  return { kind: "object", ref: hold.ref, items };
}

function untyped(holds: readonly TableHold[]): boolean {
  return holds.length > 0 && holds.every((hold) => hold.kind === "other" && weakTexts.has(hold.text));
}

function functionLike(table: ContractTable, ref: string): boolean {
  const signatures = signaturesOf(table, ref);
  return signatures.length > 0 && signatures.every((signature) => parametersOf(table, signature.id).every((parameter) => parameter.rest && untyped(holdsOf(table, parameter.id, "value"))) && untyped(holdsOf(table, signature.id, "returns")));
}

function part(table: ContractTable, hold: TableHold, rootId: string): Part | null {
  switch (hold.kind) {
    case "null":
    case "undefined":
      return null;
    case "self":
      return { kind: "self", items: false };
    case "function":
      return functionLike(table, hold.ref) ? { kind: "template", items: false } : { kind: "function", ref: hold.ref, items: false };
    case "other":
      return written(table, hold.text, rootId, hold.ref);
    case "object":
    case "items":
      return declared(table, hold, rootId);
  }
  return { kind: "other", text: hold.kind, items: false };
}

export function shape(table: ContractTable, holds: readonly TableHold[], rootId: string): { readonly nullable: boolean; readonly parts: readonly Part[] } {
  const parts = holds.map((hold) => part(table, hold, rootId)).filter((value) => value !== null);
  return { nullable: holds.some((hold) => hold.kind === "null" || hold.kind === "undefined"), parts };
}

export function integer(name: string): boolean {
  if (INTEGERS.has(name)) return true;
  return integerWords.some((word) => {
    for (let at = name.indexOf(word); at >= 0; at = name.indexOf(word, at + 1)) {
      const next = name.charAt(at + word.length);
      if (next.length === 0 || upper.includes(next)) return true;
    }
    return false;
  });
}

function sameBranch(left: Branch, right: Branch): boolean {
  switch (left.kind) {
    case "value":
    case "values":
    case "row":
    case "rows":
      return right.kind === left.kind && sameType(left.type, right.type);
    case "object":
    case "objects":
    case "element":
    case "elements":
      return right.kind === left.kind && left.ref === right.ref;
    case "other":
      return right.kind === "other" && left.text === right.text;
    case "weak":
    case "self":
    case "function":
    case "promise":
    case "template":
      return right.kind === left.kind;
  }
}

export function branches(context: Context, parts: readonly Part[], name: string, naming: Naming): readonly Branch[] {
  const found: Branch[] = [];
  const add = (branch: Branch): void => {
    if (!found.some((other) => sameBranch(other, branch))) found.push(branch);
  };
  const list = (type: CsType, items: boolean): CsType => (items ? named("IReadOnlyList", [type]) : type);
  const literals = parts.flatMap((p) => (p.kind === "literal" && !p.items ? [p.text] : []));
  const strings = parts.some((p) => p.kind === "scalar" && p.text === "string" && !p.items);
  if (literals.length > 1 && !strings) add({ kind: "value", type: enumOf(context, name, literals, naming) });
  else if (literals.length > 0) add({ kind: "value", type: named("string") });
  const listedLiterals = parts.flatMap((p) => (p.kind === "literal" && p.items ? [p.text] : []));
  if (listedLiterals.length > 1 && !parts.some((p) => p.kind === "scalar" && p.text === "string" && p.items)) add({ kind: "values", type: list(enumOf(context, name, listedLiterals, naming), true) });
  else if (listedLiterals.length > 0) add({ kind: "values", type: list(named("string"), true) });
  for (const p of parts) {
    switch (p.kind) {
      case "literal":
      case "shared":
        break;
      case "scalar": {
        const scalar = p.text === "string" ? "string" : p.text === "boolean" ? "bool" : p.text === "Date" ? "DateTime" : integer(name) ? "int" : "double";
        add({ kind: p.items ? "values" : "value", type: list(named(scalar), p.items) });
        break;
      }
      case "enum":
        add({ kind: p.items ? "values" : "value", type: list(enumOfType(context, p.ref), p.items) });
        break;
      case "object": {
        const type = context.table.types.get(p.ref);
        if (ROWS.has(name) && type !== undefined && FIELD_MODELS.has(type.module + "|" + type.bare)) add(p.items ? { kind: "rows", type: list(named("TRow"), true) } : { kind: "row", type: named("TRow") });
        else add({ kind: p.items ? "objects" : "object", ref: p.ref, domEvent: false });
        break;
      }
      case "map": {
        const scalar = p.text === "string" ? "string" : p.text === "boolean" ? "bool" : "double";
        add({ kind: p.items ? "values" : "value", type: list(named("IReadOnlyDictionary", [named("string"), named(scalar)]), p.items) });
        break;
      }
      case "element":
        add({ kind: p.items ? "elements" : "element", ref: p.ref });
        break;
      case "domevent":
        add({ kind: p.items ? "objects" : "object", ref: p.ref, domEvent: true });
        break;
      case "weak":
        if (ROWS.has(name)) {
          const rows = p.items || name === "records" || name === "dataSource";
          add(rows ? { kind: "rows", type: list(named("TRow"), true) } : { kind: "row", type: named("TRow") });
        } else add({ kind: "weak" });
        break;
      case "other":
        add({ kind: "other", text: p.text });
        break;
      case "self":
      case "function":
      case "promise":
      case "template":
        add({ kind: p.kind });
        break;
    }
  }
  return found;
}

export function widened(table: ContractTable, parts: readonly Part[], typeText: string, declared: readonly string[]): readonly Part[] {
  const [only] = parts;
  if (parts.length !== 1 || only?.kind !== "scalar" || only.text !== "string" || only.items) return parts;
  const joined = typeText.split("|").map((text) => text.trim());
  const named = joined.filter((text) => !widening.has(text));
  if (!joined.includes("string") || named.length === 0) return parts;
  if (named.length > 1 && named.every(quoted)) return named.map((text) => ({ kind: "literal", text: text.slice(1, -1), items: false }));
  const [name = ""] = named;
  if (named.length > 1 || !lettersOnly(name)) return parts;
  const union = declared.map((id) => table.types.get(id)).find((type) => type?.bare === name);
  if (union === undefined) return parts;
  if (union.kind === "enum") return [{ kind: "enum", ref: union.id, items: false }];
  const sets = new Set<string>();
  for (const type of table.types.values()) {
    if (type.module.startsWith("lib.")) continue;
    for (const member of membersOf(table, type.id)) {
      if (documentedOf(table, member.id).typeText !== name || !namedOf(table, member.id).includes(union.id)) continue;
      const held = holdsOf(table, member.id, "read").filter((hold) => hold.kind !== "null" && hold.kind !== "undefined");
      const literals = held.flatMap((hold) => (hold.kind === "other" && quoted(hold.text) ? [hold.text.slice(1, -1)] : []));
      if (literals.length > 1 && literals.length === held.length) sets.add(literals.toSorted().join("|"));
    }
  }
  const [values] = sets;
  return sets.size === 1 && values !== undefined ? values.split("|").map((text) => ({ kind: "literal", text, items: false })) : parts;
}

export function isTemplate(parts: readonly Part[], name: string): boolean {
  return parts.some((p) => p.kind === "template") && (name.endsWith(templateEnding) || parts.some((p) => p.kind === "scalar" && p.text === "string"));
}

export function untypedFunction(parts: readonly Part[], name: string): boolean {
  return parts.some((p) => p.kind === "template") && !isTemplate(parts, name);
}

export function sharedOnly(parts: readonly Part[]): boolean {
  return parts.length > 0 && parts.every((p) => p.kind === "shared");
}
