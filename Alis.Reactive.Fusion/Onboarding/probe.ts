import { writeFileSync } from "node:fs";
import path from "node:path";
import { errors, type Browser, type Page } from "playwright-core";
import { answeredKeys, answeredNulls, fluentAnswers, fluentChecks, misstatedLiterals, returnedMembers, returnsProblems, scalarCalls, takenNulls } from "./checks.ts";
import type { Described } from "./describe.ts";
import type { Probe, SliceConfig } from "./facts.ts";
import { generate } from "./generate.ts";
import { launch, loadedEj2, openPage, type Hearing, type PageSetup } from "./page.ts";
import { filesProblems, recordRows, takesNullProblems, unraisedProblems, type Call, type Target, type Watched } from "./record.ts";
import { listened, scenesOf, type Scene } from "./scenes.ts";
import { SETTLE } from "./settle.ts";
import { membersOf, typeId, type ContractTable } from "./table.ts";

interface WatchEntry extends Watched {
  readonly hearing: Hearing;
  readonly alone: boolean;
}

interface Listened {
  readonly events: readonly { readonly member: { readonly name: string }; readonly target: Target; readonly answers: boolean }[];
  readonly templates: readonly { readonly member: { readonly name: string }; readonly target: Target }[];
}

export function probedAlone(watched: readonly WatchEntry[], unraisable: Readonly<Record<string, string>>): readonly WatchEntry[] {
  return watched.filter((entry) => entry.alone && !Object.hasOwn(unraisable, entry.name));
}

export function watchedOf(found: Listened, inPlace: readonly string[]): readonly WatchEntry[] {
  return [
    ...found.events.map((entry): WatchEntry => ({ name: entry.member.name, target: entry.target, hearing: "assigned", alone: entry.answers || inPlace.includes(entry.member.name) })),
    ...found.templates.map((entry): WatchEntry => ({ name: entry.member.name, target: entry.target, hearing: "option", alone: true })),
  ];
}

interface Run {
  readonly found: readonly Call[];
  readonly reads: readonly Described[];
  readonly answers: readonly (readonly [string, readonly string[]])[];
  readonly answersNull: readonly string[];
}

const notShown = "a gesture asked the box of an element the page does not show";

export function probeOf(page: Page): Probe {
  return {
    seen: (event) => page.waitForFunction((wanted) => !window.probeWatching.includes(wanted) || window.probeSeen.some((call) => call.name === wanted), event),
    call: async (method, ...values) => {
      await page.evaluate(
        async ([name, args]) => {
          const instance = window.probeInstance;
          if (instance === undefined) throw new Error("the probe page holds no component");
          const member = instance[name] as (...values: readonly unknown[]) => unknown;
          await member.apply(instance, [...args]);
        },
        [method, values] as const,
      );
    },
    box: async (locator) => {
      try {
        await locator.waitFor({ state: "visible" });
      } catch (error) {
        if (error instanceof errors.TimeoutError) throw new Error(notShown, { cause: error });
        throw error;
      }
      const box = await locator.boundingBox();
      if (box === null) throw new Error(notShown);
      return box;
    },
  };
}

export async function ended(page: Page, gesture: string, settle: () => Promise<void>): Promise<void> {
  try {
    await page.waitForFunction((wanted) => !window.probeWatching.includes(wanted) || window.probeSeen.some((call) => call.name === wanted), gesture, { timeout: SETTLE.bound, polling: SETTLE.poll });
  } catch (error) {
    if (!(error instanceof errors.TimeoutError)) throw error;
  }
  await settle();
}

export function setupOf(config: SliceConfig, scene: Pick<Scene, "options" | "inject">, watching: readonly WatchEntry[]): PageSetup {
  return {
    html: config.html,
    global: config.root.global,
    generic: config.generic,
    options: scene.options,
    inject: scene.inject,
    watching: watching.map((entry) => ({ name: entry.name, hearing: entry.hearing })),
    animated: config.animated === true,
    speech: config.speech ?? null,
    resources: config.resources ?? null,
    source: config.source ?? null,
  };
}

