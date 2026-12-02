import { membersOf } from "./table.mjs";
import { EVENT_MEMBERS, ROWS, SHARED, integer } from "./rules.mjs";

const DOM = /^(HTML[A-Za-z]*Element|Element|SVGElement|Node|EventTarget|ShadowRoot|DocumentFragment)$/;
const DOMEVENT = /^(Event|[A-Za-z]+Event|Touch[A-Za-z]*|DataTransfer)$/;

export function part(model, hold, rootId) {
  switch (hold.kind) {
    case "null": case "undefined": return null;
    case "self": return { s: "self" };
    case "function": return { s: "function", ref: hold.ref };
    case "other": {
      const text = hold.text;
      if (text === "void") return null;
      if (text === "string" || text === "number" || text === "boolean") return { s: "scalar", t: text };
      if (/^".*"$/.test(text) || /^'.*'$/.test(text)) return { s: "literal", t: text.slice(1, -1) };
      if (/^-?[0-9]/.test(text)) return { s: "scalar", t: "number" };
      if (text === "true" || text === "false") return { s: "scalar", t: "boolean" };
      if (["any", "unknown", "Object", "object", "{}"].includes(text) || /^\{ \[key: string\]: (Object|any|unknown); \}$/.test(text)) return { s: "weak" };
      if (/^\{ \[key: string\]: (Object|any|unknown); \}\[\]$/.test(text)) return { s: "weak", items: true };
      const listed = /^([A-Za-z]+)\[\]$/.exec(text);
      if (listed && listed[1] === "Date") return { s: "scalar", t: "Date", items: true };
      const named = listed ? namedType(model, listed[1], ["interface", "class", "alias"]) : undefined;
      if (named !== undefined) { const inner = part(model, { kind: "object", ref: named, text: "" }, rootId); return inner && { ...inner, items: true }; }
      const enumMember = /^([A-Za-z]+)\.[A-Za-z]+$/.exec(text);
      const enumType = enumMember ? namedType(model, enumMember[1], ["enum"]) : undefined;
      if (enumType !== undefined) return { s: "enum", ref: enumType };
      return { s: "other", t: text };
    }
    case "object": case "items": {
      const items = hold.kind === "items";
      if (!hold.ref) { const inner = part(model, { kind: "other", text: hold.text }, rootId); return inner && { ...inner, items }; }
      if (hold.ref === rootId) return { s: "self", items };
      const type = model.types.get(hold.ref);
      const name = (type?.name ?? "").replace(/#[0-9]+$/, "");
      const library = (type?.module ?? "").startsWith("lib.");
      if (library && name === "Date") return { s: "scalar", t: "Date", items };
      if (library && (name === "Promise" || name === "PromiseLike")) return { s: "promise", items };
      if (library && (name === "Object" || name === "{}")) return { s: "weak", items };
      if (library && name === "Function") return { s: "template", items };
      if (library && DOM.test(name)) return { s: "element", ref: hold.ref, items };
      if (library && DOMEVENT.test(name)) return { s: "domevent", ref: hold.ref, items };
      if (library) return { s: "other", t: name, items };
      if (name === "{}") return (model.members.get(hold.ref) ?? []).every((member) => member.name === "[index]") ? { s: "weak", items } : { s: "other", t: "an object type EJ2 does not name, which the vendor contract cannot hold", items };
      if (SHARED.has(type?.module + "|" + name)) return { s: "shared", items };
      if (type?.kind === "enum") return { s: "enum", ref: hold.ref, items };
      if (isElement(model, hold.ref)) return { s: "element", ref: hold.ref, items };
      if (type?.kind === "listed") return { s: "other", t: type.text, items };
      return { s: "object", ref: hold.ref, items };
    }
  }
  return { s: "other", t: hold.kind };
}

function namedType(model, name, kinds) {
  const ids = [...model.types.entries()].filter(([, type]) => kinds.includes(type.kind) && type.name.replace(/#[0-9]+$/, "") === name && !type.module.startsWith("lib.")).map(([id]) => id);
  return ids.length === 1 ? ids[0] : undefined;
}

export function isElement(model, ref) {
  const names = new Set(membersOf(model, ref).map((member) => member.name));
  return names.has("tagName") && names.has("getAttribute");
}

export function shape(model, holds, rootId) {
  const parts = holds.map((hold) => part(model, hold, rootId)).filter((value) => value !== null);
  return { nullable: holds.some((hold) => hold.kind === "null" || hold.kind === "undefined"), parts };
}

export function branches(context, parts, name, naming) {
  const found = [];
  const add = (branch) => { if (!found.some((other) => other.cs === branch.cs && other.kind === branch.kind)) found.push(branch); };
  const literals = parts.filter((p) => p.s === "literal" && !p.items);
  const strings = parts.some((p) => p.s === "scalar" && p.t === "string" && !p.items);
  if (literals.length > 1 && !strings) add({ kind: "value", cs: context.enumOf(name, literals.map((p) => p.t), naming) });
  else if (literals.length > 0) add({ kind: "value", cs: "string" });
  const listedLiterals = parts.filter((p) => p.s === "literal" && p.items);
  if (listedLiterals.length > 1 && !parts.some((p) => p.s === "scalar" && p.t === "string" && p.items)) add({ kind: "values", cs: "IReadOnlyList<" + context.enumOf(name, listedLiterals.map((p) => p.t), naming) + ">" });
  else if (listedLiterals.length > 0) add({ kind: "values", cs: "IReadOnlyList<string>" });
  for (const p of parts) {
    const list = (cs) => p.items ? "IReadOnlyList<" + cs + ">" : cs;
    switch (p.s) {
      case "literal": case "shared": break;
      case "scalar": add({ kind: p.items ? "values" : "value", cs: list(p.t === "string" ? "string" : p.t === "boolean" ? "bool" : p.t === "Date" ? "DateTime" : integer(name) ? "int" : "double") }); break;
      case "enum": add({ kind: p.items ? "values" : "value", cs: list(context.enumOfType(p.ref)) }); break;
      case "object": add({ kind: p.items ? "objects" : "object", ref: p.ref, cs: p.ref }); break;
      case "element": add({ kind: p.items ? "elements" : "element", ref: p.ref, cs: p.ref }); break;
      case "domevent": add({ kind: p.items ? "objects" : "object", ref: p.ref, cs: p.ref, dom: EVENT_MEMBERS }); break;
      case "weak": if (ROWS.has(name)) { const rows = p.items || name === "records" || name === "dataSource"; add({ kind: rows ? "rows" : "row", cs: rows ? "IReadOnlyList<TRow>" : "TRow" }); } else add({ kind: "weak", cs: "" }); break;
      default: add({ kind: p.s, cs: p.t ?? "" });
    }
  }
  return found;
}

export const isTemplate = (parts, name) => parts.some((p) => p.s === "template") && (/Template$/.test(name) || parts.some((p) => p.s === "scalar" && p.t === "string"));
export const untypedFunction = (parts, name) => parts.some((p) => p.s === "template") && !isTemplate(parts, name);
export const modulePascal = (module) => (module.split(/[/.]/).pop() ?? "").replace(/^ej2-/, "").split("-").map((word) => word.charAt(0).toUpperCase() + word.slice(1)).join("");
export const usableValue = (branch) => ["value", "values", "row", "rows", "object", "element"].includes(branch.kind);
export const sharedOnly = (parts) => parts.length > 0 && parts.every((p) => p.s === "shared");
