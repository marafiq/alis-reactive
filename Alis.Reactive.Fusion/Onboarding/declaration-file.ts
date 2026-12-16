import { writeFileSync } from "node:fs";
import path from "node:path";
import type { Slice } from "./facts.ts";

export function writeDeclaration(slice: Slice, declaration: string, coverage: string): void {
  writeFileSync(path.join(slice.folder, slice.name + ".cs"), declaration);
  writeFileSync(path.join(slice.folder, slice.name + ".coverage.tsv"), coverage);
}
