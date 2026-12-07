import { createRequire } from "node:module";
import path from "node:path";
import { chromium, type Browser, type Page } from "playwright-core";
import { describe, exportedNames, licenseNotice, type Described, type Seeded } from "./describe.ts";
import { ROW_OPTIONS } from "./ej2.ts";
import type { Call } from "./record.ts";
import { repository } from "./repository.ts";
import { SETTLE, settled } from "./settle.ts";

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
  }
}

interface Watching {
  readonly name: string;
  readonly template: boolean;
}

export interface PageSetup {
  readonly html: string;
  readonly global: string;
  readonly generic: "TValue" | null;
  readonly options: Readonly<Record<string, unknown>>;
  readonly inject: readonly string[];
  readonly watching: readonly Watching[];
}

interface ProbePage {
  readonly page: Page;
  readonly settle: () => Promise<void>;
}

const require = createRequire(path.join(repository, "package.json"));
const styles = require.resolve("@syncfusion/ej2/material.css");
const script = require.resolve("@syncfusion/ej2/dist/ej2.min.js");
const address = "http://probe.test/";

export const loadedEj2 = (require("@syncfusion/ej2/package.json") as { readonly version: string }).version;

export function launch(): Promise<Browser> {
  return chromium.launch();
}

export async function openPage(browser: Browser, setup: PageSetup, errors: string[]): Promise<ProbePage> {
  const page = await browser.newPage();
  page.setDefaultTimeout(5000);
  page.on("pageerror", (error) => {
    errors.push(error.message);
  });
  await page.route("**/*", (route) => {
    if (route.request().url() === address) return route.fulfill({ contentType: "text/html", body: "<!doctype html><html><body>" + setup.html + "</body></html>" });
    return route.request().resourceType() === "stylesheet" ? route.fulfill({ contentType: "text/css", body: "" }) : route.abort();
  });
  await page.goto(address);
  await page.addStyleTag({ path: styles });
  await page.addScriptTag({ path: script });
  await page.addScriptTag({ content: "window.probeDescribe = " + describe.toString() + ";\nwindow.probeExportedNames = " + exportedNames.toString() + ";\nwindow.probeLicenseNotice = " + licenseNotice.toString() + ";\nwindow.probeSettled = " + settled.toString() + ";" });
  await page.evaluate(({ global, generic, options, watching, inject, rowOptions }) => {
    const at = (scope: unknown, name: string): unknown => (scope as Record<string, unknown>)[name];
    const ej = at(window, "ej");
    const rows = rowOptions.flatMap((route) => {
      const source = route.split(".").reduce((scope: unknown, name) => (scope !== null && typeof scope === "object" ? at(scope, name) : undefined), options);
      const result = source !== null && typeof source === "object" && !Array.isArray(source) ? at(source, "result") : undefined;
      const found: readonly unknown[] = Array.isArray(source) ? source : Array.isArray(result) ? result : [];
      return found;
    });
    const seeded: Seeded = { held: generic === "TValue" && options["value"] !== undefined ? [options["value"]] : [], rows, exported: window.probeExportedNames(ej as Readonly<Record<string, unknown>>), component: () => window.probeInstance };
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
    for (const entry of watching) {
      built[entry.name] = (...args: unknown[]): unknown => {
        hold();
        window.probeSeen.push({ name: entry.name, value: window.probeDescribe(args[0], 0, seeded), rest: args.slice(1).map((arg) => window.probeDescribe(arg, 2, seeded)) });
        return entry.template ? [document.createElement("span")] : undefined;
      };
    }
    (at(ej, "base") as { readonly setGlobalAnimation: (mode: string) => void }).setGlobalAnimation("Disable");
    const Type = global.split(".").reduce(at, window) as (new (built: Record<string, unknown>) => Record<string, unknown>) & { readonly Inject: (module: unknown) => void };
    for (const module of inject) Type.Inject(module.split(".").reduce(at, ej));
    const instance = new Type(built);
    window.probeInstance = instance;
    window.probeRead = (name) => window.probeDescribe(instance[name], 0, seeded, name);
    (instance as { readonly appendTo: (selector: string) => void }).appendTo("#subject");
  }, { ...setup, rowOptions: ROW_OPTIONS });
  await page.evaluate(() => {
    for (const child of Array.from(document.body.children)) if (child instanceof HTMLElement && window.probeLicenseNotice(child)) child.remove();
  });
  const settle = async (): Promise<void> => {
    await page.evaluate((timing) => window.probeSettled(() => window.probeSeen, timing), SETTLE);
  };
  await settle();
  return { page, settle };
}
