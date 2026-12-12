import type { Described } from "./describe.ts";

export interface Call {
  readonly name: string;
  readonly value: Described;
  readonly rest: readonly Described[];
}

export interface Target {
  readonly module: string;
  readonly mirror: string;
  readonly named: boolean;
}

export interface Watched {
  readonly name: string;
  readonly target: Target;
}

export interface RecordInput {
  readonly ej2: string;
  readonly root: { readonly module: string; readonly name: string };
  readonly watched: readonly Watched[];
  readonly seen: readonly Call[];
  readonly input: string;
  readonly reads: readonly Described[];
  readonly takesNull: readonly string[];
  readonly fluent: readonly (readonly string[])[];
  readonly answersNull: readonly string[];
}

interface RecordMember {
  readonly name: string;
  readonly kind: string;
  readonly optional: boolean;
  readonly readsNull: boolean;
  readonly callable: boolean;
  readonly observed: string;
}

interface RecordArgument {
  readonly position: number;
  readonly observed: string;
  readonly readsNull: boolean;
}

export interface ProbeRecord {
  readonly types: Set<string>;
  readonly plain: Set<string>;
  readonly chains: Map<string, string[]>;
  readonly members: Map<string, RecordMember[]>;
  readonly unraised: Set<string>;
  readonly arguments: Map<string, RecordArgument[]>;
  readonly takesNull: Set<string>;
  readonly fluent: Set<string>;
  readonly threw: Set<string>;
  readonly answersNull: Set<string>;
}

const opening = "probe\t1\t";
const letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
const digits = "0123456789";

function plainName(key: string): boolean {
  return key.length > 0 && letters.includes(key.charAt(0)) && Array.from(key).every((character) => letters.includes(character) || digits.includes(character));
}

function membersOfCalls(calls: readonly Described[]): Map<string, Described[]> {
  const keys = new Map<string, Described[]>();
  for (const call of calls) {
    for (const [key, value] of Object.entries(call.members ?? {})) {
      const list = keys.get(key) ?? [];
      list.push(value);
      keys.set(key, list);
    }
  }
  return keys;
}

function observedKind(values: readonly Described[]): string {
  const kinds = new Set(values.map((value) => value.type).filter((type) => type !== "null" && type !== "undefined"));
  if (kinds.has("empty")) {
    kinds.delete("empty");
    if (kinds.size === 0) kinds.add("array");
  }
  if (kinds.size > 1 && [...kinds].every((kind) => kind.startsWith("event:"))) {
    const mouse = [...kinds].every((kind) => kind === "event:MouseEvent" || kind === "event:PointerEvent");
    kinds.clear();
    kinds.add(mouse ? "event:MouseEvent" : "event:Event");
  }
  const [only] = kinds;
  if (kinds.size === 1 && only !== undefined) return only;
  return kinds.size === 0 ? "null" : "mixed:" + [...kinds].sort().join("|");
}

export function nestedMirror(root: string, parent: string, key: string): string {
  const owned = parent === root || parent.startsWith(root + ".");
  return (owned ? parent : root + "." + parent) + "." + key;
}

export function recordRows(input: RecordInput): readonly string[] {
  const rows = [opening + input.ej2];
  const types = new Set<string>();
  const memberRows = (module: string, mirror: string, calls: readonly Described[], synthetic: boolean): void => {
    if (synthetic && !types.has(module + "|" + mirror)) {
      types.add(module + "|" + mirror);
      rows.push(["type", module, mirror].join("\t"));
    }
    if (calls.length > 0 && calls.every((call) => call.plain === true)) rows.push(["plain", module, mirror].join("\t"));
    for (const chain of [...new Set(calls.flatMap((call) => (call.chain === undefined ? [] : [call.chain.join(" ")])))].sort()) rows.push(["chain", module, mirror, chain].join("\t"));
    for (const [key, values] of [...membersOfCalls(calls)].sort((left, right) => (left[0] < right[0] ? -1 : 1))) {
      if (!plainName(key)) continue;
      const observed = observedKind(values);
      const readsNull = values.some((value) => value.type === "null" || value.type === "undefined");
      const optional = values.length < calls.length;
      const callable = observed === "function";
      rows.push(["member", module, mirror, key, callable ? "method" : "property", String(optional), String(readsNull), String(callable), observed].join("\t"));
      if (observed === "object") memberRows(module, nestedMirror(input.root.name, mirror, key), values.filter((value) => value.type === "object"), true);
    }
  };
  const targets = new Map<string, { readonly target: Target; readonly calls: Described[] }>();
  for (const entry of input.watched) {
    const raw = input.seen.filter((call) => call.name === entry.name);
    const calls = raw.map((call) => call.value);
    if (calls.length > 0) rows.push(["observed", entry.name].join("\t"));
    const positions = Math.max(0, ...raw.map((call) => call.rest.length + 1));
    for (let position = 0; position < positions; position++) {
      const kinds = new Set(raw.map((call) => (position === 0 ? call.value : call.rest[position - 1])?.type ?? "undefined"));
      kinds.delete("empty");
      const tookNull = kinds.delete("null");
      const tookUndefined = kinds.delete("undefined");
      const [only] = kinds;
      if (kinds.size === 1 && only !== undefined) rows.push(["argument", entry.name, String(position), only, String(tookNull || tookUndefined)].join("\t"));
    }
    if (calls.length === 0) {
      rows.push(["unraised", entry.name].join("\t"));
      continue;
    }
    const key = entry.target.module + "|" + entry.target.mirror;
    const target = targets.get(key) ?? { target: entry.target, calls: [] };
    target.calls.push(...calls.filter((call) => call.type === "object"));
    targets.set(key, target);
  }
  for (const { target, calls } of targets.values()) memberRows(target.module, target.mirror, calls, !target.named);
  if (input.reads.length > 0) memberRows(input.root.module, input.root.name, input.reads.map((value) => ({ type: "object", members: { [input.input]: value } })), false);
  for (const name of input.takesNull) rows.push(["takes-null", input.root.module, input.root.name, name].join("\t"));
  for (const check of input.fluent) rows.push(["fluent", ...check].join("\t"));
  for (const name of [...new Set(input.answersNull)].sort()) rows.push(["answers-null", input.root.module, input.root.name, name].join("\t"));
  return rows;
}

