import type { SliceConfig, SliceFacts } from "./facts.ts";
import type { ProbeRecord } from "./record.ts";
import type { ContractTable, TableMember } from "./table.mjs";

export type GenerateConfig = Omit<SliceConfig, "input"> & { readonly input?: SliceFacts["input"] | null };

export interface Generated {
  readonly coverage: readonly (readonly string[])[];
  readonly classes: readonly { readonly module: string; readonly mirror: string }[];
  readonly enums: readonly unknown[];
}

export interface Listened {
  readonly member: TableMember;
  readonly target: { readonly module: string; readonly mirror: string; readonly named: boolean };
}

export function generate(model: ContractTable, config: GenerateConfig, probe?: ProbeRecord): Generated;

export function listened(model: ContractTable, config: SliceConfig): { readonly events: readonly (Listened & { readonly answers: boolean })[]; readonly templates: readonly Listened[] };
