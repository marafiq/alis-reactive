import type { SliceConfig } from "./facts.ts";
import type { ContractTable } from "./table.mjs";

export function probeSlice(config: SliceConfig, folder: string, model: ContractTable): Promise<string>;