export async function performed(slice: string, gesture: string, act: () => Promise<unknown>, alone: boolean): Promise<boolean> {
  try {
    await act();
  } catch (error) {
    if (alone) return false;
    throw new Error("the gesture " + gesture + " of " + slice + " threw: " + (error instanceof Error ? error.message : String(error)), { cause: error });
  }
  return true;
}

async function run(browser: Browser, config: SliceConfig, errors: string[], watching: readonly WatchEntry[], scene: Scene, stopWhenSeen: boolean, returning: readonly string[], scalars: readonly string[]): Promise<Run> {
  const { page, settle } = await openPage(browser, setupOf(config, scene, watching), errors);
  const answers = stopWhenSeen ? [] : await answeredKeys(page, returning);
  const answersNull = stopWhenSeen ? [] : [...(await answeredNulls(page, scalars))];
  const probe = probeOf(page);
  for (const { name, act } of scene.acts) {
    if (stopWhenSeen && (await page.evaluate(() => window.probeSeen.length)) > 0) break;
    if (!(await performed(config.slice, name, () => act(page, probe), stopWhenSeen))) break;
    await ended(page, name, settle);
    if (!stopWhenSeen) answersNull.push(...(await answeredNulls(page, scalars)));
  }
  const reads: Described[] = [];
  const input = config.input?.value ?? "";
  if (!stopWhenSeen && scene.reads) {
    if (scene.clear) {
      await page.evaluate((name) => {
        const instance = window.probeInstance;
        if (instance === undefined) throw new Error("the probe page holds no component");
        instance[name] = null;
        (instance as { readonly dataBind: () => void }).dataBind();
      }, input);
      await settle();
    }
    reads.push(await page.evaluate((name) => window.probeRead(name), input));
  }
  const found = await page.evaluate(() => window.probeSeen);
  await page.close();
  return { found, reads, answers, answersNull };
}

type Ended<R> = { readonly ok: true; readonly value: R } | { readonly ok: false; readonly error: unknown };

export async function onBrowsers<B, R>(pages: readonly ((browser: B) => Promise<R>)[], width: number, start: () => Promise<B>, stop: (browser: B) => Promise<void>): Promise<readonly R[]> {
  const queue = pages.map((page, index) => ({ page, index }));
  const outcomes: Ended<R>[] = [];
  const lane = async (): Promise<void> => {
    const browser = await start();
    try {
      for (let next = queue.shift(); next !== undefined; next = queue.shift()) {
        try {
          outcomes[next.index] = { ok: true, value: await next.page(browser) };
        } catch (error) {
          outcomes[next.index] = { ok: false, error };
          queue.length = 0;
        }
      }
    } finally {
      await stop(browser);
    }
  };
  const lanes = await Promise.allSettled(Array.from({ length: Math.min(width, pages.length) }, lane));
  const broken = lanes.find((settled) => settled.status === "rejected");
  if (broken !== undefined) throw broken.reason;
  return outcomes.map((outcome) => {
    if (!outcome.ok) throw outcome.error;
    return outcome.value;
  });
}

interface Pages {
  readonly errors: readonly string[];
  readonly runs: readonly Run[];
  readonly taken: readonly string[];
  readonly misstated: readonly string[];
  readonly fluent: readonly (readonly string[])[];
}

function ran(errors: readonly string[], runs: readonly Run[]): Pages {
  return { errors, runs, taken: [], misstated: [], fluent: [] };
}

