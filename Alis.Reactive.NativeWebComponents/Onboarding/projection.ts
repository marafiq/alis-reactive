import ts from "typescript";
import { doc, pascal } from "./catalog.ts";
import { readOnly, shapeName, symbolType } from "./vendor-types.ts";
import { WireTypes } from "./wire.ts";
import type { SdkTypes } from "./vendor-types.ts";

type Kind = "value" | "object" | "objects" | "unknown" | "void" | "callback" | "unsupported";
interface Form { kind: Kind; cs: string; nullable: boolean; type: ts.Type }
export interface Row { path: string; status: "emitted" | "unresolved" | "absent"; detail: string }
const dom = new Set(["detail", "type", "name", "size", "lastModified", "value", "checked", "valid", "length", "id", "textContent", "tagName", "defaultPrevented", "key", "button", "clientX", "clientY", "preventDefault", "stopPropagation", "focus", "checkValidity", "reportValidity", "getAttribute", "hasAttribute", "requestSubmit", "item", "width", "height", "x", "y"]);
const reserved = new Set(["Property", "ReadOnly", "WriteOnly", "Method", "Event", "LiveObject", "Vendor", "Callback", "Equals", "GetType", "ToString", "GetHashCode", "MemberwiseClone", "Finalize"]);
const locationName = (name: string) => reserved.has(pascal(name)) ? pascal(name) + "Value" : pascal(name);
const flag = (type: ts.Type, flags: ts.TypeFlags) => (type.flags & flags) !== 0;

export class Projection {
  readonly declarations: string[] = [];
  readonly effects: string[] = [];
  readonly listeners = new Map<ts.Type, { host: string; functionType: string }>();
  readonly rows: Row[] = [];
  readonly sdk: SdkTypes;
  readonly tag: string;
  private readonly wire: WireTypes;
  private readonly names = new Map<ts.Type, string>();
  private readonly used = new Map<string, string>();
  private readonly enums = new Map<string, string>();

  constructor(sdk: SdkTypes, tag: string) {
    this.sdk = sdk;
    this.tag = tag;
    this.wire = new WireTypes(sdk, (values, hint) => this.enumType(values, hint), (hint, identity) => this.name(hint, identity), declaration => { this.declarations.push(declaration); });
  }

  record(path: string, status: Row["status"], detail: string): void {
    this.rows.push({ path, status, detail });
  }

  private name(hint: string, identity: string): string {
    let candidate = hint;
    while (this.used.has(candidate) && this.used.get(candidate) !== identity) candidate += "Type";
    this.used.set(candidate, identity);
    return candidate;
  }

  private enumType(values: readonly string[], hint: string): string {
    const key = JSON.stringify(values);
    const existing = this.enums.get(key);
    if (existing !== undefined) return existing;
    const cs = this.name(hint + "Choice", key);
    this.enums.set(key, cs);
    const members = values.map(value => "    " + doc(value, "Empty text.") + "\n    [JsonStringEnumMemberName(" + JSON.stringify(value) + ")]\n    " + (value === "" ? "Empty" : pascal(value)) + ",");
    this.declarations.push("/// <summary>The values UI SDK accepts for " + hint + ".</summary>\n[JsonConverter(typeof(JsonStringEnumConverter<" + cs + ">))]\npublic enum " + cs + "\n{\n" + members.join("\n\n") + "\n}");
    return cs;
  }

