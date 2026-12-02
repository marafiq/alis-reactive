import type { SliceConfig } from "./facts.ts";
import type { Generated } from "./generate.mjs";

export function render(result: Generated, config: SliceConfig): string;

export function coverage(result: Generated): string;
