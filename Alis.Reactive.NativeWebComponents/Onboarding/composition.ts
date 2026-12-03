import { readFileSync, readdirSync } from "node:fs";
import path from "node:path";
import ts from "typescript";
import { elementName, pascal } from "./catalog.ts";
import type { Family } from "./catalog.ts";
import type { Catalog } from "./contract.ts";

export function nativeTargets(folder: string): ReadonlyMap<string, ReadonlySet<string>> {
  const targets = new Map<string, Set<string>>();
  for (const file of readdirSync(folder).filter(name => name.endsWith(".js")).sort()) {
    const source = ts.createSourceFile(file, readFileSync(path.join(folder, file), "utf8"), ts.ScriptTarget.Latest, true, ts.ScriptKind.JS);
    const imported = new Map<string, string>();
    for (const statement of source.statements) {
      if (!ts.isImportDeclaration(statement) || !ts.isStringLiteral(statement.moduleSpecifier) || statement.moduleSpecifier.text !== "./define-element.js") continue;
      const bindings = statement.importClause?.namedBindings;
      if (bindings !== undefined && ts.isNamedImports(bindings)) for (const element of bindings.elements) imported.set(element.name.text, element.propertyName?.text ?? element.name.text);
    }
    function visit(node: ts.Node): void {
      if (ts.isObjectLiteralExpression(node)) {
        const fields = new Map(node.properties.filter(ts.isPropertyAssignment).map(field => [field.name.getText(source), field.initializer]));
        const tag = fields.get("tag");
        const target = fields.get("target");
        if (tag !== undefined && ts.isStringLiteral(tag) && target !== undefined) {
          const children = targets.get(tag.text) ?? new Set<string>();
          if (ts.isIdentifier(target) && imported.get(target.text) === "wrappedButton") { children.add("button"); children.add("a"); }
          if (ts.isCallExpression(target) && ts.isIdentifier(target.expression) && imported.get(target.expression.text) === "wrappedChild") {
            const selector = target.arguments[0];
            if (selector !== undefined && ts.isStringLiteral(selector) && ["input", "textarea", "img"].includes(selector.text)) children.add(selector.text);
          }
          targets.set(tag.text, children);
        }
      }
      ts.forEachChild(node, visit);
    }
    visit(source);
  }
  return targets;
}

export function composition(family: Family, catalog: Catalog, targets: ReadonlyMap<string, ReadonlySet<string>>): ReadonlyMap<string, ReadonlySet<string>> {
  const children = new Map(family.tags.map(tag => [tag, new Set(targets.get(tag))]));
  for (const tag of family.tags) {
    const description = catalog.get(tag)?.["description"];
    if (typeof description !== "string") continue;
    for (const match of description.matchAll(/\x60\x60\x60text\r?\n([\s\S]*?)\r?\n\x60\x60\x60/g)) {
      const lines = (match[1] ?? "").split(/\r?\n/);
      const root = lines.shift();
      if (root === undefined || !family.tags.includes(root)) continue;
      const parents = [root];
      for (const line of lines) {
        if (line === "") continue;
        if (family.tags.includes(line)) { parents.splice(0, parents.length, line); continue; }
        const row = /^((?:│ {3}| {4})*)[├└]── ([\w-]+)$/.exec(line);
        if (row?.[1] === undefined || row[2] === undefined) throw new Error("Unrecognized composition in " + tag + ": " + line);
        const depth = row[1].length / 4;
        const parent = parents[depth];
        if (parent === undefined) throw new Error("Missing composition parent in " + tag);
        const list = children.get(parent) ?? new Set<string>();
        list.add(row[2]);
        children.set(parent, list);
        parents.splice(depth + 1, parents.length, row[2]);
      }
    }
  }
  return children;
}

export function childBuilders(tag: string, family: Family, children: ReadonlySet<string>) {
  const owner = elementName(tag) + "Markup";
  return [...children].filter(child => family.tags.includes(child)).sort().map(child => {
    const prefix = "ui-" + family.name + "-";
    const method = pascal(child.startsWith(prefix) ? child.slice(prefix.length) : child.slice(3));
    const type = elementName(child) + "Markup";
    return "    /// <summary>Appends a " + child + " in the documented composition.</summary>\n    public " + owner + " " + method + "(Action<" + type + "> configure)\n    {\n        var part = new " + type + "();\n        configure(part);\n        Markup.Child(part.Markup.Render());\n        return this;\n    }";
  });
}

export function nativeChildren(tag: string, children: ReadonlySet<string>, content: string): string {
  const owner = elementName(tag) + "Markup";
  const methods: string[] = [];
  function emit(method: string, args: string, markup: string) {
    methods.push("    /// <summary>Appends the native " + method + " child used by this part.</summary>\n    public " + owner + " " + method + "(" + args + ")\n    {\n        Markup.Child(" + markup + ");\n        return this;\n    }");
  }
  for (const child of [...children].filter(name => !name.startsWith("ui-")).sort()) {
    const encoded = (variable: string) => "{TextMarkup.Encode(" + variable + ")}";
    if (child === "button") {
      emit("Button", "string text", '$"<button type=\\"button\\">' + encoded("text") + '</button>"');
      emit("Button", content + " content", '$"<button type=\\"button\\">{FieldMarkup.Child(content)}</button>"');
    } else if (child === "template" || child === "h3") {
      emit(child === "h3" ? "Heading" : "Template", content + " content", '$"<' + child + '>{FieldMarkup.Child(content)}</' + child + '>"');
    } else if (child === "input") emit("Input", "string label", '$"<input aria-label=\\"' + encoded("label") + '\\" />"');
    else if (child === "textarea") emit("TextArea", "string label, string value", '$"<textarea aria-label=\\"' + encoded("label") + '\\">' + encoded("value") + '</textarea>"');
    else if (child === "a") emit("Link", "Uri href, string text", '$"<a href=\\"{TextMarkup.Url(href)}\\">' + encoded("text") + '</a>"');
    else if (child === "img") emit("Image", "Uri source, string alternative", '$"<img src=\\"{TextMarkup.Url(source)}\\" alt=\\"' + encoded("alternative") + '\\" />"');
    else if (child === "time") emit("Time", "string dateTime, string text", '$"<time datetime=\\"' + encoded("dateTime") + '\\">' + encoded("text") + '</time>"');
    else throw new Error("Unrecognized native child of " + tag + ": " + child);
  }
  return methods.join("\n\n");
}
