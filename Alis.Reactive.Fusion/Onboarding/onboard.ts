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

const SIDE_BY_SIDE = 8;

function reasonOf(error: unknown): string {
  return error instanceof Error ? error.message : String(error);
}

function secondsSince(start: number): string {
  return ((performance.now() - start) / 1000).toFixed(1) + " s";
}

async function timed<T>(step: string, work: () => T | Promise<T>): Promise<T> {
  const start = performance.now();
  const result = await work();
  console.error(step + ": " + secondsSince(start));
  return result;
}

export function pagesAtOnce(slices: number, width: number): number {
  return Math.max(1, Math.floor(width / slices));
}

export async function sideBySide<T, R>(items: readonly T[], width: number, work: (item: T) => Promise<R>): Promise<readonly R[]> {
  const queue = items.map((item, index) => ({ item, index }));
  const results: R[] = [];
  const lane = async (): Promise<void> => {
    for (let next = queue.shift(); next !== undefined; next = queue.shift()) results[next.index] = await work(next.item);
  };
  await Promise.all(Array.from({ length: Math.min(width, items.length) }, lane));
  return results;
}

function handPartRefusal(slice: Slice): Refused | null {
  const part = slice.config.handPart;
  if (part === undefined || existsSync(path.join(slice.folder, part))) return null;
  return { kind: "refused", slice: slice.name, reason: "its hand part " + part + " is no file of its folder" };
}

async function probed(slice: Slice, model: ContractTable, width: number): Promise<Refused | null> {
  const start = performance.now();
  try {
    await probeSlice(slice.config, slice.folder, model, width);
    return null;
  } catch (error) {
    return { kind: "refused", slice: slice.name, reason: reasonOf(error) };
  } finally {
    console.error("probe " + slice.name + ": " + secondsSince(start));
  }
}

function generated(slice: Slice, model: ContractTable, pinned: string): Outcome {
  const record = path.join(slice.folder, slice.name + ".probe.tsv");
  if (!existsSync(record)) return { kind: "refused", slice: slice.name, reason: "it has no record; run its slice script to probe it" };
  try {
    const result = generate(model, slice.config, readRecord(readFileSync(record, "utf8"), pinned));
    writeDeclaration(slice, declaration(result), coverage(result));
    const doors = result.verdicts.filter((verdict) => verdict.kind !== "skip").length;
    const skipped = result.verdicts.filter((verdict) => verdict.kind === "skip").length;
    return {
      kind: "onboarded",
      slice: slice.name,
      summary: slice.name + ": " + String(doors) + " doors, " + String(skipped) + " skipped, " + String(result.classes.length) + " nested classes, " + String(result.enums.length) + " enums",
    };
  } catch (error) {
    return { kind: "refused", slice: slice.name, reason: reasonOf(error) };
  }
}

async function probeRefusals(slices: readonly Slice[], mode: Mode, model: ContractTable): Promise<ReadonlyMap<string, Refused>> {
  if (mode === "records") return new Map();
  const order = slices.toSorted((left, right) => Object.keys(right.config.gestures).length - Object.keys(left.config.gestures).length);
  const pages = pagesAtOnce(slices.length, SIDE_BY_SIDE);
  console.error("probe: " + String(slices.length) + " slices, at most " + String(SIDE_BY_SIDE) + " side by side, the slice with the most gestures first, " + String(pages) + " of each slice's pages at once");
  const refusals = await timed("probe", () => sideBySide(order, SIDE_BY_SIDE, (slice) => probed(slice, model, pages)));
  return new Map(refusals.filter((refusal) => refusal !== null).map((refusal) => [refusal.slice, refusal]));
}

async function outcomesOf(scripts: readonly Script[], mode: Mode): Promise<Placed> {
  const loaded = scripts.map(({ script, facts }) => sliceOf(script, facts));
  const slices = loaded.filter((entry) => entry.kind === "slice");
  if (slices.length === 0) return { outcomes: loaded.filter((entry) => entry.kind === "refused"), unplaced: [] };
  const pinned = pinnedEj2();
  const unpinned = unpinnedOutcomes(loaded, loadedEj2, pinned);
  if (unpinned !== null) return { outcomes: unpinned, unplaced: [] };
  await timed("restore", restoreFusion);
  const model = await timed("contract", contractTable);
  const ready = loaded.map((entry) => (entry.kind === "slice" ? (handPartRefusal(entry) ?? entry) : entry));
  const refused = await probeRefusals(
    ready.filter((entry) => entry.kind === "slice"),
    mode,
    model,
  );
  const outcomes = await timed("generation", () => ready.map((entry): Outcome => (entry.kind === "slice" ? (refused.get(entry.name) ?? generated(entry, model, pinned)) : entry)));
  const onboarded = slices.filter((slice) => outcomes.some((outcome) => outcome.kind === "onboarded" && outcome.slice === slice.name));
  if (onboarded.length === 0) return { outcomes, unplaced: [] };
  const silent = await timed("public API", () => {
    takeOffUnenforced(onboarded.map((slice) => slice.name));
    return publishPublicApi(onboarded);
  });
  const published = outcomes.map((outcome): Outcome =>
    outcome.kind === "onboarded" && silent.includes(outcome.slice) ? { kind: "refused", slice: outcome.slice, reason: "dotnet format wrote no public API line for it" } : outcome,
  );
  return placeBuildErrors(published, await timed("build", buildFusion));
}

export async function onboard(scripts: readonly Script[], mode: Mode, census: Census): Promise<void> {
  const placed = await outcomesOf(scripts, mode);
  for (const line of lines(placed, census)) console.log(line);
  process.exitCode = exitCode(placed);
}