  private form(type: ts.Type, hint: string, path: string): Form {
    const clean = this.sdk.checker.getNonNullableType(type);
    const nullable = clean !== type;
    const form = (kind: Kind, cs: string): Form => ({ kind, cs, nullable, type: clean });
    if (flag(type, ts.TypeFlags.Void)) return form("void", "void");
    if (flag(type, ts.TypeFlags.Any | ts.TypeFlags.Unknown | ts.TypeFlags.TypeParameter)) return form("unknown", "");
    if (flag(clean, ts.TypeFlags.Never)) return form("unsupported", this.sdk.checker.typeToString(type));
    if (clean.isStringLiteral() || (clean.isUnion() && clean.types.every(t => t.isStringLiteral()))) {
      const values = (clean.isUnion() ? clean.types : [clean]).map(t => (t as ts.StringLiteralType).value).sort();
      if (values.some(v => v !== "" && !/[a-z0-9]/i.test(v)) || new Set(values.map(v => v !== "" ? pascal(v) : "Empty")).size !== values.length) return form("unsupported", "literal spelling " + values.join("|"));
      return form("value", this.enumType(values, hint));
    }
    if (flag(clean, ts.TypeFlags.StringLike) || this.sdk.checker.isTypeAssignableTo(clean, this.sdk.checker.getStringType())) return form("value", "string");
    if (flag(clean, ts.TypeFlags.NumberLike)) return form("value", "double");
    if (flag(clean, ts.TypeFlags.BooleanLike)) return form("value", "bool");
    if (flag(clean, ts.TypeFlags.Void)) return form("void", "void");
    const signatures = clean.getCallSignatures();
    if (signatures.length > 0 && clean.getProperties().length === 0) return form("callback", "");
    if (signatures.length > 0) return form("object", this.mirror(clean, hint, path));
    if (this.sdk.checker.isArrayType(clean)) {
      const item = this.sdk.checker.getTypeArguments(clean as ts.TypeReference)[0];
      if (item !== undefined) {
        const inner = this.form(item, hint + "Item", path + "[]");
        if (inner.kind === "value") return form("value", this.valueType(inner) + "[]");
        if (inner.kind === "object") return form("objects", inner.cs);
      }
      return form("unsupported", this.sdk.checker.typeToString(clean));
    }
    if (clean.isUnion()) {
      const objects = clean.types.every(branch => flag(branch, ts.TypeFlags.Object | ts.TypeFlags.Intersection) && !this.sdk.checker.isArrayType(branch) && branch.getCallSignatures().length === 0);
      if (objects && clean.getProperties().length > 0) return form("object", this.mirror(clean, hint, path));
      return form("unsupported", this.sdk.checker.typeToString(clean));
    }
    const symbol = clean.getSymbol();
    if (symbol?.name === "Promise" || symbol?.name === "PromiseLike") return form("unsupported", "pending JavaScript promise");
    if (clean.getProperties().length > 0 || this.sdk.checker.typeToString(clean) === "{}") return form("object", this.mirror(clean, hint, path));
    return form("unsupported", this.sdk.checker.typeToString(clean));
  }

  private serializable(type: ts.Type, hint: string, path: string): Form {
    const value = this.form(type, hint, path);
    if (value.kind !== "unsupported" && value.kind !== "object" && value.kind !== "objects") return value;
    const data = this.wire.of(type, hint);
    return data === undefined ? value : { kind: "value", cs: data.cs, nullable: false, type };
  }

  private valueType(form: Form): string { return form.cs + (form.nullable ? "?" : ""); }

