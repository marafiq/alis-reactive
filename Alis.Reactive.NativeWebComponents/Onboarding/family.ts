import ts from "typescript";
import type { Catalog, Recipe } from "./contract.ts";
import { object, verify } from "./contract.ts";
import { composition, childBuilders, nativeChildren } from "./composition.ts";
import { attributes } from "./attributes.ts";
import { doc, elementName, list, word } from "./catalog.ts";
import type { Family } from "./catalog.ts";
import type { Runtime } from "./probe.ts";
import { Projection, eventName } from "./projection.ts";
import type { Row } from "./projection.ts";
import { render } from "./render.ts";
import { readOnly, symbolType } from "./vendor-types.ts";
import type { SdkTypes } from "./vendor-types.ts";

interface Listener { tag: string; host: string }
interface WorkEvent { readonly tag: string; readonly event: string; readonly payload: string }

const ns = "namespace Alis.Reactive.NativeWebComponents.Components;";
const implemented: Readonly<Record<string, readonly string[]>> = {
  "ui-select": ["value", "items", "disabled"], "ui-toggle": ["pressed"], "ui-switch": ["checked"],
  "ui-pagination": ["page"], "ui-input": ["value"], "ui-textarea": ["value"],
};
const specialized: Readonly<Record<string, string>> = { "ui-select": "valuechange", "ui-toggle": "pressedchange", "ui-switch": "checkedchange", "ui-pagination": "pagechange", "ui-input": "valuechange", "ui-textarea": "valuechange" };

function table(entries: readonly Record<string, unknown>[]) {
  return new Map(entries.map(e => [word(e["name"], "name"), e]));
}

