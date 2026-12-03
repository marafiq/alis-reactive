import ts from "typescript";
import { doc, pascal } from "./catalog.ts";
import { shapeName, symbolType } from "./vendor-types.ts";
import type { SdkTypes } from "./vendor-types.ts";

export interface Wire { readonly cs: string; readonly open: boolean }

export class WireTypes {
  private readonly sdk: SdkTypes;
  private readonly enumType: (values: readonly string[], hint: string) => string;
  private readonly declare: (source: string) => void;
  private readonly name: (hint: string, identity: string) => string;
  private readonly cache = new Map<ts.Type, Wire | null>();
  private readonly visiting = new Set<ts.Type>();

  constructor(sdk: SdkTypes, enumType: (values: readonly string[], hint: string) => string,
    name: (hint: string, identity: string) => string, declare: (source: string) => void) {
    this.sdk = sdk;
    this.enumType = enumType;
    this.name = name;
    this.declare = declare;
  }

  of(type: ts.Type, hint: string): Wire | undefined {
    const cached = this.cache.get(type);
    if (cached !== undefined) return cached ?? undefined;
    if (this.visiting.has(type)) {
      const clean = this.sdk.checker.getNonNullableType(type);
      const forward = this.cache.get(clean);
      return clean === type || forward === null || forward === undefined ? undefined : { ...forward, cs: forward.cs + "?" };
    }
    this.visiting.add(type);
    const data = this.read(type, hint);
    this.visiting.delete(type);
    this.cache.set(type, data ?? null);
    return data;
  }

  private openData(type: ts.Type, seen: Set<ts.Type>): boolean {
    if (seen.has(type)) return false;
    seen.add(type);
    if ((type.flags & (ts.TypeFlags.Unknown | ts.TypeFlags.Any | ts.TypeFlags.TypeParameter)) !== 0) return true;
    if (type.isUnionOrIntersection()) return type.types.some(part => this.openData(part, seen));
    if (this.sdk.checker.isArrayType(type)) return this.sdk.checker.getTypeArguments(type as ts.TypeReference).some(part => this.openData(part, seen));
    const index = type.getStringIndexType();
    if (index !== undefined && type.getProperties().length === 0) return this.openData(index, seen);
    if ((type.flags & ts.TypeFlags.Object) === 0 || type.getCallSignatures().length > 0 || type.getSymbol()?.declarations?.some(d => d.getSourceFile().fileName.includes("/typescript/lib/")) === true) return false;
    return (index !== undefined && this.openData(index, seen)) || type.getProperties().some(s => this.openData(symbolType(this.sdk.checker, s, this.sdk.source), seen));
  }

