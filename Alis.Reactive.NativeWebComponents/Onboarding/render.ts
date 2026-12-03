import { readFileSync } from "node:fs";
import type { Recipe } from "./contract.ts";

function template(name: string): string {
  return readFileSync(new URL("./templates/" + name + ".tmpl", import.meta.url), "utf8");
}

export function fill(source: string, tokens: Readonly<Record<string, string>>): string {
  return source.replace(/__([A-Z_]+)__/g, (_, key: string) => {
    const text = tokens[key];
    if (text === undefined) throw new Error("Unknown template token " + key);
    return text;
  });
}

const resize = `    internal bool Resizes { get; private set; }

    /// <summary>Adjusts the height to fit the entered text.</summary>
    public NativeWebTextAreaBuilder AutoResize(bool enabled = true)
    {
        Resizes = enabled;
        return this;
    }
`;

export function render(recipe: Recipe): ReadonlyMap<string, string> {
  const { name, type } = recipe;
  const text = name === "input" || name === "textarea";
  const properties: Readonly<Record<string, string>> = { switch: "Checked", toggle: "Pressed", pagination: "Page" };
  const property = properties[name];
  const tokens: Record<string, string> = {
    TYPE: type, TAG: "ui-" + name, NOUN: name, MULTILINE: String(name === "textarea"),
    OPTIONS: name === "textarea" ? resize : "", ATTRIBUTES: name === "textarea" ? 'builder.Resizes ? " auto-resize" : ""' : '""',
  };
  if (property !== undefined) {
    tokens["PROPERTY"] = property;
    tokens["VALUE"] = name === "pagination" ? "int" : "bool";
    tokens["EVENT"] = property.toLowerCase() + "change";
  }
  const body = text ? "text" : property !== undefined ? "value" : name;
  const outputs = new Map([[type + ".cs", fill(template(body + ".cs"), tokens)]]);
  for (const host of ["Net10", "Net48"]) {
    const core = host === "Net10";
    const system = text || name === "select" ? ["System", "System.Linq.Expressions"] : name === "pagination" ? ["System"] : [];
    const hostNamespace = core ? "Microsoft.AspNetCore.Mvc.Rendering" : "System.Web.Mvc";
    const namespaces = [...system, ...(core ? [] : [hostNamespace]), "Alis.Reactive.RenderingAndDelivery", ...(core ? [hostNamespace] : [])];
    if (!text) namespaces.push("static Alis.Reactive.NativeWebComponents.Components.TextMarkup");
    const hostTokens = { ...tokens, HELPER: core ? "IHtmlHelper" : "HtmlHelper", TARGET: core ? "NET10_0_OR_GREATER" : "NET48",
      USINGS: namespaces.map(value => "using " + value + ";").join("\n") };
    const methods = fill(template((text ? "text" : name) + ".render").trimEnd(), hostTokens);
    const source = fill(template("render.cs"), { ...hostTokens, METHODS: methods });
    outputs.set(type + "Render." + host + ".cs", source);
  }
  return outputs;
}
