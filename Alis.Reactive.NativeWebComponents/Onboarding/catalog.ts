import { object } from "./contract.ts";

export interface Family {
  readonly name: string;
  readonly entry: string;
  readonly tags: readonly string[];
}

export function list(value: unknown, location: string): readonly Record<string, unknown>[] {
  if (!Array.isArray(value)) throw new Error("Expected an array at " + location);
  return value.map(object);
}

export function word(value: unknown, location: string): string {
  if (typeof value !== "string" || value.length === 0) throw new Error("Missing " + location);
  return value;
}

export function discover(manifest: unknown, exports: unknown): readonly Family[] {
  const entries = Object.entries(object(exports));
  return list(object(manifest)["modules"], "modules").map(module => {
    const file = "./" + word(module["path"], "module.path");
    const keys = entries.filter(([, target]) => typeof target === "object" && target !== null && object(target)["default"] === file);
    const entry = keys[0]?.[0];
    if (keys.length !== 1 || entry === undefined || !/^\.\/[\w-]+$/.test(entry)) throw new Error("Expected one package export for " + file);
    const tags = list(module["declarations"], file).map(tag => word(tag["tagName"], "tagName")).sort();
    return { name: entry.slice(2), entry: "@ui-sdk/web/" + entry.slice(2), tags };
  }).sort((left, right) => left.name.localeCompare(right.name, "en"));
}

export function choose(families: readonly Family[], name?: string): readonly Family[] {
  if (name === undefined) return families;
  const matches = families.filter(family => family.name === name || family.tags.includes(name));
  if (matches.length !== 1) throw new Error("Unknown or ambiguous UI SDK entry or tag: " + name);
  return matches;
}

export function pascal(name: string): string {
  const result = name.split(/[^A-Za-z0-9]+/).filter(Boolean).map(part => part.charAt(0).toUpperCase() + part.slice(1)).join("");
  if (result === "") throw new Error("No identifier for " + name);
  return /^\d/.test(result) ? "Value" + result : result;
}

export function elementName(tag: string): string {
  return "NativeWeb" + pascal(tag.slice(3).replace(/^textarea(?=-|$)/, "text-area"));
}

export function doc(value: unknown, fallback: string): string {
  const first = typeof value === "string" ? value.split("\n")[0]?.trim() : undefined;
  const sentence = first === undefined || first === "" ? fallback : first;
  return "/// <summary>" + sentence.replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;") + "</summary>";
}