  private mirror(type: ts.Type, hint: string, path: string): string {
    const seen = this.names.get(type);
    if (seen !== undefined) return seen;
    const event = /^ui-[\w-]+\.event\.([\w-]+)(\.detail)?$/.exec(path);
    const name = event?.[1] !== undefined ? eventName(event[1]) + (event[2] === undefined ? "EventArgs" : "Detail") : shapeName(type, hint, this.sdk) + "Object";
    const cs = this.name(name, path);
    this.names.set(type, cs);
    const members: string[] = [];
    const common = new Map(type.getProperties().map(property => [property.name, property]));
    const membersByName = new Map(common);
    if (type.isUnion()) {
      for (const branch of type.types) for (const property of branch.getProperties()) if (!membersByName.has(property.name)) membersByName.set(property.name, property);
    }
    for (const property of membersByName.values()) {
      if (!/^[A-Za-z_$][\w$]*$/.test(property.name) || property.name.includes("$")) continue;
      const library = property.declarations?.every(d => /[/\\]lib\.[^/\\]+\.d\.ts$/.test(d.getSourceFile().fileName));
      if (library === true && !dom.has(property.name) && type.getSymbol()?.name !== "ValidityState") continue;
      const text = this.property(property.name, symbolType(this.sdk.checker, property, this.sdk.source), path + "." + property.name,
        { optional: !common.has(property.name) || (property.flags & ts.SymbolFlags.Optional) !== 0, readonly: readOnly(property), method: this.isMethod(property), hint: hint + pascal(property.name), summary: this.summary(property) });
      if (text !== "") members.push(text);
    }
    if (type.getCallSignatures().length > 0) {
      const calls = this.methods(type, "invoke", hint + "Invoke", path, "", true);
      members.push(...calls.map(call => "    " + doc("Calls the function.", hint) + "\n    " + call));
      this.record(path + "()", calls.length > 0 ? "emitted" : "unresolved", this.sdk.checker.typeToString(type));
    }
    const description = this.sdk.checker.typeToString(type, undefined, ts.TypeFormatFlags.None);
    this.declarations.push(doc("The " + description + " object.", hint) + "\npublic sealed class " + cs + " : JsObject\n{\n" + members.join("\n\n") + "\n}");
    return cs;
  }

  summary(symbol: ts.Symbol): string { return ts.displayPartsToString(symbol.getDocumentationComment(this.sdk.checker)); }

  isMethod(symbol: ts.Symbol): boolean {
    return symbol.declarations?.some(d => ts.isMethodSignature(d) || ts.isMethodDeclaration(d)) === true;
  }

  private listener(type: ts.Type, hint: string, path: string): string | undefined {
    const known = this.listeners.get(type);
    if (known !== undefined) return known.functionType;
    const signatures = type.getCallSignatures();
    const signature = signatures[0];
    if (signatures.length !== 1 || signature === undefined || !flag(signature.getReturnType(), ts.TypeFlags.Void)) return undefined;
    const args: string[] = [];
    for (const [index, parameter] of signature.getParameters().entries()) {
      const input = this.form(symbolType(this.sdk.checker, parameter, this.sdk.source), hint + pascal(parameter.name), path + "(" + parameter.name + ")");
      if (input.kind !== "object" && input.kind !== "value") return undefined;
      const slot = JSON.stringify(String(index)) + (input.nullable ? ", optional: true" : "");
      if (input.kind === "object") {
        args.push("    " + doc(parameter.name, "Callback argument.") + "\n    public " + input.cs + " " + locationName(parameter.name) + " => LiveObject<" + input.cs + ">(" + slot + ");");
      } else {
        const property = "ReadOnly<" + this.valueType(input) + ">";
        args.push("    " + doc(parameter.name, "Callback argument.") + "\n    public " + property + " " + locationName(parameter.name) + " => " + property + "(" + slot + ");");
      }
    }
    const functionType = this.mirror(type, hint + "Function", path + " [function]");
    const host = this.name(hint.endsWith("Listener") ? hint : hint + "Listener", path + " [listener]");
    const event = this.name(hint + "Invocation", path + " [arguments]");
    this.listeners.set(type, { host, functionType });
    const eventType = args.length === 0 ? "Event" : "Event<" + event + ">";
    if (args.length > 0) this.declarations.push(doc("Arguments supplied to " + hint + ".", hint) + "\npublic sealed class " + event + " : JsObject\n{\n" + args.join("\n\n") + "\n}");
    this.declarations.push(doc("Supplies a JavaScript listener for " + hint + ".", hint) + "\npublic sealed class " + host + " : Component\n{\n    /// <inheritdoc />\n    public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;\n\n    /// <summary>The callback to pass to UI SDK.</summary>\n    public ReadOnly<" + functionType + "> Function => ReadOnly<" + functionType + ">(name: \"listener\");\n\n    /// <summary>Fires with the original arguments when UI SDK invokes the callback.</summary>\n    public " + eventType + " Invoked => " + eventType + "(name: \"invoked\");\n}");
    return functionType;
  }

