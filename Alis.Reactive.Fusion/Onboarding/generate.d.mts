import type { SliceConfig } from "./facts.ts";
import type { ProbeRecord } from "./observed.mjs";
import type { ContractTable } from "./table.mjs";

export interface Generated {
  readonly coverage: readonly (readonly string[])[];
  readonly classes: readonly unknown[];
  readonly enums: readonly unknown[];
}

export function generate(model: ContractTable, config: SliceConfig, probe: ProbeRecord): Generated;
