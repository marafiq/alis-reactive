import { createRequire } from "node:module";
import { readFileSync, writeFileSync } from "node:fs";
import path from "node:path";
import { pathToFileURL } from "node:url";
import { describe } from "./describe.mjs";
import { listened } from "./generate.mjs";
import { unraisedProblems } from "./observed.mjs";
import { fusionTable, holdsOf, membersOf, parametersOf, readTable, repository, signaturesOf, sliceFolder, typeId } from "./table.mjs";

const require = createRequire(path.join(repository, "package.json"));
const slice = process.argv[2];
if (!slice) throw new Error("usage: node probe.mjs <Slice>, as FusionRating");
const playwright = process.env.PLAYWRIGHT_PACKAGE ?? path.join(repository, "tests/Alis.Reactive.Conformance.PlaywrightTests/bin/Release/net10.0/.playwright/package");
const { chromium } = require(playwright);
const folder = sliceFolder(slice);
const config = (await import(pathToFileURL(path.join(folder, slice + ".probe.mjs")).href)).default;
const model = readTable(fusionTable());
const { events, templates } = listened(model, config);
const watched = [...events.map((entry) => ({ ...entry, template: false, alone: entry.answers })), ...templates.map((entry) => ({ ...entry, template: true, alone: true }))];

const nulls = [];
const stated = [];
const fluent = [];
const sample = (holds) => holds.some((hold) => hold.text === "number") ? 1 : holds.some((hold) => hold.text === "string") ? "a" : holds.some((hold) => hold.text === "boolean") ? true : undefined;
const fluentChecks = Object.entries(config.construct ?? {}).flatMap(([key, global]) => {
  const [module, name] = key.split("|");
  const id = typeId(model, module, name);
  return membersOf(model, id).filter((member) => member.kind === "method").flatMap((member) => {
    const signature = signaturesOf(model, member.id).find((candidate) => holdsOf(model, candidate.id, "returns").some((hold) => hold.ref === id));
    if (signature === undefined) return [];
    const samples = parametersOf(model, signature.id).filter((parameter) => !parameter.optional).map((parameter) => sample(holdsOf(model, parameter.id, "value")));
    return samples.includes(undefined) ? [] : [{ global, samples, method: [module, name, member.name] }];
  });
});
const browser = await chromium.launch();
const errors = [];
async function run(subset, scene, stopWhenSeen) {
  const page = await browser.newPage();
  page.setDefaultTimeout(5000);
  page.on("pageerror", (error) => errors.push(error.message));
  await page.route("http://probe.test/", (route) => route.fulfill({ contentType: "text/html", body: "<!doctype html><html><body>" + config.html + "</body></html>" }));
  await page.goto("http://probe.test/");
  await page.addStyleTag({ path: require.resolve("@syncfusion/ej2/material.css") });
  await page.addScriptTag({ path: require.resolve("@syncfusion/ej2/dist/ej2.min.js") });
  await page.evaluate(({ global, generic, options, watched, describeText, inject }) => {
    const Type0 = global.split(".").reduce((scope, part) => scope[part], window);
    const describe = new Function("return " + describeText)();
    const seeded = { held: generic === "TValue" && options.value !== undefined ? [options.value] : [], rows: Array.isArray(options.dataSource) ? options.dataSource : Array.isArray(options.dataSource?.result) ? options.dataSource.result : [] };
    const hold = () => { if (generic === "TValue" && window.probeInstance && window.probeInstance.value !== undefined && window.probeInstance.value !== null) seeded.held.push(JSON.parse(JSON.stringify(window.probeInstance.value))); };
    window.probeSeen = [];
    window.probeWatching = watched.map((entry) => entry.name);
    const built = { ...options };
    for (const entry of watched) {
      built[entry.name] = entry.template
        ? (...args) => { hold(); window.probeSeen.push({ name: entry.name, value: describe(args[0], 0, seeded), rest: args.slice(1).map((arg) => describe(arg, 2, seeded)) }); return [document.createElement("span")]; }
        : (...args) => { hold(); window.probeSeen.push({ name: entry.name, value: describe(args[0], 0, seeded), rest: args.slice(1).map((arg) => describe(arg, 2, seeded)) }); };
    }
    window.ej.base.setGlobalAnimation("Disable");
    for (const module of inject) Type0.Inject(module.split(".").reduce((scope, part) => scope[part], window.ej));
    const Type = global.split(".").reduce((scope, part) => scope[part], window);
    window.probeInstance = new Type(built);
    window.probeInstance.appendTo("#subject");
  }, { inject: scene.inject, global: config.root.global, generic: config.generic, options: scene.options, watched: subset.map((entry) => ({ name: entry.member.name, template: entry.template })), describeText: describe.toString() });
  await page.evaluate(() => { for (const banner of document.querySelectorAll("body > div[style*='position: fixed']")) banner.remove(); });
  const settle = () => page.evaluate(() => new Promise((resolve) => requestAnimationFrame(() => requestAnimationFrame(resolve))));
  await settle();
  const probe = { seen: (name) => page.waitForFunction((wanted) => !window.probeWatching.includes(wanted) || window.probeSeen.some((call) => call.name === wanted), name) };
  for (const gesture of scene.acts) {
    if (stopWhenSeen && (await page.evaluate(() => window.probeSeen.length)) > 0) break;
    if (stopWhenSeen) { try { await gesture(page, probe); } catch { break; } } else await gesture(page, probe);
    await settle();
  }
  const found = await page.evaluate(() => window.probeSeen);
  if (scene.base && !stopWhenSeen) {
    nulls.push(...await page.evaluate((names) => names.filter((name) => { window.probeInstance[name] = null; window.probeInstance.dataBind(); return window.probeInstance[name] === null; }), config.takesNull ?? []));
    stated.push(...await page.evaluate(({ literals, returns }) => [
      ...Object.entries(literals).flatMap(([at, entry]) => {
        const table = entry.from.split(".").reduce((scope, part) => scope[part], window.ej);
        return Object.values(entry.values).filter((value) => !(value in table)).map((value) => at + ": " + value + " is not a key of ej." + entry.from);
      }),
      ...Object.entries(returns).flatMap(([method, members]) => Object.keys(window.probeInstance[method]() ?? {}).filter((key) => !members.includes(key)).map((key) => method + " answered " + key + ", which its stated type does not hold")),
    ], { literals: config.literals ?? {}, returns: Object.fromEntries(Object.entries(config.returns ?? {}).map(([method, name]) => [method, membersOf(model, typeId(model, config.root.module, name)).map((member) => member.name)])) }));
    fluent.push(...await page.evaluate((checks) => checks.flatMap((check) => {
      const Type = check.global.split(".").reduce((scope, part) => scope[part], window.ej);
      const receiver = new Type();
      try { return [[...check.method, receiver[check.method[2]](...check.samples) === receiver]]; } catch { return []; }
    }), fluentChecks));
  }
  await page.close();
  return found;
}
const gestures = Object.entries(config.gestures ?? {});
for (const [name, gesture] of gestures) {
  if (!watched.some((entry) => entry.member.name === name)) throw new Error("a gesture names " + name + ", which is not an event or template of " + config.root.name);
  if (typeof gesture !== "function" && typeof gesture?.act !== "function") throw new Error("the gesture of " + name + " is a function, or { options, inject, act } for a page of its own");
}
const scenes = [
  { base: true, options: config.options, inject: config.inject ?? [], acts: gestures.filter(([, gesture]) => typeof gesture === "function").map(([, gesture]) => gesture) },
  ...gestures.filter(([, gesture]) => typeof gesture !== "function").map(([, gesture]) => ({ base: false, options: { ...config.options, ...gesture.options }, inject: [...new Set([...(config.inject ?? []), ...(gesture.inject ?? [])])], acts: [gesture.act] })),
];
const seen = [];
for (const scene of scenes) seen.push(...await run(watched.filter((entry) => !entry.alone), scene, false));
for (const entry of watched.filter((other) => other.alone)) {
  for (const scene of scenes) {
    const found = await run([entry], scene, true);
    seen.push(...found);
    if (found.length > 0) break;
  }
}
await browser.close();
if (errors.length > 0) throw new Error("the page threw: " + errors.join("; "));
if (stated.length > 0) throw new Error("the probe input states what EJ2 does not: " + stated.join("; "));
const unraisable = unraisedProblems(watched.map((entry) => entry.member.name), seen.map((call) => call.name), config.unraisable ?? {});
if (unraisable.length > 0) throw new Error("the probe input's unraisable differs from the run: " + unraisable.join("; "));

