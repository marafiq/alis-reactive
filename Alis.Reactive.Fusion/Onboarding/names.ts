const keywords: ReadonlySet<string> = new Set([
  "abstract",
  "as",
  "base",
  "bool",
  "break",
  "byte",
  "case",
  "catch",
  "char",
  "checked",
  "class",
  "const",
  "continue",
  "decimal",
  "default",
  "delegate",
  "do",
  "double",
  "else",
  "enum",
  "event",
  "explicit",
  "extern",
  "false",
  "finally",
  "fixed",
  "float",
  "for",
  "foreach",
  "goto",
  "if",
  "implicit",
  "in",
  "int",
  "interface",
  "internal",
  "is",
  "lock",
  "long",
  "namespace",
  "new",
  "null",
  "object",
  "operator",
  "out",
  "override",
  "params",
  "private",
  "protected",
  "public",
  "readonly",
  "ref",
  "return",
  "sbyte",
  "sealed",
  "short",
  "sizeof",
  "stackalloc",
  "static",
  "string",
  "struct",
  "switch",
  "this",
  "throw",
  "true",
  "try",
  "typeof",
  "uint",
  "ulong",
  "unchecked",
  "unsafe",
  "ushort",
  "using",
  "virtual",
  "void",
  "volatile",
  "while",
]);

const doorNames: ReadonlySet<string> = new Set([
  "AbortSignal",
  "Argument",
  "Bound",
  "CallAwaited",
  "CallItself",
  "DataIterator",
  "DeclaredName",
  "Equals",
  "Event",
  "Fixed",
  "FusionVendor",
  "GetHashCode",
  "GetType",
  "Kept",
  "Listening",
  "LiveIterator",
  "LiveObject",
  "LiveObjects",
  "Method",
  "MethodAsync",
  "MethodAt",
  "Property",
  "Reach",
  "Reaching",
  "ReadOnly",
  "ResultAwaited",
  "ReturnedObject",
  "ReturnedObjects",
  "ToString",
  "Vendor",
  "WriteOnly",
  "WriteTarget",
  "Input",
]);

const writtenTypes: ReadonlySet<string> = new Set([
  "Arg",
  "BrowserFile",
  "Callback",
  "ComponentInput",
  "DateTime",
  "Event",
  "Field",
  "FluentMethod",
  "IInputComponent",
  "IReadOnlyDictionary",
  "IReadOnlyList",
  "JsObject",
  "LiveObject",
  "LiveObjects",
  "LiveSource",
  "MethodResult",
  "MethodResultAsync",
  "Mirrors",
  "Property",
  "ReadOnly",
  "ReturnedObject",
  "ReturnedObjects",
  "TRow",
  "TValue",
  "TypedSource",
  "WriteOnly",
]);

const upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
const letters = upper + "abcdefghijklmnopqrstuvwxyz";
const digits = "0123456789";

function wordCharacter(character: string): boolean {
  return character.length === 1 && (letters.includes(character) || digits.includes(character));
}

export function pascal(name: string): string {
  return name.charAt(0).toUpperCase() + name.slice(1);
}

export function camel(name: string): string {
  const characters = Array.from(name);
  for (const [index, character] of characters.entries()) {
    const isUpper = character !== character.toLowerCase();
    if (index === 1 && !isUpper) break;
    const next = characters[index + 1] ?? "";
    if (index > 0 && next === next.toLowerCase() && next !== next.toUpperCase()) break;
    characters[index] = character.toLowerCase();
  }
  return characters.join("");
}

export function identifier(name: string): boolean {
  return name.length > 0 && letters.includes(name.charAt(0)) && Array.from(name).every(wordCharacter);
}

export function alias(text: string): string | undefined {
  return text.length > 0 && upper.includes(text.charAt(0)) && Array.from(text).every(wordCharacter) ? text : undefined;
}

export function parameter(name: string): string {
  return keywords.has(name) ? "@" + name : name;
}

export function reserved(name: string): boolean {
  return doorNames.has(name);
}

export function writtenType(name: string): boolean {
  return writtenTypes.has(name);
}

export function csName(js: string, owner: string): string {
  const cs = pascal(js);
  return reserved(cs) || cs === owner ? cs + "Value" : cs;
}

export function enumMember(text: string): string {
  const words: string[] = [];
  let word = "";
  for (const character of text) {
    if (wordCharacter(character)) word += character;
    else if (word.length > 0) {
      words.push(word);
      word = "";
    }
  }
  if (word.length > 0) words.push(word);
  const name = words.map(pascal).join("");
  if (name.length === 0) return "Empty";
  return digits.includes(name.charAt(0)) ? "Value" + name : name;
}

export function modulePascal(module: string): string {
  const last = module.slice(Math.max(module.lastIndexOf("/"), module.lastIndexOf(".")) + 1);
  const named = last.startsWith("ej2-") ? last.slice("ej2-".length) : last;
  return named.split("-").map(pascal).join("");
}
