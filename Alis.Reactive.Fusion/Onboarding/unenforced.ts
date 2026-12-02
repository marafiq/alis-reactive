import { readFileSync, writeFileSync } from "node:fs";
import { editorconfig } from "./repository.ts";

const opening = "[FusionComponents/";
const closing = "/**.cs]";

export function withoutSlices(text: string, slices: readonly string[]): string {
  const lines = text.split("\n");
  const at = lines.findIndex((line) => line.startsWith(opening) && line.endsWith(closing));
  const header = lines[at];
  if (header === undefined) return text;
  const inner = header.slice(opening.length, header.length - closing.length);
  const listed = inner.startsWith("{") && inner.endsWith("}") ? inner.slice(1, inner.length - 1).split(",") : [inner];
  const names = listed.filter((name) => !slices.includes(name));
  const glob = names.length > 1 ? "{" + names.join(",") + "}" : names.join("");
  if (names.length > 0) return [...lines.slice(0, at), opening + glob + closing, ...lines.slice(at + 1)].join("\n");
  const blank = lines.findIndex((line, index) => index > at && line === "");
  return [...lines.slice(0, at), ...lines.slice(blank < 0 ? lines.length : blank + 1)].join("\n");
}

export function takeOffUnenforced(slices: readonly string[]): void {
  writeFileSync(editorconfig, withoutSlices(readFileSync(editorconfig, "utf8"), slices));
}