  private read(type: ts.Type, hint: string): Wire | undefined {
    const checker = this.sdk.checker;
    const fixed = (cs: string): Wire => ({ cs, open: false });
    if ((type.flags & (ts.TypeFlags.Unknown | ts.TypeFlags.TypeParameter | ts.TypeFlags.Any)) !== 0) {
      return (type as ts.Type & { intrinsicName?: string }).intrinsicName === "error" ? undefined : { cs: "TData", open: true };
    }
    const clean = checker.getNonNullableType(type);
    if (clean !== type) {
      const value = this.of(clean, hint);
      return value === undefined ? undefined : { ...value, cs: value.cs + "?" };
    }
    if (type.isStringLiteral() || (type.isUnion() && type.types.every(member => member.isStringLiteral()))) {
      const values = (type.isUnion() ? type.types : [type]).map(t => (t as ts.StringLiteralType).value).sort();
      if (values.some(value => !/[A-Za-z0-9]/.test(value))) return undefined;
      return fixed(this.enumType(values, hint));
    }
    if ((type.flags & ts.TypeFlags.StringLike) !== 0 || checker.isTypeAssignableTo(type, checker.getStringType()) && (type.flags & ts.TypeFlags.Never) === 0) return fixed("string");
    if ((type.flags & ts.TypeFlags.NumberLike) !== 0) return fixed("double");
    if ((type.flags & ts.TypeFlags.BooleanLike) !== 0) return fixed("bool");
    if (type.getCallSignatures().length > 0 || type.getConstructSignatures().length > 0) return undefined;
    if (checker.isTupleType(type)) {
      const args = checker.getTypeArguments(type as ts.TypeReference);
      if (args.length !== 2 || args[0] === undefined || args[1] === undefined) return undefined;
      const first = this.of(args[0], hint + "First");
      const second = this.of(args[1], hint + "Second");
      return first === undefined || second === undefined ? undefined : { cs: "NativeWebPair<" + first.cs + ", " + second.cs + ">", open: first.open || second.open };
    }
    if (checker.isArrayType(type)) {
      const item = checker.getTypeArguments(type as ts.TypeReference)[0];
      if (item === undefined) return undefined;
      const alias = type.aliasSymbol?.name;
      if (alias !== undefined && /^[A-Z][A-Za-z0-9]+$/.test(alias) && !alias.startsWith("AlisCatalogType")) {
        const open = this.openData(item, new Set());
        const base = this.name(alias + "List", "collection " + checker.typeToString(type, undefined, ts.TypeFormatFlags.NoTruncation));
        const cs = base + (open ? "<TData>" : "");
        this.cache.set(type, { cs, open });
        const shape = this.of(item, hint + "Entry");
        if (shape === undefined) { this.cache.delete(type); return undefined; }
        this.declare(doc("Items accepted by " + alias + ".", alias) + "\npublic sealed class " + cs + " : System.Collections.Generic.List<" + shape.cs + ">\n{\n}");
        return { cs, open };
      }
      const shape = this.of(item, hint + "Entry");
      return shape === undefined ? undefined : { cs: shape.cs + "[]", open: shape.open };
    }
    if (type.isUnion()) {
      const text = type.types.filter(t => t.isStringLiteral());
      const other = type.types.filter(t => !t.isStringLiteral());
      const parts: Wire[] = [];
      if (text.length > 0) parts.push(fixed(this.enumType(text.map(t => t.value).sort(), hint)));
      for (const part of other) {
        const shape = this.of(part, hint + "Value");
        if (shape === undefined) return undefined;
        if (!parts.some(value => value.cs === shape.cs)) parts.push(shape);
      }
      const last = parts.pop();
      if (last === undefined) return undefined;
      return parts.reduceRight((tail, head) => ({ cs: "NativeWebChoice<" + head.cs + ", " + tail.cs + ">", open: head.open || tail.open }), last);
    }
    if ((type.flags & ts.TypeFlags.Object) === 0 && !type.isIntersection()) return undefined;
    const name = type.getSymbol()?.name;
    if (type.getSymbol()?.declarations?.some(d => !d.getSourceFile().fileName.includes("/@ui-sdk/")) === true && name !== "__type" && name !== "__object") return undefined;
    const index = type.getStringIndexType();
    if (index !== undefined && type.getProperties().length === 0) {
      const shape = this.of(index, hint + "Entry");
      return shape === undefined ? undefined : { cs: "System.Collections.Generic.Dictionary<string, " + shape.cs + ">", open: shape.open };
    }
    const properties = type.getProperties();
    if (properties.length === 0 || type.getNumberIndexType() !== undefined) return undefined;
    const base = this.name(shapeName(type, hint, this.sdk) + "Data", "data: " + hint + " " + checker.typeToString(type, undefined, ts.TypeFormatFlags.NoTruncation));
    const declaredOpen = this.openData(type, new Set());
    this.cache.set(type, { cs: base + (declaredOpen ? "<TData>" : ""), open: declaredOpen });
    const members: string[] = [];
    const self: string[] = [];
    let open = declaredOpen;
    for (const property of properties) {
      if (!/^[a-zA-Z][a-zA-Z0-9]*$/.test(property.name)) return undefined;
      const member = symbolType(checker, property, this.sdk.source);
      const required = (property.flags & ts.SymbolFlags.Optional) === 0;
      const inner = checker.getNonNullableType(member);
      const item = checker.isArrayType(inner) ? checker.getTypeArguments(inner as ts.TypeReference)[0] : undefined;
      let cs: string;
      if (item === type || inner === type) {
        self.push(property.name);
        cs = "__SELF__" + (item === type ? "[]" : "") + (required && inner === member ? "" : "?");
      } else {
        const shape = this.of(member, hint + pascal(property.name));
        if (shape === undefined) return undefined;
        cs = !required && !shape.cs.endsWith("?") ? shape.cs + "?" : shape.cs;
        open ||= shape.open;
      }
      const summary = ts.displayPartsToString(property.getDocumentationComment(checker));
      const attrs = ["    [JsonPropertyName(" + JSON.stringify(property.name) + ")]"];
      if (!required) attrs.push("    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]");
      members.push("    " + doc(summary, property.name) + "\n" + attrs.join("\n") + "\n    public " + (required ? "required " : "") + cs + " " + pascal(property.name) + " { get; init; }");
    }
    const cs = base + (open ? "<TData>" : "");
    const body = members.join("\n\n");
    this.declare(doc("Data accepted by " + hint + ".", hint) + "\npublic sealed record " + cs + "\n{\n" + (self.length > 0 ? body.replaceAll("__SELF__", cs) : body) + "\n}");
    return { cs, open };
  }
}