const rows = ["probe\t1"];
const types = new Set();
const merge = (calls) => {
  const keys = new Map();
  for (const call of calls) for (const [key, value] of Object.entries(call.members ?? {})) { const list = keys.get(key) ?? []; list.push(value); keys.set(key, list); }
  return keys;
};
const emit = (module, mirror, calls, synthetic) => {
  if (synthetic && !types.has(module + "|" + mirror)) { types.add(module + "|" + mirror); rows.push(["type", module, mirror].join("\t")); }
  for (const [key, values] of [...merge(calls)].sort((a, b) => a[0] < b[0] ? -1 : 1)) {
    if (!/^[A-Za-z][A-Za-z0-9]*$/.test(key)) continue;
    const kinds = new Set(values.map((value) => value.type).filter((type) => type !== "null" && type !== "undefined"));
    if (kinds.has("empty")) { kinds.delete("empty"); if (kinds.size === 0) kinds.add("array"); }
    if (kinds.size > 1 && [...kinds].every((kind) => kind.startsWith("event:"))) {
      const mouse = [...kinds].every((kind) => kind === "event:MouseEvent" || kind === "event:PointerEvent");
      kinds.clear();
      kinds.add(mouse ? "event:MouseEvent" : "event:Event");
    }
    const readsNull = values.some((value) => value.type === "null" || value.type === "undefined");
    const optional = values.length < calls.length;
    const observed = kinds.size === 1 ? [...kinds][0] : kinds.size === 0 ? "null" : "mixed:" + [...kinds].sort().join("|");
    const callable = observed === "function";
    rows.push(["member", module, mirror, key, callable ? "method" : "property", optional, readsNull, callable, observed].join("\t"));
    if (observed === "object") emit(module, mirror + "." + key, values.filter((value) => value.type === "object"), true);
  }
};
const targets = new Map();
for (const entry of watched) {
  const raw = seen.filter((call) => call.name === entry.member.name);
  const calls = raw.map((call) => call.value);
  rows.push(["observed", entry.member.name, calls.length].join("\t"));
  const positions = Math.max(0, ...raw.map((call) => call.rest.length + 1));
  for (let position = 0; position < positions; position++) {
    const types = new Set(raw.map((call) => (position === 0 ? call.value : call.rest[position - 1])?.type ?? "undefined"));
    types.delete("empty");
    const nullable = types.delete("null") | types.delete("undefined");
    if (types.size === 1) rows.push(["argument", entry.member.name, position, [...types][0], Boolean(nullable)].join("\t"));
  }
  if (calls.length === 0) { rows.push(["unraised", entry.member.name].join("\t")); continue; }
  const key = entry.target.module + "|" + entry.target.mirror;
  const target = targets.get(key) ?? { ...entry.target, calls: [] };
  target.calls.push(...calls.filter((call) => call.type === "object"));
  targets.set(key, target);
}
for (const target of targets.values()) emit(target.module, target.mirror, target.calls, !target.named);
for (const name of config.takesNull ?? []) {
  if (!nulls.includes(name)) throw new Error(config.root.name + "." + name + " did not keep a null the probe wrote; remove it from takesNull");
  rows.push(["takes-null", config.root.module, config.root.name, name].join("\t"));
}
for (const check of fluent) rows.push(["fluent", ...check].join("\t"));
writeFileSync(path.join(folder, slice + ".probe.tsv"), rows.join("\n") + "\n");
console.log(slice + ": " + watched.length + " events and templates watched, " + watched.filter((entry) => seen.some((call) => call.name === entry.member.name)).length + " seen; " + rows.filter((row) => row.startsWith("member")).length + " members observed");