  private methods(type: ts.Type, name: string, hint: string, path: string, opt: string, itself = false): string[] {
    const methods = new Map<string, string>();
    for (const signature of type.getCallSignatures()) {
      const result = signature.getReturnType();
      const awaited = ["Promise", "PromiseLike"].includes(result.getSymbol()?.name ?? "") ? this.sdk.checker.getAwaitedType(result) : undefined;
      if (itself && awaited !== undefined) {
        this.record(path + "() [awaited invocation]", "unresolved", this.sdk.checker.typeToString(result));
        continue;
      }
      const answer = this.serializable(awaited ?? result, hint + "Result", path + "()");
      const generics: string[] = [];
      let cs = this.valueType(answer);
      if (/\bTData\b/.test(cs)) generics.push("TData");
      let primitive = itself ? "CallItself" : awaited === undefined ? "Method" : "MethodAsync";
      let returns = "void";
      if (answer.kind === "value") { primitive += "<" + cs + ">"; returns = "MethodResult<" + cs + ">"; }
      else if (answer.kind === "unknown") { generics.push("TResult"); primitive += "<TResult>"; returns = "MethodResult<TResult>"; }
      else if (answer.kind === "object" && awaited !== undefined && !itself) { primitive += "<" + answer.cs + ">"; returns = "MethodResult<" + answer.cs + ">"; }
      else if ((answer.kind === "object" || answer.kind === "callback") && awaited === undefined && !itself) {
        cs = answer.kind === "object" ? answer.cs : this.mirror(answer.type, hint + "Result", path + "()");
        primitive = "ReturnedObject<" + cs + ">";
        returns = cs;
      } else if (answer.kind === "objects" && awaited === undefined && !itself) { primitive = "ReturnedObjects<" + answer.cs + ">"; returns = "LiveObjects<" + answer.cs + ">"; }
      else if (answer.kind !== "void") { this.record(path + "()", "unresolved", this.sdk.checker.typeToString(result)); continue; }

      interface Parameter { declaration: string; argument: string; generic?: string }
      let alternatives: Parameter[][] = [[]];
      const add = () => {
        for (const alternative of alternatives) {
          const types = [...new Set([...generics, ...alternative.flatMap(p => p.generic === undefined ? [] : [p.generic])])];
          const generic = types.length === 0 ? "" : "<" + types.join(", ") + ">";
          const method = (itself ? "Invoke" : locationName(name)) + generic + "(" + alternative.map(p => p.declaration).join(", ") + ")";
          const args = "[" + alternative.map(p => p.argument).join(", ") + "]";
          const call = itself ? args : (alternative.length > 0 ? args + ", " : "") + "name: " + JSON.stringify(name) + opt + (primitive.startsWith("Returned") && answer.nullable ? ", nullable: true" : "");
          methods.set(method, "public " + returns + " " + method + " => " + primitive + "(" + call + ");");
        }
      };
      for (const parameter of signature.getParameters()) {
        const d = parameter.valueDeclaration ?? parameter.declarations?.[0];
        if (d !== undefined && ts.isParameter(d) && (d.questionToken !== undefined || d.initializer !== undefined)) add();
        const declared = symbolType(this.sdk.checker, parameter, this.sdk.source);
        const clean = this.sdk.checker.getNonNullableType(declared);
        const input = declared.isUnion() && !declared.types.some(part => flag(part, ts.TypeFlags.Null)) ? clean : declared;
        const location = path + "(" + parameter.name + ")";
        const primary = this.serializable(input, hint + pascal(parameter.name), location);
        const forms = primary.kind === "unsupported" && clean.isUnion() ? clean.types.map(branch => this.serializable(branch, hint + pascal(parameter.name), location)) : [primary];
        const choices: Parameter[] = [];
        for (const form of forms) {
          const id = "@" + parameter.name;
          if (form.kind === "unknown") {
            const generic = "T" + pascal(parameter.name);
            choices.push({ declaration: "Arg<" + generic + "> " + id, argument: id, generic });
          } else if (form.kind === "value" || form.kind === "object" || form.kind === "objects") {
            const data = form.kind === "value";
            const typeName = data ? this.valueType(form) : form.cs + (form.kind === "objects" ? "[]" : "");
            const typed = (data ? "Arg<" : "TypedSource<") + typeName + "> " + id;
            choices.push({ declaration: typed, argument: data ? id : "(Arg<" + typeName + ">)" + id, ...(/\bTData\b/.test(typeName) ? { generic: "TData" } : {}) });
          } else if (form.kind === "callback") {
            const reference = this.listener(form.type, hint + pascal(parameter.name), location);
            if (reference !== undefined) {
              choices.push({ declaration: "TypedSource<" + reference + "> " + id, argument: "(Arg<" + reference + ">)" + id });
              continue;
            }
            if (form.type.getCallSignatures().length !== 1 || form.type.getCallSignatures()[0]?.getParameters().length !== 0) {
              this.record(location, "unresolved", this.sdk.checker.typeToString(form.type));
              continue;
            }
            const callback = form.type.getCallSignatures()[0];
            if (callback === undefined) throw new Error("Missing callback at " + location);
            const value = this.form(callback.getReturnType(), hint + "Answer", location);
            if (value.kind === "value") {
              const argsType = this.mirror(form.type, hint + pascal(parameter.name), location + " [function]");
              const returnType = this.valueType(value);
              choices.push({ declaration: "Func<" + argsType + ", TypedSource<" + returnType + ">> " + id, argument: "Answer<" + argsType + ", " + returnType + ">(" + id + ")" });
            } else this.record(location, "unresolved", this.sdk.checker.typeToString(form.type));
          } else this.record(location, "unresolved", this.sdk.checker.typeToString(form.type));
        }
        alternatives = alternatives.flatMap(prior => choices.map(choice => [...prior, choice]));
      }
      add();
    }
    return [...methods.values()];
  }