export async function probeSlice(config: SliceConfig, folder: string, model: ContractTable, width: number): Promise<string> {
  const watched = watchedOf(listened(model, config), Object.keys(config.inPlaceOf ?? {}));
  const checks = fluentChecks(model, config);
  const returned = returnedMembers(model, config);
  const scalars = scalarCalls(generate(model, { ...config, input: null }));
  const input = config.generic === "TValue" ? undefined : config.input;
  const writesNull = input !== undefined && membersOf(model, typeId(model, config.root.module, config.root.name)).find((member) => member.name === input.value)?.writesNull === true;
  const scenes = scenesOf(
    config,
    watched.map((entry) => entry.name),
    writesNull,
  );
  const opening = async (browser: Browser): Promise<Pages> => {
    const errors: string[] = [];
    const { page } = await openPage(browser, setupOf(config, { options: config.options, inject: config.inject ?? [] }, []), errors);
    const answersNull = await answeredNulls(page, scalars);
    const taken = await takenNulls(page, config.takesNull ?? []);
    const misstated = await misstatedLiterals(page, config.literals ?? {});
    const fluent = await fluentAnswers(page, checks);
    await page.close();
    return { errors, runs: [{ found: [], reads: [], answers: [], answersNull }], taken, misstated, fluent };
  };
  const shared = (scene: Scene) => async (browser: Browser): Promise<Pages> => {
    const errors: string[] = [];
    const result = await run(browser, config, errors, watched.filter((entry) => !entry.alone), scene, false, [...returned.keys()], scalars);
    return ran(errors, [result]);
  };
  const alone = (entry: WatchEntry) => async (browser: Browser): Promise<Pages> => {
    const errors: string[] = [];
    const runs: Run[] = [];
    for (const scene of scenes) {
      const result = await run(browser, config, errors, [entry], scene, true, [], []);
      runs.push(result);
      if (result.found.length > 0) break;
    }
    return ran(errors, runs);
  };
  const pages = await onBrowsers([opening, ...scenes.map(shared), ...probedAlone(watched, config.unraisable ?? {}).map(alone)], width, launch, (browser) => browser.close());
  const runs = pages.flatMap((each) => each.runs);
  const errors = pages.flatMap((each) => each.errors);
  const stated = pages.flatMap((each) => each.misstated);
  const nulls = pages.flatMap((each) => each.taken);
  const fluent = pages.flatMap((each) => each.fluent);
  const seen = runs.flatMap((result) => result.found);
  const reads = runs.flatMap((result) => result.reads);
  const answersNull = new Set(runs.flatMap((result) => result.answersNull));
  const answered = new Map([...returned.keys()].map((method) => [method, new Set<string>()]));
  for (const [method, keys] of runs.flatMap((result) => result.answers)) for (const key of keys) answered.get(method)?.add(key);
  stated.push(...returnsProblems(returned, answered));
  if (errors.length > 0) throw new Error("the page threw: " + errors.join("; "));
  if (stated.length > 0) throw new Error("the probe input states what EJ2 does not: " + stated.join("; "));
  const unraisable = unraisedProblems(
    watched.map((entry) => entry.name),
    seen.map((call) => call.name),
    config.unraisable ?? {},
    config.unheard ?? {},
  );
  if (unraisable.length > 0) throw new Error("the probe input's unraisable or unheard differs from the run: " + unraisable.join("; "));
  const unkept = takesNullProblems(config.root.name, config.takesNull ?? [], nulls);
  if (unkept.length > 0) throw new Error(unkept.join("; "));
  const rows = recordRows({ ej2: loadedEj2, root: config.root, watched, seen, input: input?.value ?? "", reads, takesNull: config.takesNull ?? [], fluent, answersNull: [...answersNull] });
  const files = filesProblems(rows, config.files ?? []);
  if (files.length > 0) throw new Error("the probe input's files differs from the run: " + files.join("; "));
  writeFileSync(path.join(folder, config.slice + ".probe.tsv"), rows.join("\n") + "\n");
  const raised = watched.filter((entry) => seen.some((call) => call.name === entry.name)).length;
  const members = rows.filter((row) => row.startsWith("member")).length;
  return config.slice + ": " + String(watched.length) + " events and templates watched, " + String(raised) + " seen; " + String(members) + " members observed";
}