function body(tag: string, declaration: Record<string, unknown>, sdk: SdkTypes, rows: Row[], runtime: Runtime, family: Family, children: ReadonlySet<string>, work: WorkEvent[], listeners: Listener[]) {
  const cls = elementName(tag);
  const vendor = sdk.elements.getProperty(tag);
  if (vendor === undefined) throw new Error("Missing TypeScript tag declaration: " + tag);
  const instance = symbolType(sdk.checker, vendor, sdk.source);
  const manifest = table(list(declaration["members"] ?? [], tag));
  const model = new Projection(sdk, tag);
  const props = new Map(instance.getProperties().filter(property => manifest.has(property.name) || sdk.dom.getProperty(property.name) === undefined || property.declarations?.some(d =>
    /[/\\]@ui-sdk[/\\]/.test(d.getSourceFile().fileName) && !["addEventListener", "removeEventListener"].includes(property.name)) === true).map(property => [property.name, property]));
  const members: string[] = [];
  for (const name of [...new Set([...manifest.keys(), ...props.keys()])].sort()) {
    const path = tag + "." + name;
    const field = manifest.get(name);
    const symbol = props.get(name);
    const descriptor = runtime[tag]?.[name];
    if (descriptor === undefined && field === undefined) {
      model.record(path, "absent", "declared in TypeScript; absent from the registered element");
      continue;
    }
    const stringSelect = tag === "ui-select" && (name === "value" || name === "items");
    if (!stringSelect && implemented[tag]?.includes(name) === true) {
      model.record(path, "emitted", "model-bound or specialized " + cls);
      continue;
    }
    const type = (symbol !== undefined) ? symbolType(sdk.checker, symbol, sdk.source) : field?.["type"] !== undefined ? sdk.fallback(word(object(field["type"])["text"], path)) : undefined;
    if (type === undefined) { model.record(path, "unresolved", "no type for " + name); continue; }
    const member = model.property(name, type, path, {
      optional: symbol !== undefined && (symbol.flags & ts.SymbolFlags.Optional) !== 0, readonly: descriptor?.writable === false || field?.["readonly"] === true || (symbol !== undefined && readOnly(symbol)),
      method: field?.["kind"] === "method" || (symbol !== undefined && model.isMethod(symbol)), hint: elementName("ui-" + name).slice("NativeWeb".length),
      ...(stringSelect ? { publicName: name === "value" ? "ValueAs" : "ItemData" } : {}),
      summary: field?.["description"] ?? (symbol === undefined ? undefined : model.summary(symbol)),
    });
    if (member !== "") members.push(member);
    if (tag === "ui-toast-region" && name === "toaster") model.record(path + ".promise [reactive work]", "emitted", "NativeWebToastWork.Begin / Complete / Fail using the region toaster");
    if (tag === "ui-tree" && name === "loadChildren") model.record(path + " [reactive HTTP]", "emitted", "Html.NativeWebTreeLoader(...).From<TQuery>(url, key)");
  }
  const events = table(list(declaration["events"] ?? [], tag));
  const typedEvents = new Map(sdk.eventMap(instance).map(s => [s.name, s]));
  for (const name of [...new Set([...events.keys(), ...typedEvents.keys()])].sort()) {
    const symbol = typedEvents.get(name);
    if (symbol === undefined) { model.record(tag + ".event." + name, "unresolved", "event absent from installed listener declaration"); continue; }
    const type = symbolType(sdk.checker, symbol, sdk.source);
    const event = model.event(name, type, events.get(name)?.["description"]);
    members.push(specialized[tag] === name ? event.binding.replace(" " + eventName(name) + " =>", " " + eventName(name) + "Event =>") : event.binding);
    const detail = type.getProperty("detail");
    const wait = detail === undefined ? undefined : symbolType(sdk.checker, detail, sdk.source).getProperty("waitUntil");
    if (wait !== undefined) {
      const signature = symbolType(sdk.checker, wait, sdk.source).getCallSignatures()[0];
      const argument = signature?.parameters[0];
      const pending = argument === undefined ? undefined : symbolType(sdk.checker, argument, sdk.source);
      const answer = pending === undefined ? undefined : sdk.checker.getAwaitedType(pending);
      const acceptsVoid = answer !== undefined && (answer.isUnion() ? answer.types : [answer]).some(t => (t.flags & (ts.TypeFlags.Void | ts.TypeFlags.Unknown)) !== 0);
      if (signature?.parameters.length !== 1 || !["Promise", "PromiseLike"].includes(pending?.getSymbol()?.name ?? "") || !acceptsVoid) throw new Error(tag + "." + name + " waitUntil contract changed");
      work.push({ tag, event: name, payload: cls + "." + event.payload });
      model.record(tag + ".event." + name + ".waitUntil [reactive handler]", "emitted", cls + eventName(name) + "Work");
    }
  }
  const extra = implemented[tag] !== undefined;
  if (!extra) members.unshift("    /// <inheritdoc />\n    public override ComponentVendor Vendor => ComponentVendor.Native;");
  listeners.push(...[...model.listeners.values()].map(listener => ({ tag, host: listener.host })));
  rows.push(...model.rows);
  if (model.effects.length > 0) {
    model.declarations.push("/// <summary>Listens to callbacks invoked by the element.</summary>\npublic sealed class CallbackHandlers : Component\n{\n    /// <inheritdoc />\n    public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;\n\n" + model.effects.join("\n\n") + "\n}");
  }
  const detail = model.declarations.map(decl => decl.split("\n").map(line => line !== "" ? "    " + line : "").join("\n"));
  const binding = doc(declaration["description"], tag) + "\npublic sealed partial class " + cls + (extra ? "" : " : Component") + "\n{\n" + [...members, ...detail].join("\n\n") + "\n}";
  const attrs = list(declaration["attributes"] ?? [], tag);
  const api = attributes(cls, attrs);
  rows.push(...attrs.map(a => ({ path: tag + ".attribute." + word(a["name"], "attribute.name"), status: "emitted" as const, detail: word(object(a["type"])["text"], "attribute.type") })));
  const builder = cls + "Markup";
  const common = ["Text(string text)|Markup.Text(text)", "Css(string classes)|Markup.Set(\"class\", classes)", "AriaLabel(string label)|Markup.Set(\"aria-label\", label)"].map(line => {
    const [signature, operation] = line.split("|");
    if (signature === undefined || operation === undefined) throw new Error("Invalid common markup operation");
    return "    " + doc("Sets the " + signature.slice(0, signature.indexOf("(")) + " of the element.", tag) + "\n    public " + builder + " " + signature + "\n    {\n        " + operation + ";\n        return this;\n    }";
  });
  const builderClass = "/// <summary>Builds the server-rendered " + tag + " element.</summary>\npublic sealed partial class " + builder + "\n{\n    internal NativeWebMarkup Markup { get; } = new(" + JSON.stringify(tag) + ");\n\n    internal " + builder + "() { }\n\n" + [...common, api.methods, ...childBuilders(tag, family, children)].filter(Boolean).join("\n\n") + "\n}";
  return [binding, builderClass, ...api.enums].join("\n\n");
}

