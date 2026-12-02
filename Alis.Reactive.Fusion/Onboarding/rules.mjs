export const PLUMBING = new Set(["addEventListener", "allowServerDataBinding", "appendTo", "created", "currentContext", "ej2StatePersistenceVersion", "ignoreCollectionWatch", "isAngular", "isReact", "isServerRendered", "isVue", "portals", "removeEventListener", "root", "serverDataBind"]);
export const ROWS = new Set(["addedRecords", "changedRecords", "data", "dataSource", "deletedRecords", "item", "itemData", "items", "previousRowData", "record", "records", "result", "rowData"]);
export const FIELDS = new Set(["columnName", "field", "fieldName", "fieldNames", "fieldname", "fromFName", "keys", "toFName"]);
export const INTEGERS = new Set(["activeStep", "count", "currentPage", "day", "hour", "index", "length", "minute", "month", "page", "pageNo", "pageSize", "second", "skip", "take", "year"]);
export const SHARED = new Set(["@syncfusion/ej2-data|DataManager"]);
export const CONSTRUCT = { "@syncfusion/ej2-data|Query": { global: "data.Query", samples: { where: ["a", "equal", 1] } } };
export const HIDDEN_LIVE = "a live object of a type EJ2 marks @hidden";
export const SHARED_REASON = "EJ2's DataManager, which the owner left out of 1.0 on 2026-12-01: the framework's HTTP feeds a component";
export const TEMPLATE_ARGUMENTS = ["data", "component", "propName"];
export const ELEMENT_MEMBERS = ["blur", "className", "click", "clientHeight", "clientWidth", "focus", "getAttribute", "hasAttribute", "id", "innerText", "offsetHeight", "offsetLeft", "offsetTop", "offsetWidth", "scrollHeight", "scrollLeft", "scrollTop", "scrollWidth", "tagName", "textContent", "title"];
export const TWIN = "a type EJ2 declares twice under one name in one module, which the vendor contract cannot tell apart";
export const EVENT_MEMBERS = ["altKey", "button", "clientX", "clientY", "code", "ctrlKey", "isTrusted", "key", "metaKey", "pageX", "pageY", "preventDefault", "shiftKey", "stopPropagation", "type"];
export const KEYWORDS = new Set(["abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock", "long", "namespace", "new", "null", "object", "operator", "out", "override", "params", "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual", "void", "volatile", "while"]);
export const RESERVED = new Set(["AbortSignal", "Argument", "Bound", "CallAwaited", "CallItself", "DataIterator", "DeclaredName", "Equals", "Event", "Fixed", "FusionVendor", "GetHashCode", "GetType", "Kept", "Listening", "LiveIterator", "LiveObject", "LiveObjects", "Method", "MethodAsync", "MethodAt", "Property", "Reach", "Reaching", "ReadOnly", "ResultAwaited", "ReturnedObject", "ReturnedObjects", "ToString", "Vendor", "WriteOnly", "WriteTarget", "Input"]);

export const pascal = (name) => name.charAt(0).toUpperCase() + name.slice(1);
export function camel(name) {
  const characters = [...name];
  for (let index = 0; index < characters.length; index++) {
    const upper = characters[index] !== characters[index].toLowerCase();
    if (index === 1 && !upper) break;
    const next = characters[index + 1];
    if (index > 0 && next !== undefined && next === next.toLowerCase() && next !== next.toUpperCase()) break;
    characters[index] = characters[index].toLowerCase();
  }
  return characters.join("");
}
export const identifier = (name) => /^[A-Za-z][A-Za-z0-9]*$/.test(name);
export const parameter = (name) => KEYWORDS.has(name) ? "@" + name : name;
export const integer = (name) => INTEGERS.has(name) || /(Index|Indexes|Count)([A-Z]|$)/.test(name);
export const xml = (text) => text.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
export function summary(text, fallback) {
  const plain = (text ?? "").replace(/\{@link\s+([^}\s]+)[^}]*\}/g, "$1").replace(/<[^>]+>/g, " ").replace(/[`*]/g, "").replace(/\s+/g, " ").trim();
  const sentence = plain.match(/^.*?[.!?](\s|$)/)?.[0].trim() ?? plain;
  return xml(sentence.length === 0 ? fallback : /[.!?]$/.test(sentence) ? sentence : sentence + ".");
}

export function csName(member, owner) {
  const cs = pascal(member.name);
  if (!RESERVED.has(cs) && cs !== owner?.name) return cs;
  return cs + "Value";
}

export function enumMember(text) {
  const words = String(text).split(/[^A-Za-z0-9]+/).filter((word) => word.length > 0);
  const name = words.map(pascal).join("");
  return name.length === 0 ? "Empty" : /^[0-9]/.test(name) ? "Value" + name : name;
}

export function* product(lists) {
  if (lists.length === 0) { yield []; return; }
  const [first, ...rest] = lists;
  for (const head of first) for (const tail of product(rest)) yield [head, ...tail];
}
