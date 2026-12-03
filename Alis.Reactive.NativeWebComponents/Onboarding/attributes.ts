import { object } from "./contract.ts";
import { doc, pascal, word } from "./catalog.ts";

export function attributes(owner: string, declared: readonly Record<string, unknown>[]) {
  const methods: string[] = [];
  const enums: string[] = [];
  const builder = owner + "Markup";
  for (const attribute of declared) {
    const name = word(attribute["name"], owner + " attribute name");
    if (!/^[a-z][a-z0-9-]*$/.test(name)) throw new Error("Invalid attribute " + name);
    const type = word(object(attribute["type"])["text"], name + " type");
    const key = JSON.stringify(name);
    const method = pascal(name);
    const summary = doc(attribute["description"], "Sets the " + name + " attribute.");
    function emit(parameter: string, body: string, suffix = "") {
      methods.push("    " + summary + "\n    public " + builder + " " + method + suffix + "(" + parameter + ")\n    {\n        " + body + ";\n        return this;\n    }");
    }
    const parts = type.split(/\s*\|\s*/);
    const labels: string[] = [];
    for (const part of parts) {
      if (part === "string") emit("string value", "Markup.Set(" + key + ", value)");
      else if (part === "boolean") emit("bool value", "Markup." + (name === "disabled" || name === "required" ? "Presence" : "Boolean") + "(" + key + ", value)");
      else if (part === "number") emit("double value", "Markup.Number(" + key + ", value)");
      else if (/^"[^"]+"$/.test(part)) labels.push(part.slice(1,-1));
      else if (part === "false" || part === "true") labels.push(part);
      else if (/^`\$\{number\}(px|rem|%)`$/.test(part)) {
        const unit = part.slice("`${number}".length, -1);
        emit("double value", "Markup.Number(" + key + ", value, " + JSON.stringify(unit) + ")", unit === "%" ? "Percent" : pascal(unit));
      } else throw new Error(owner + "." + name + " has unrecognized attribute encoding " + type);
    }
    if ((labels.length > 0) && !parts.includes("string")) {
      const enumName = owner + method + "Option";
      const members = labels.map(label => "    " + doc(label, label) + "\n    " + pascal(label)).join(",\n");
      enums.push(doc("Values for " + name + ".", name) + "\npublic enum " + enumName + "\n{\n" + members + "\n}");
      const cases = labels.map(label => "            " + enumName + "." + pascal(label) + " => " + JSON.stringify(label) + ",").join("\n");
      emit(enumName + " value", "Markup.Set(" + key + ", value switch\n        {\n" + cases + "\n            _ => throw new ArgumentOutOfRangeException(nameof(value))\n        })");
    }
  }
  return { methods: methods.join("\n\n"), enums };
}
