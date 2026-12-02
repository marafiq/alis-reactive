import { createRequire } from "node:module";
import { chromium } from "playwright-core";
import { readFileSync, writeFileSync } from "node:fs";
import path from "node:path";
import { describe, licenseNotice } from "./describe.mjs";
import { generate, listened } from "./generate.mjs";
import { CONSTRUCT } from "./rules.mjs";
import { unraisedProblems } from "./observed.mjs";
import { repository } from "./repository.ts";
import { holdsOf, membersOf, parametersOf, signaturesOf, typeId } from "./table.mjs";

const require = createRequire(path.join(repository, "package.json"));

export async function probeSlice(config, folder, model) {
  const slice = config.slice;
  const { events, templates } = listened(model, config);
  const watched = [...events.map((entry) => ({ ...entry, template: false, alone: entry.answers })), ...templates.map((entry) => ({ ...entry, template: true, alone: true }))];

  const nulls = [];
  const stated = [];
  const fluent = [];
  const sample = (holds) => holds.some((hold) => hold.text === "number") ? 1 : holds.some((hold) => hold.text === "string") ? "a" : holds.some((hold) => hold.text === "boolean") ? true : undefined;
  const reached = new Set(generate(model, { ...config, slice, input: null }).classes.map((entry) => entry.module + "|" + entry.mirror));
  const fluentChecks = Object.entries(CONSTRUCT).filter(([key]) => reached.has(key)).flatMap(([key, entry]) => {
    const [module, name] = key.split("|");
    const id = typeId(model, module, name);
    return membersOf(model, id).filter((member) => member.kind === "method").flatMap((member) => {
      const signature = signaturesOf(model, member.id).find((candidate) => holdsOf(model, candidate.id, "returns").some((hold) => hold.ref === id));
      if (signature === undefined) return [];
      const samples = entry.samples[member.name] ?? parametersOf(model, signature.id).filter((parameter) => !parameter.optional).map((parameter) => sample(holdsOf(model, parameter.id, "value")));
      return samples.includes(undefined) ? [] : [{ global: entry.global, samples, method: [module, name, member.name] }];
    });
  });
  const returnsAt = Object.fromEntries(Object.entries(config.returns ?? {}).map(([method, name]) => [method, membersOf(model, typeId(model, config.root.module, name)).map((member) => member.name)]));
  const answered = new Map(Object.keys(returnsAt).map((method) => [method, new Set()]));
  const browser = await chromium.launch();
  const errors = [];
  async function open(subset, scene) {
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
      window.probeRead = (name) => describe(window.probeInstance[name], 0, seeded, name);
      window.probeInstance.appendTo("#subject");
    }, { inject: scene.inject, global: config.root.global, generic: config.generic, options: scene.options, watched: subset.map((entry) => ({ name: entry.member.name, template: entry.template })), describeText: describe.toString() });
    await page.evaluate((noticeText) => { const notice = new Function("return " + noticeText)(); for (const child of [...document.body.children]) if (notice(child)) child.remove(); }, licenseNotice.toString());
    const settle = () => page.evaluate(() => new Promise((resolve) => requestAnimationFrame(() => requestAnimationFrame(resolve))));
    await settle();
    return { page, settle };
  }
  async function check() {
    const { page } = await open([], { options: config.options, inject: config.inject ?? [] });
    nulls.push(...await page.evaluate((names) => names.filter((name) => { window.probeInstance[name] = null; window.probeInstance.dataBind(); return window.probeInstance[name] === null; }), config.takesNull ?? []));
    stated.push(...await page.evaluate((literals) => Object.entries(literals).flatMap(([at, entry]) => {
      const table = entry.from.split(".").reduce((scope, part) => scope[part], window.ej);
      return Object.values(entry.values).filter((value) => !(value in table)).map((value) => at + ": " + value + " is not a key of ej." + entry.from);
    }), config.literals ?? {}));
    fluent.push(...await page.evaluate((checks) => checks.map((check) => {
      const Type = check.global.split(".").reduce((scope, part) => scope[part], window.ej);
      const receiver = new Type();
      try { return [...check.method, String(receiver[check.method[2]](...check.samples) === receiver)]; } catch { return [...check.method, "threw"]; }
    }), fluentChecks));
    await page.close();
  }
  async function run(subset, scene, stopWhenSeen) {
    const { page, settle } = await open(subset, scene);
    if (!stopWhenSeen) {
      const answers = await page.evaluate((methods) => methods.map((method) => { const answer = window.probeInstance[method](); return [method, answer !== null && typeof answer === "object" && !Array.isArray(answer) ? Object.keys(answer) : []]; }), Object.keys(returnsAt));
      for (const [method, keys] of answers) for (const key of keys) answered.get(method).add(key);
    }
    const probe = {
    seen: (name) => page.waitForFunction((wanted) => !window.probeWatching.includes(wanted) || window.probeSeen.some((call) => call.name === wanted), name),
    call: (method, ...values) => page.evaluate(async ([name, args]) => { await window.probeInstance[name](...args); }, [method, values]),
    box: async (locator) => { const box = await locator.boundingBox(); if (box === null) throw new Error("a gesture asked the box of an element the page does not show"); return box; },
  };
    for (const gesture of scene.acts) {
      if (stopWhenSeen && (await page.evaluate(() => window.probeSeen.length)) > 0) break;
      if (stopWhenSeen || scene.empty) { try { await gesture(page, probe); } catch { break; } } else await gesture(page, probe);
      await settle();
    }
    if (!stopWhenSeen && scene.reads) {
      if (scene.clear) {
        await page.evaluate((name) => { window.probeInstance[name] = null; window.probeInstance.dataBind(); }, config.input.value);
        await settle();
      }
      reads.push(await page.evaluate((name) => window.probeRead(name), config.input.value));
    }
    const found = await page.evaluate(() => window.probeSeen);
    await page.close();
    return found;
  }
  const gestures = Object.entries(config.gestures ?? {});
  for (const [name, gesture] of gestures) {
    if (!watched.some((entry) => entry.member.name === name)) throw new Error("a gesture names " + name + ", which is not an event or template of " + config.root.name);
    if (typeof gesture !== "function" && typeof gesture?.act !== "function") throw new Error("the gesture of " + name + " is a function, or { options, inject, act } for a page of its own");
  }
  const scenes = [
    { options: config.options, inject: config.inject ?? [], acts: gestures.filter(([, gesture]) => typeof gesture === "function").map(([, gesture]) => gesture) },
    ...gestures.filter(([, gesture]) => typeof gesture !== "function").map(([, gesture]) => ({ options: { ...config.options, ...gesture.options }, inject: [...new Set([...(config.inject ?? []), ...(gesture.inject ?? [])])], acts: [gesture.act] })),
  ];
  if (config.input && config.generic !== "TValue") {
    scenes[0].reads = true;
    const options = Object.fromEntries(Object.entries(config.options).filter(([key]) => key !== config.input.value));
    scenes.push({ options, inject: config.inject ?? [], acts: scenes[0].acts, reads: true, empty: true });
    const held = membersOf(model, typeId(model, config.root.module, config.root.name)).find((member) => member.name === config.input.value);
    if (held?.writesNull === true || (config.takesNull ?? []).includes(config.input.value)) scenes.push({ options: config.options, inject: config.inject ?? [], acts: [], reads: true, clear: true });
  }
  const reads = [];
  await check();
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
  for (const [method, keys] of answered) {
    if (keys.size === 0) stated.push(method + " answered no member on any probe page, so its stated type is unchecked");
    for (const key of keys) if (!returnsAt[method].includes(key)) stated.push(method + " answered " + key + ", which its stated type does not hold");
  }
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
    if (calls.length > 0) rows.push(["observed", entry.member.name].join("\t"));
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
  if (reads.length > 0) emit(config.root.module, config.root.name, reads.map((value) => ({ type: "object", members: { [config.input.value]: value } })), false);
  for (const name of config.takesNull ?? []) {
    if (!nulls.includes(name)) throw new Error(config.root.name + "." + name + " did not keep a null the probe wrote; remove it from takesNull");
    rows.push(["takes-null", config.root.module, config.root.name, name].join("\t"));
  }
  for (const check of fluent) rows.push(["fluent", ...check].join("\t"));
  writeFileSync(path.join(folder, slice + ".probe.tsv"), rows.join("\n") + "\n");
  return slice + ": " + watched.length + " events and templates watched, " + watched.filter((entry) => seen.some((call) => call.name === entry.member.name)).length + " seen; " + rows.filter((row) => row.startsWith("member")).length + " members observed";
}
