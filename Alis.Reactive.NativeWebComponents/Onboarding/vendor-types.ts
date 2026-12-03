import path from "node:path";
import ts from "typescript";
import type { Catalog } from "./contract.ts";
import { object } from "./contract.ts";
import { list, pascal, word } from "./catalog.ts";

export function symbolType(checker: ts.TypeChecker, member: ts.Symbol, fallback: ts.Node): ts.Type {
  return checker.getTypeOfSymbolAtLocation(member, member.valueDeclaration ?? member.declarations?.[0] ?? fallback);
}

export function readOnly(member: ts.Symbol): boolean {
  const declarations = member.getDeclarations() ?? [];
  return declarations.some(item => ts.canHaveModifiers(item) && ts.getModifiers(item)?.some(modifier => modifier.kind === ts.SyntaxKind.ReadonlyKeyword) === true)
    || (declarations.some(ts.isGetAccessor) && !declarations.some(ts.isSetAccessor));
}

export function sdkTypes(root: string, installed: Catalog) {
  const options: ts.CompilerOptions = { target: ts.ScriptTarget.ES2024, module: ts.ModuleKind.NodeNext, strict: true, types: [], skipLibCheck: true };
  const host = ts.createCompilerHost(options);
  const entry = path.join(root, "node_modules/@ui-sdk/web/dist/events.d.ts");
  const aliases = new Map<string, string>();
  for (const [tag, declaration] of installed) {
    for (const member of list(declaration["members"] ?? [], tag)) {
      if (member["kind"] !== "field") continue;
      const type = word(object(member["type"])["text"], tag + " member type");
      if (!aliases.has(type)) aliases.set(type, "AlisCatalogType" + String(aliases.size));
    }
  }
  const original = host.readFile.bind(host);
  host.readFile = file => {
    const text = original(file);
    if (text === undefined || path.resolve(file) !== entry) return text;
    return text + "\n" + [...aliases].map(([type, alias]) => "type " + alias + " = " + type + ";").join("\n");
  };
  const program = ts.createProgram([entry], options, host);
  const loaded = program.getSourceFile(entry);
  if (loaded === undefined) throw new Error("SDK element declarations missing: " + entry);
  const source: ts.SourceFile = loaded;
  const checker = program.getTypeChecker();
  const map = checker.resolveName("HTMLElementTagNameMap", source, ts.SymbolFlags.Interface, false);
  if (map === undefined) throw new Error("Missing HTMLElementTagNameMap in " + entry);
  const elements = checker.getDeclaredTypeOfSymbol(map);
  const native = checker.resolveName("HTMLElement", source, ts.SymbolFlags.Interface, false);
  if (native === undefined) throw new Error("TypeScript DOM library is missing HTMLElement");
  const dom = checker.getDeclaredTypeOfSymbol(native);
  const types = new Map<string, ts.Type>();
  for (const node of source.statements) {
    if (ts.isTypeAliasDeclaration(node) && node.name.text.startsWith("AlisCatalogType")) types.set(node.name.text, checker.getTypeFromTypeNode(node.type));
  }
  function fallback(type: string) {
    const alias = aliases.get(type);
    return alias === undefined ? undefined : types.get(alias);
  }
  function eventMap(type: ts.Type): readonly ts.Symbol[] {
    const listener = type.getProperty("addEventListener");
    if (listener === undefined) return [];
    for (const signature of symbolType(checker, listener, source).getCallSignatures()) {
      if (signature.getDeclaration().getSourceFile() !== source) continue;
      const callback = signature.parameters[1];
      if (callback === undefined) continue;
      const argument = symbolType(checker, callback, source).getCallSignatures()[0]?.parameters[0];
      if (argument === undefined) continue;
      const payload = symbolType(checker, argument, source);
      if ((payload.flags & ts.TypeFlags.IndexedAccess) !== 0) {
        const indexed = payload as ts.IndexedAccessType;
        return indexed.objectType.getProperties();
      }
    }
    return [];
  }
  return { checker, source, elements, dom, fallback, eventMap };
}

export type SdkTypes = ReturnType<typeof sdkTypes>;

export function shapeName(type: ts.Type, fallback: string, sdk: SdkTypes): string {
  const named = type.aliasSymbol?.name ?? type.getSymbol()?.name;
  if (named !== undefined && /^[A-Z][A-Za-z0-9]*$/.test(named) && !named.startsWith("AlisCatalogType")) return named;
  const fields = type.getProperties();
  const discriminator = fields.find(field => field.name === "type" || field.name === "kind");
  if (discriminator !== undefined) {
    const value = symbolType(sdk.checker, discriminator, sdk.source);
    if (value.isStringLiteral() && /^[a-zA-Z][a-zA-Z0-9-]*$/.test(value.value)) return fallback + pascal(value.value);
  }
  if (fields.length > 0 && fields.length <= 3) return fallback + fields.map(field => pascal(field.name)).join("");
  return fallback;
}
