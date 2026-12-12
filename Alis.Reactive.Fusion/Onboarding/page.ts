import { createServer } from "node:http";
import { createRequire } from "node:module";
import path from "node:path";
import { chromium, type Browser, type Page } from "playwright-core";
import { answeredNothing, describe, exportedNames, licenseNotice, missingLiterals, seededRows, templateAnswer, type Described, type Seeded } from "./describe.ts";
import { ROW_OPTIONS } from "./ej2.ts";
import { heldUpload, type Resources, type Source } from "./facts.ts";
import type { Call } from "./record.ts";
import { repository } from "./repository.ts";
import { SETTLE, settled } from "./settle.ts";
import { scriptedSpeech } from "./speech.ts";

declare global {
  interface Window {
    probeInstance: Record<string, unknown> | undefined;
    probeSeen: Call[];
    probeWatching: string[];
    probeRead: (name: string) => Described;
    probeDescribe: typeof describe;
    probeExportedNames: typeof exportedNames;
    probeLicenseNotice: typeof licenseNotice;
    probeSettled: typeof settled;
    probeSeededRows: typeof seededRows;
    probeTemplateAnswer: typeof templateAnswer;
    probeAnsweredNothing: typeof answeredNothing;
    probeMissingLiterals: typeof missingLiterals;
    probeSpeech: typeof scriptedSpeech;
  }
}

export type Hearing = "option" | "assigned";

interface Watching {
  readonly name: string;
  readonly hearing: Hearing;
}

export interface PageSetup {
  readonly html: string;
  readonly global: string;
  readonly generic: "TValue" | null;
  readonly options: Readonly<Record<string, unknown>>;
  readonly inject: readonly string[];
  readonly watching: readonly Watching[];
  readonly animated: boolean;
  readonly speech: string | null;
  readonly resources: Resources | null;
  readonly source: Source | null;
}

interface ProbePage {
  readonly page: Page;
  readonly settle: () => Promise<void>;
}

const require = createRequire(path.join(repository, "package.json"));
const styles = require.resolve("@syncfusion/ej2/material.css");
const script = require.resolve("@syncfusion/ej2/dist/ej2.min.js");
const address = "http://probe.test/";
const hold = 1000;
const loopback = new WeakMap<Browser, string>();

type Answer = "page" | "uploaded" | "held" | "style" | "resource" | "refused";

export function answerOf(url: string, resourceType: string, contentType: string, resources: string | null = null): Answer {
  if (url === address) return contentType.startsWith("multipart/form-data") ? "uploaded" : "page";
  if (url === heldUpload) return "held";
  if (resources !== null && url.startsWith(resources)) return "resource";
  return resourceType === "stylesheet" ? "style" : "refused";
}

function resourceFile(resources: Resources, url: string): string {
  const [scope = "", name = "", ...rest] = resources.folder.split("/");
  const folder = path.join(path.dirname(require.resolve(scope + "/" + name + "/package.json")), ...rest);
  const file = path.join(folder, url.slice(resources.url.length));
  if (!file.startsWith(folder + path.sep)) throw new Error("the probe page serves " + url + " from no file of " + resources.folder);
  return file;
}

export const loadedEj2 = (require("@syncfusion/ej2/package.json") as { readonly version: string }).version;

export async function launch(): Promise<Browser> {
  const server = createServer((request, response) => {
    request.resume();
    request.on("end", () => {
      setTimeout(() => {
        response.writeHead(200, { "Content-Type": "text/plain" });
        response.end();
      }, hold);
    });
  });
  await new Promise<void>((resolve) => {
    server.listen(0, "127.0.0.1", resolve);
  });
  const bound = server.address();
  if (bound === null || typeof bound === "string") throw new Error("the probe's upload server bound no port");
  const browser = await chromium.launch({ args: ["--disable-features=LocalNetworkAccessChecks"] });
  browser.on("disconnected", () => {
    server.close();
  });
  loopback.set(browser, "http://127.0.0.1:" + String(bound.port) + "/");
  return browser;
}