export function emptyRecord(): ProbeRecord {
  return { types: new Set(), plain: new Set(), chains: new Map(), members: new Map(), unraised: new Set(), arguments: new Map(), takesNull: new Set(), fluent: new Set(), threw: new Set(), answersNull: new Set() };
}

export function readRecord(text: string, pinned: string): ProbeRecord {
  const record = emptyRecord();
  const [head = "", ...lines] = text.split("\n");
  if (!head.startsWith(opening)) throw new Error("a probe file opens with the line probe\\t1\\t followed by the EJ2 version it was probed under");
  const version = head.slice(opening.length);
  if (version !== pinned) throw new Error("its record was probed under EJ2 " + version + " and EJ2 is pinned at " + pinned + "; run its slice script to probe it");
  for (const line of lines) {
    const [kind = "", first = "", second = "", third = "", fourth = "", fifth = "", sixth = "", seventh = "", eighth = ""] = line.split("\t");
    if (kind === "type") record.types.add(first + "|" + second);
    if (kind === "plain") record.plain.add(first + "|" + second);
    if (kind === "chain") record.chains.set(first + "|" + second, [...(record.chains.get(first + "|" + second) ?? []), ...third.split(" ")]);
    if (kind === "member") {
      const key = first + "|" + second;
      const list = record.members.get(key) ?? [];
      if (list.some((other) => other.name === third)) throw new Error("the probe file states " + second + "." + third + " twice");
      list.push({ name: third, kind: fourth, optional: fifth === "true", readsNull: sixth === "true", callable: seventh === "true", observed: eighth });
      record.members.set(key, list);
    }
    if (kind === "unraised") record.unraised.add(first);
    if (kind === "takes-null") record.takesNull.add(first + "|" + second + "|" + third);
    if (kind === "answers-null") record.answersNull.add(first + "|" + second + "|" + third);
    if (kind === "fluent" && fourth === "true") record.fluent.add(first + "|" + second + "|" + third);
    if (kind === "fluent" && fourth === "threw") record.threw.add(first + "|" + second + "|" + third);
    if (kind === "argument") {
      const list = record.arguments.get(first) ?? [];
      list.push({ position: Number(second), observed: third, readsNull: fourth === "true" });
      record.arguments.set(first, list);
    }
  }
  return record;
}

export function filesProblems(rows: readonly string[], files: readonly string[]): readonly string[] {
  const held = rows.map((row) => row.split("\t")).flatMap((cells) => (cells[0] === "member" && cells[8] === "file" ? [cells[3]] : []));
  return files.filter((name) => !held.includes(name)).map((name) => name + " held no File the probe saw, so files cannot name it");
}

export function takesNullProblems(root: string, stated: readonly string[], kept: readonly string[]): readonly string[] {
  return stated.filter((name) => !kept.includes(name)).map((name) => root + "." + name + " did not keep a null the probe wrote; remove it from takesNull");
}

export function unraisedProblems(watched: readonly string[], seen: readonly string[], reasons: Readonly<Record<string, string>>, unheard: Readonly<Record<string, string>>): readonly string[] {
  const unraised = watched.filter((name) => !seen.includes(name));
  const sections = [
    ["unraisable", reasons],
    ["unheard", unheard],
  ] as const;
  return [
    ...unraised.filter((name) => !Object.hasOwn(reasons, name) && !Object.hasOwn(unheard, name)).map((name) => name + " was not raised, and neither unraisable nor unheard gives a reason"),
    ...Object.keys(reasons)
      .filter((name) => Object.hasOwn(unheard, name))
      .map((name) => name + " is named under both unraisable and unheard"),
    ...sections.flatMap(([section, named]) =>
      Object.keys(named)
        .filter((name) => !unraised.includes(name))
        .map((name) => name + (watched.includes(name) ? " was raised, so " + section + " cannot name it" : " is no event or template the probe watches")),
    ),
  ];
}