function hostSource(family: Family, core: boolean, graph: ReadonlyMap<string, ReadonlySet<string>>, work: readonly WorkEvent[], listeners: readonly Listener[]) {
  const helper = core ? "IHtmlHelper" : "HtmlHelper";
  const content = core ? "IHtmlContent" : "IHtmlString";
  const types = family.tags.map(tag => {
    const cls = elementName(tag);
    const builder = cls + "Markup";
    const native = nativeChildren(tag, graph.get(tag) ?? new Set(), content);
    return "/// <summary>Composes server-rendered children of " + tag + ".</summary>\npublic sealed partial class " + builder + "\n{\n    /// <summary>Appends encoded MVC content at this position.</summary>\n    public " + builder + " Child(" + content + " child)\n    {\n        Markup.Child(FieldMarkup.Child(child));\n        return this;\n    }" + (native === "" ? "" : "\n\n" + native) + "\n}";
  });
  const methods = family.tags.map(tag => {
    const cls = elementName(tag);
    const builder = cls + "Markup";
    return "    /// <summary>Builds a " + tag + " for composition inside another element.</summary>\n    public static " + content + " " + cls + "<TModel>(this " + helper + "<TModel> html, Action<" + builder + "> configure)\n    {\n        var element = new " + builder + "();\n        configure(element);\n        return FieldMarkup.Html(element.Markup.Render());\n    }\n\n    /// <summary>Renders a " + tag + " and registers its typed declaration with the reactive plan.</summary>\n    public static Rendered<" + cls + ", TModel> " + cls + "<TModel>(this " + helper + "<TModel> html, ReactivePlan<TModel> plan, string id, Action<" + builder + "> configure)\n    {\n        var element = new " + builder + "();\n        configure(element);\n        element.Markup.Set(\"id\", id);\n        return plan.Render<" + cls + ">(id, FieldMarkup.Html(element.Markup.Render()));\n    }";
  });
  for (const listener of listeners) {
    const cls = elementName(listener.tag);
    const type = cls + "." + listener.host;
    methods.push("    /// <summary>Registers a typed callback for " + listener.tag + ".</summary>\n    public static Rendered<" + type + ", TModel> " + cls + listener.host + "<TModel>(this " + helper + "<TModel> html, ReactivePlan<TModel> plan, string id)\n        => plan.Render<" + type + ">(id, FieldMarkup.Html(TextMarkup.Listener(id)));");
  }
  for (const task of work) {
    const factory = elementName(task.tag) + eventName(task.event) + "Work";
    const target = "NativeWebEventWork<" + task.payload + ">";
    methods.push("    /// <summary>Registers a promise with " + task.event + " and exposes its typed event to a reactive handler.</summary>\n    public static Rendered<" + target + ", TModel> " + factory + "<TModel>(this " + helper + "<TModel> html, ReactivePlan<TModel> plan, string id, string sourceId)\n        => plan.Render<" + target + ">(id, FieldMarkup.Html(TextMarkup.Work(id, sourceId, " + JSON.stringify(task.event) + ")));");
  }
  const imports = core ? "using Alis.Reactive.RenderingAndDelivery;\nusing Microsoft.AspNetCore.Html;\nusing Microsoft.AspNetCore.Mvc.Rendering;" : "using System.Web;\nusing System.Web.Mvc;\nusing Alis.Reactive.RenderingAndDelivery;";
  return "#if " + (core ? "NET10_0_OR_GREATER" : "NET48") + "\nusing System;\n" + imports + "\n\n" + ns + "\n\n" + types.join("\n\n") + "\n\n/// <summary>The Razor helpers for the " + family.name + " entry.</summary>\npublic static class " + elementName("ui-" + family.name) + "Elements\n{\n" + methods.join("\n\n") + "\n}\n#endif\n";
}

export function generate(family: Family, installed: Catalog, sdk: SdkTypes, runtime: Runtime, targets: ReadonlyMap<string, ReadonlySet<string>>, recipe?: Recipe) {
  const rows: Row[] = [];
  const files = new Map<string, string>();
  if (recipe !== undefined) {
    verify(recipe, installed);
    for (const [file, source] of render(recipe)) files.set(file, source.replace("public sealed class " + recipe.type + " :", "public sealed partial class " + recipe.type + " :"));
  }
  const graph = composition(family, installed, targets);
  const work: WorkEvent[] = [];
  const listeners: Listener[] = [];
  const declarations = family.tags.map(tag => {
    const value = installed.get(tag);
    if (value === undefined) throw new Error("Missing " + tag);
    return body(tag, value, sdk, rows, runtime, family, graph.get(tag) ?? new Set(), work, listeners);
  });
  const name = elementName("ui-" + family.name) + "Elements";
  const source = declarations.join("\n\n");
  const imports = ["using System;", ...((source.includes("JsonStringEnum") || source.includes("JsonPropertyName")) ? ["using System.Text.Json.Serialization;"] : []),
    ...(source.includes("Property<") || source.includes("ReadOnly<") || source.includes("MethodResult<") || source.includes(" : JsObject") || source.includes("Callback<") ? ["using Alis.Reactive.Declarations;"] : []),
    ...(source.includes("Arg<") || source.includes("TypedSource<") ? ["using Alis.Reactive.ValuesAndSources;"] : []), ...(source.includes("ComponentVendor") ? ["using Alis.Reactive.Vendors;"] : [])];
  files.set(name + ".cs", imports.join("\n") + "\n\n" + ns + "\n\n" + source + "\n");
  files.set(name + ".Net10.cs", hostSource(family, true, graph, work, listeners));
  files.set(name + ".Net48.cs", hostSource(family, false, graph, work, listeners));
  return { files, rows };
}