  private callback(signatures: readonly ts.Signature[], name: string, cs: string, hint: string, path: string, call: string): string | undefined {
      const signature = signatures[0];
      if (signature !== undefined) {
        const result = this.serializable(signature.getReturnType(), hint + "Answer", path + "()");
        const args = signature.getParameters().map((arg, i) => {
          const form = this.form(symbolType(this.sdk.checker, arg, this.sdk.source), hint + pascal(arg.name), path + "(" + arg.name + ")");
          if (form.kind !== "value" && form.kind !== "unknown" && form.kind !== "object") return undefined;
          let value = this.valueType(form);
          if (form.kind === "unknown") value = "TValue";
          return "    " + doc(arg.name, "Argument.") + "\n    public ReadOnly<" + value + "> " + locationName(arg.name) + (form.kind === "unknown" ? "<TValue>()" : "") + " => Argument<" + value + ">(" + String(i) + ");";
        });
        const returns = signature.getReturnType();
        const mayReturnVoid = returns.isUnion() && returns.types.some(part => flag(part, ts.TypeFlags.Void));
        const effects = (result.kind === "void" || mayReturnVoid) && path === this.tag + "." + name;
        if ((effects || result.kind === "value" || result.kind === "object" || result.kind === "objects") && args.every(a => a !== undefined) && !/\bTData\b/.test(result.cs)) {
          const parameters = signature.getParameters();
          if (effects && parameters.length === 0) {
            this.effects.push("    " + doc("Runs when UI SDK calls " + name + ".", name) + "\n    public Event " + cs + " => Event(" + JSON.stringify(name) + ");");
            return "effect";
          }
          const first = parameters[0];
          const firstType = first === undefined ? undefined : this.form(symbolType(this.sdk.checker, first, this.sdk.source), hint + "Input", path + "(input)");
          let cls: string;
          if (parameters.length === 1 && firstType?.kind === "object") cls = firstType.cs;
          else {
            cls = this.name(hint + "Arguments", path);
            this.declarations.push(doc("Arguments passed to " + name + ".", name) + "\npublic sealed class " + cls + " : JsObject\n{\n" + args.join("\n\n") + "\n}");
          }
          if (effects) {
            this.effects.push("    " + doc("Runs when UI SDK calls " + name + ".", name) + "\n    public Event<" + cls + "> " + cs + " => Event<" + cls + ">(" + JSON.stringify(name) + ");");
            return "effect";
          }
          const answer = result.kind === "objects" ? result.cs + "[]" : this.valueType(result);
          const descriptor = "Callback<" + cls + ", " + answer + ">";
          return "public " + descriptor + " " + cs + " => " + descriptor + "(" + call + ");";
        }
      }
    return undefined;
  }