export async function openPage(browser: Browser, setup: PageSetup, errors: string[]): Promise<ProbePage> {
  const page = await browser.newPage();
  page.setDefaultTimeout(SETTLE.bound);
  page.on("pageerror", (error) => {
    errors.push(error.message);
  });
  const held = loopback.get(browser);
  if (held === undefined) throw new Error("the probe page opens in a browser launch() started");
  await page.route("**/*", (route) => {
    switch (answerOf(route.request().url(), route.request().resourceType(), route.request().headers()["content-type"] ?? "", setup.resources?.url ?? null)) {
      case "page":
        return route.fulfill({ contentType: "text/html", body: "<!doctype html><html><body>" + setup.html + "</body></html>" });
      case "uploaded":
        return route.fulfill({ status: 200, body: "" });
      case "held":
        return route.continue({ url: held });
      case "style":
        return route.fulfill({ contentType: "text/css", body: "" });
      case "resource":
        if (setup.resources === null) return route.abort();
        return route.fulfill({ path: resourceFile(setup.resources, route.request().url()) });
      case "refused":
        return route.abort();
    }
  });
  await page.goto(address);
  await page.addStyleTag({ path: styles });
  await page.addScriptTag({ path: script });
  const injected: readonly (readonly [string, (...args: never[]) => unknown])[] = [
    ["probeDescribe", describe],
    ["probeExportedNames", exportedNames],
    ["probeLicenseNotice", licenseNotice],
    ["probeSettled", settled],
    ["probeSeededRows", seededRows],
    ["probeTemplateAnswer", templateAnswer],
    ["probeAnsweredNothing", answeredNothing],
    ["probeMissingLiterals", missingLiterals],
    ["probeSpeech", scriptedSpeech],
  ];
  await page.addScriptTag({ content: injected.map(([name, injectedFunction]) => "window." + name + " = " + injectedFunction.toString() + ";").join("\n") });
  await page.evaluate(({ global, generic, options, watching, inject, rowOptions, animated, speech, source }) => {
    const at = (scope: unknown, name: string): unknown => (scope as Record<string, unknown>)[name];
    const ej = at(window, "ej");
    const seeded: Seeded = { held: generic === "TValue" && options["value"] !== undefined ? [options["value"]] : [], rows: window.probeSeededRows(options, rowOptions), exported: window.probeExportedNames(ej as Readonly<Record<string, unknown>>), component: () => window.probeInstance };
    const hold = (): void => {
      const value = window.probeInstance?.["value"];
      if (generic !== "TValue" || value === undefined || value === null) return;
      const copy: unknown = JSON.parse(JSON.stringify(value));
      seeded.held.push(copy);
    };
    window.probeInstance = undefined;
    window.probeSeen = [];
    window.probeWatching = watching.map((entry) => entry.name);
    const built: Record<string, unknown> = { ...options };
    const heard = watching.map((entry) => ({
      entry,
      handler: (...args: unknown[]): unknown => {
        hold();
        window.probeSeen.push({ name: entry.name, value: window.probeDescribe(args[0], 0, seeded), rest: args.slice(1).map((arg) => window.probeDescribe(arg, 2, seeded)) });
        return entry.hearing === "option" ? window.probeTemplateAnswer((tag) => document.createElement(tag)) : undefined;
      },
    }));
    for (const { entry, handler } of heard) if (entry.hearing === "option") built[entry.name] = handler;
    if (!animated) (at(ej, "base") as { readonly setGlobalAnimation: (mode: string) => void }).setGlobalAnimation("Disable");
    if (speech !== null) Reflect.set(window, "SpeechRecognition", window.probeSpeech(speech));
    if (source !== null) {
      const Source = source.root.global.split(".").reduce(at, window) as (new (built: Readonly<Record<string, unknown>>) => { readonly appendTo: (selector: string) => void }) & { readonly Inject: (module: unknown) => void };
      for (const module of source.inject ?? []) Source.Inject(module.split(".").reduce(at, ej));
      new Source(source.options).appendTo("#" + source.id);
    }
    const Type = global.split(".").reduce(at, window) as (new (built: Record<string, unknown>) => Record<string, unknown>) & { readonly Inject: (module: unknown) => void };
    for (const module of inject) Type.Inject(module.split(".").reduce(at, ej));
    const instance = new Type(built);
    window.probeInstance = instance;
    window.probeRead = (name) => window.probeDescribe(instance[name], 0, seeded, name);
    (instance as { readonly appendTo: (selector: string) => void }).appendTo("#subject");
    for (const { entry, handler } of heard) if (entry.hearing === "assigned") instance[entry.name] = handler;
  }, { ...setup, rowOptions: ROW_OPTIONS });
  await page.evaluate(() => {
    const removeNotice = (): void => {
      for (const child of Array.from(document.body.children)) if (child instanceof HTMLElement && window.probeLicenseNotice(child)) child.remove();
    };
    removeNotice();
    new MutationObserver(removeNotice).observe(document.body, { childList: true });
  });
  const settle = async (): Promise<void> => {
    await page.evaluate((timing) => window.probeSettled(() => window.probeSeen, timing), SETTLE);
  };
  await settle();
  return { page, settle };
}
