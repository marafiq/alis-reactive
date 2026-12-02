import { existsSync, readFileSync } from "node:fs";
import path from "node:path";
import { buildFusion } from "./build.ts";
import { contractTable } from "./contract.ts";
import { writeDeclaration } from "./declaration-file.ts";
import { sliceOf, type Slice, type SliceConfig, type SliceFacts } from "./facts.ts";
import { generate } from "./generate.mjs";
import { readProbe } from "./observed.mjs";
import { probeSlice } from "./probe.mjs";
import { publishPublicApi } from "./publicapi.ts";
import { coverage, render } from "./render.mjs";
import type { ContractTable } from "./table.mjs";
import { exitCode, lines, placeBuildErrors, type Census, type Outcome, type Placed } from "./report.ts";
import { takeOffUnenforced } from "./unenforced.ts";

export type Mode = "probe" | "records";

export interface Script {
  readonly script: string;
  readonly facts: SliceFacts;
}

export function modeOf(args: readonly string[]): Mode {
  if (args.length === 0) return "probe";
  if (args.length === 1 && args[0] === "--from-records") return "records";
  throw new Error("usage: node <slice script or onboard-all.ts> [--from-records], given " + args.join(" "));
}

async function onboardSlice(slice: Slice, mode: Mode, model: ContractTable): Promise<Outcome> {
  const config: SliceConfig = { ...slice.facts, slice: slice.name };
  const record = path.join(slice.folder, slice.name + ".probe.tsv");
  try {
    if (mode === "probe") await probeSlice(config, slice.folder, model);
    if (!existsSync(record)) return { kind: "refused", slice: slice.name, reason: "it has no record; run its slice script to probe it" };
    const result = generate(model, config, readProbe(readFileSync(record, "utf8")));
    writeDeclaration(slice, render(result, config), coverage(result));
    const doors = result.coverage.filter((row) => row[2] === "door").length;
    const skipped = result.coverage.filter((row) => row[2] === "skip").length;
    return {
      kind: "onboarded",
      slice: slice.name,
      summary: slice.name + ": " + String(doors) + " doors, " + String(skipped) + " skipped, " + String(result.classes.length) + " nested classes, " + String(result.enums.length) + " enums",
    };
  } catch (error) {
    return { kind: "refused", slice: slice.name, reason: error instanceof Error ? error.message : String(error) };
  }
}

async function outcomesOf(scripts: readonly Script[], mode: Mode): Promise<Placed> {
  const loaded = scripts.map(({ script, facts }) => sliceOf(script, facts));
  const slices = loaded.filter((entry) => entry.kind === "slice");
  if (slices.length === 0) return { outcomes: loaded.filter((entry) => entry.kind === "refused"), unplaced: [] };
  const model = contractTable();
  const outcomes: Outcome[] = [];
  for (const entry of loaded) outcomes.push(entry.kind === "slice" ? await onboardSlice(entry, mode, model) : entry);
  const onboarded = slices.filter((slice) => outcomes.some((outcome) => outcome.kind === "onboarded" && outcome.slice === slice.name));
  if (onboarded.length === 0) return { outcomes, unplaced: [] };
  takeOffUnenforced(onboarded.map((slice) => slice.name));
  const silent = publishPublicApi(onboarded);
  const published = outcomes.map((outcome): Outcome =>
    outcome.kind === "onboarded" && silent.includes(outcome.slice) ? { kind: "refused", slice: outcome.slice, reason: "dotnet format wrote no public API line for it" } : outcome,
  );
  return placeBuildErrors(published, buildFusion());
}

export async function onboard(scripts: readonly Script[], mode: Mode, census: Census): Promise<void> {
  const placed = await outcomesOf(scripts, mode);
  for (const line of lines(placed, census)) console.log(line);
  process.exitCode = exitCode(placed);
}