  property(name: string, type: ts.Type, path: string, options: { optional: boolean; readonly: boolean; method: boolean; hint: string; summary: unknown; publicName?: string }): string {
    if (flag(type, ts.TypeFlags.Never | ts.TypeFlags.Undefined)) {
      this.record(path, "absent", this.sdk.checker.typeToString(type));
      return "";
    }
    const optional = options.optional ? ", optional: true" : "";
    const call = "name: " + JSON.stringify(name) + optional;
    const cs = options.publicName ?? locationName(name);
    const written: string[] = [];
    const clean = this.sdk.checker.getNonNullableType(type);
    const signatures = clean.getCallSignatures();
    const isApi = /\.(api|controller|toaster|overlays|storage|adapter)\.[\w$]+$/.test(path) || path.includes(".event.") || name === "waitUntil";
    if (options.method || (isApi && (signatures.length > 0))) written.push(...this.methods(clean, name, options.hint, path, optional));
    else if (signatures.length > 0 && clean.getProperties().length === 0) {
      const binding = this.callback(signatures, name, cs, options.hint, path, call);
      if (binding === "effect") {
        this.record(path, "emitted", "CallbackHandlers." + cs + " via callback-property listening");
        return "";
      }
      if (binding !== undefined) written.push(binding);
      else {
        const reference = this.listener(clean, options.hint, path);
        if (reference !== undefined) {
          const descriptor = (options.readonly ? "ReadOnly" : "Property") + "<" + reference + (clean !== type ? "?" : "") + ">";
          written.push("public " + descriptor + " " + cs + " => " + descriptor + "(" + call + ");");
        } else if (path !== this.tag + "." + name) {
          const invocations = this.methods(clean, name, options.hint, path, optional);
          written.push(...invocations);
          if (!options.readonly && invocations.length > 0) this.record(path + " [callback assignment]", "unresolved", this.sdk.checker.typeToString(clean));
        }
      }
    } else {
      const raw = this.form(type, options.hint, path);
      const form = raw.kind === "unsupported" ? this.serializable(type, options.hint, path) : raw;
      const variants: { name: string; form: Form }[] = [];
      if (form.kind === "unsupported" && clean.isUnion()) {
        const booleans = clean.types.filter(t => flag(t, ts.TypeFlags.BooleanLike));
        const literals = clean.types.filter(t => t.isStringLiteral());
        if (booleans.length > 0) variants.push({ name: cs + "Boolean", form: { ...form, kind: "value", cs: "bool" } });
        if (literals.length > 0) {
          const values = literals.map(t => t.value).sort();
          variants.push({ name: cs + "AsChoice", form: { ...form, kind: "value", cs: this.enumType(values, options.hint + "Literal") } });
        }
        for (const member of clean.types.filter(t => !booleans.includes(t) && !t.isStringLiteral())) {
          const branch = this.serializable(member, options.hint + "Variant", path + " [" + this.sdk.checker.typeToString(member) + "]");
          const suffix = branch.cs === "string" ? "Text" : branch.cs === "double" ? "Number" : branch.cs.endsWith("[]") ? "List" : branch.kind === "object" || branch.kind === "objects" ? branch.cs : branch.kind;
          variants.push({ name: cs + pascal(suffix), form: { ...branch, nullable: form.nullable } });
        }
      } else variants.push({ name: cs, form });
      const used = new Set<string>();
      for (const variant of variants) {
        const door = variant.name;
        const f = variant.form;
        if (used.has(door)) continue;
        used.add(door);
        if (f.kind === "callback") {
          const binding = this.callback(f.type.getCallSignatures(), name, cs + "Callback", options.hint + "Callback", path + " [callback]", call);
          if (binding !== undefined && binding !== "effect") written.push(binding);
          else this.record(path + " [callback]", "unresolved", this.sdk.checker.typeToString(f.type));
        } else if (f.kind === "value") {
          const descriptor = (options.readonly ? "ReadOnly" : "Property") + "<" + this.valueType(f) + ">";
          written.push("public " + descriptor + " " + door + (/\bTData\b/.test(f.cs) ? "<TData>()" : "") + " => " + descriptor + "(" + call + ");");
        } else if (f.kind === "object" || f.kind === "objects") {
          const array = f.kind === "objects";
          const descriptor = (array ? "LiveObjects" : "LiveObject") + "<" + f.cs + ">";
          written.push("public " + (array ? descriptor : f.cs) + " " + door + " => " + descriptor + "(" + call + (f.nullable ? ", nullable: true" : "") + ");");
          const value = f.cs + (array ? "[]" : "") + (f.nullable ? "?" : "");
          const wire = this.wire.of(type, options.hint);
          if (!options.readonly && wire !== undefined) {
            const descriptor = "Property<" + wire.cs + ">";
            written.push("public " + descriptor + " " + door + "Data" + (wire.open ? "<TData>()" : "") + " => " + descriptor + "(" + call + ");");
          }
          const reference = (options.readonly ? "ReadOnly" : "Property") + "<" + value + ">";
          written.push("public " + reference + " " + door + "Reference => " + reference + "(" + call + ");");
        } else if (f.kind === "unknown" && (type as ts.Type & { intrinsicName?: string }).intrinsicName !== "error") {
          const descriptor = (options.readonly ? "ReadOnly" : "Property") + "<TValue>";
          written.push("public " + descriptor + " " + door + "<TValue>() => " + descriptor + "(" + call + ");");
        } else if (variants.length > 1) this.record(path + " [" + f.kind + "]", "unresolved", this.sdk.checker.typeToString(f.type));
      }
    }
    this.record(path, (written.length > 0) ? "emitted" : "unresolved", this.sdk.checker.typeToString(type));
    return written.map(line => "    " + doc(options.summary, "Accesses " + name + ".") + "\n    " + line).join("\n\n");
  }

  event(name: string, type: ts.Type, summary: unknown) {
    const path = this.tag + ".event." + name;
    const cs = this.mirror(type, pascal(name) + "Event", path);
    this.record(path, "emitted", this.sdk.checker.typeToString(type));
    const binding = "    " + doc(summary, "Fires on " + name + ".") + "\n    public Event<" + cs + "> " + eventName(name) + " => Event<" + cs + ">(" + JSON.stringify(name) + ");";
    return { binding, payload: cs };
  }
}

export function eventName(name: string): string {
  return locationName(name.replace(/(changecomplete|change|attempt|commit|more)$/, suffix => ({ changecomplete: "ChangeComplete", change: "Change", attempt: "Attempt", commit: "Commit", more: "More" })[suffix] ?? suffix));
}
