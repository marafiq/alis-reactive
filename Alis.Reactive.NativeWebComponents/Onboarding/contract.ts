export type Section = "members" | "attributes" | "events";
export type Surface = Partial<Readonly<Record<Section, Readonly<Record<string, string>>>>>;
export type Catalog = ReadonlyMap<string, Record<string, unknown>>;
export interface Recipe {
  readonly name: string;
  readonly type: string;
  readonly contracts: Readonly<Record<string, Surface>>;
}

export function object(value: unknown): Record<string, unknown> {
  if (value === null || typeof value !== "object" || Array.isArray(value)) throw new Error("Expected a JSON object.");
  return value as Record<string, unknown>;
}

function array(value: unknown, location: string): readonly unknown[] {
  if (!Array.isArray(value)) throw new Error("Expected an array at " + location);
  return value;
}

export function catalog(manifest: unknown): Catalog {
  const result = new Map<string, Record<string, unknown>>();
  for (const module of array(object(manifest)["modules"], "modules")) {
    for (const declaration of array(object(module)["declarations"], "declarations")) {
      const element = object(declaration);
      const tag = element["tagName"];
      if (typeof tag !== "string" || !tag.startsWith("ui-") || result.has(tag)) {
        throw new Error("Invalid or duplicate custom element " + String(tag));
      }
      result.set(tag, element);
    }
  }
  if (result.size === 0) throw new Error("The installed catalog has no elements.");
  return result;
}

export function verify(recipe: Recipe, installed: Catalog): void {
  for (const [tag, surface] of Object.entries(recipe.contracts)) {
    const declaration = installed.get(tag);
    if (declaration === undefined) throw new Error(recipe.name + " requires element " + tag);
    for (const section of ["members", "attributes", "events"] as const) {
      for (const [name, expected] of Object.entries(surface[section] ?? {})) {
        const identity = tag + "." + section + "." + name;
        const matches = array(declaration[section], tag + "." + section).map(object).filter(entry => entry["name"] === name);
        const member = matches[0];
        if (matches.length !== 1 || member === undefined) throw new Error(identity + " must occur exactly once");
        const actual = object(member["type"])["text"];
        if (typeof actual !== "string" || actual.replace(/\s+/g, " ").trim() !== expected.replace(/\s+/g, " ").trim()) {
          throw new Error(identity + " expected " + expected + ", found " + String(actual));
        }
      }
    }
  }
}
