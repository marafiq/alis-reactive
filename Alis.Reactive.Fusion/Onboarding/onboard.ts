import { existsSync, readFileSync } from "node:fs";
import path from "node:path";
import { buildFusion, restoreFusion } from "./build.ts";
import { contractTable } from "./contract.ts";
import { writeDeclaration } from "./declaration-file.ts";
import { coverage, declaration } from "./emit.ts";
import { sliceOf, type Slice, type SliceFacts } from "./facts.ts";
import { generate } from "./generate.ts";
import { loadedEj2 } from "./page.ts";
import { readRecord } from "./record.ts";
import { probeSlice } from "./probe.ts";
import { publishPublicApi } from "./publicapi.ts";
import { exitCode, lines, placeBuildErrors, type Census, type Outcome, type Placed, type Refused } from "./report.ts";
import { repository } from "./repository.ts";
import type { ContractTable } from "./table.ts";
import { takeOffUnenforced } from "./unenforced.ts";

type Mode = "probe" | "records";

export interface Script {
  readonly script: string;
  readonly facts: SliceFacts;
}

export function modeOf(args: readonly string[]): Mode {
  if (args.length === 0) return "probe";
  if (args.length === 1 && args[0] === "--from-records") return "records";
  throw new Error("usage: node <slice script or onboard-all.ts> [--from-records], given " + args.join(" "));
}

export function pinnedEj2(): string {
  const manifest = JSON.parse(readFileSync(path.join(repository, "package.json"), "utf8")) as { readonly devDependencies: Readonly<Record<string, string>> };
  const pinned = manifest.devDependencies["@syncfusion/ej2"];
  if (pinned === undefined) throw new Error("package.json pins no @syncfusion/ej2");
  return pinned;
}

export function unpinnedOutcomes(loaded: readonly (Slice | Refused)[], installed: string, pinned: string): readonly Outcome[] | null {
  if (installed === pinned) return null;
  const reason = "EJ2 " + installed + " is installed and EJ2 is pinned at " + pinned + "; run npm ci to install the pinned one";
  return loaded.map((entry): Outcome => (entry.kind === "slice" ? { kind: "refused", slice: entry.name, reason } : entry));
}

async function onboardSlice(slice: Slice, mode: Mode, model: ContractTable, pinned: string): Promise<Outcome> {
  const config = slice.config;
  const record = path.join(slice.folder, slice.name + ".probe.tsv");
  if (config.handPart !== undefined && !existsSync(path.join(slice.folder, config.handPart))) return { kind: "refused", slice: slice.name, reason: "its hand part " + config.handPart + " is no file of its folder" };
  try {
    if (mode === "probe") await probeSlice(config, slice.folder, model);
    if (!existsSync(record)) return { kind: "refused", slice: slice.name, reason: "it has no record; run its slice script to probe it" };
    const result = generate(model, config, readRecord(readFileSync(record, "utf8"), pinned));
    writeDeclaration(slice, declaration(result), coverage(result));
    const doors = result.verdicts.filter((verdict) => verdict.kind !== "skip").length;
    const skipped = result.verdicts.filter((verdict) => verdict.kind === "skip").length;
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
  const pinned = pinnedEj2();
  const unpinned = unpinnedOutcomes(loaded, loadedEj2, pinned);
  if (unpinned !== null) return { outcomes: unpinned, unplaced: [] };
  restoreFusion();
  const model = contractTable();
  const outcomes: Outcome[] = [];
  for (const entry of loaded) outcomes.push(entry.kind === "slice" ? await onboardSlice(entry, mode, model, pinned) : entry);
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
