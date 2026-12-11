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

export async function probeSlice(config: SliceConfig, folder: string, model: ContractTable): Promise<string> {
  const watched = watchedOf(listened(model, config), Object.keys(config.inPlaceOf ?? {}));
  const checks = fluentChecks(model, config);
  const returned = returnedMembers(model, config);
  const scalars = scalarCalls(generate(model, { ...config, input: null }));
  const answersNull = new Set<string>();
  const answered = new Map([...returned.keys()].map((method) => [method, new Set<string>()]));
  const input = config.generic === "TValue" ? undefined : config.input;
  const writesNull = input !== undefined && membersOf(model, typeId(model, config.root.module, config.root.name)).find((member) => member.name === input.value)?.writesNull === true;
  const scenes = scenesOf(
    config,
    watched.map((entry) => entry.name),
    writesNull,
  );
  const errors: string[] = [];
  const stated: string[] = [];
  const seen: Call[] = [];
  const reads: Described[] = [];
  const browser = await launch();
  const { nulls, fluent } = await (async () => {
    try {
      const { page } = await openPage(browser, setupOf(config, { options: config.options, inject: config.inject ?? [] }, []), errors);
      for (const name of await answeredNulls(page, scalars)) answersNull.add(name);
      const taken = await takenNulls(page, config.takesNull ?? []);
      stated.push(...(await misstatedLiterals(page, config.literals ?? {})));
      const answers = await fluentAnswers(page, checks);
      await page.close();
      for (const scene of scenes) {
        const result = await run(browser, config, errors, watched.filter((entry) => !entry.alone), scene, false, [...returned.keys()], scalars);
        seen.push(...result.found);
        for (const name of result.answersNull) answersNull.add(name);
        reads.push(...result.reads);
        for (const [method, keys] of result.answers) for (const key of keys) answered.get(method)?.add(key);
      }
      for (const entry of probedAlone(watched, config.unraisable ?? {})) {
        for (const scene of scenes) {
          const result = await run(browser, config, errors, [entry], scene, true, [], []);
          seen.push(...result.found);
          if (result.found.length > 0) break;
        }
      }
      return { nulls: taken, fluent: answers };
    } finally {
      await browser.close();
    }
  })();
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
