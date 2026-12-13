import type { GenerateConfig, InPlace, Literal } from "./facts.ts";
import type { CsType, DataRecord, Door, Skip, Verdict } from "./ir.ts";
import { modulePascal, pascal, reserved, writtenType } from "./names.ts";
import { refusal } from "./reasons.ts";
import type { ProbeRecord } from "./record.ts";
import { declaredTwice, documentedOf, extendsComponent, holdsOf, membersOf, parametersOf, pathType, signaturesOf, typeId, walkedPath, type ContractTable } from "./table.ts";

export interface ClassEntry {
  readonly name: string;
  readonly key: string;
  readonly module: string;
  readonly mirror: string;
  readonly bare: string;
  readonly doc: string;
  readonly probed: boolean;
  readonly only: readonly string[] | null;
  readonly declaredBy: readonly string[];
  readonly evented: boolean;
  readonly doors: Door[];
}

export interface Union {
  readonly key: string;
  readonly id: number;
  readonly values: readonly string[];
  readonly aliases: Set<string>;
  readonly members: Set<string>;
  readonly owners: Set<string>;
}

export interface EnumEntry {
  readonly name: string;
  readonly ref: string | null;
  readonly values: readonly { readonly js: string; readonly cs: string }[];
  readonly numeric: boolean;
  readonly doc: string;
}

interface Stated {
  readonly unheard: string;
  readonly hand: string;
  readonly inPlaceOf: InPlace;
  readonly arguments: CsType;
  readonly returns: string;
  readonly fixed: string;
  readonly literals: Literal;
}

export interface Context {
  readonly table: ContractTable;
  readonly config: GenerateConfig;
  readonly probe: ProbeRecord;
  readonly rootId: string;
  readonly root: ClassEntry;
  readonly classes: Map<string, ClassEntry>;
  readonly queue: ClassEntry[];
  readonly verdicts: Verdict[];
  readonly taken: Set<string>;
  readonly classNames: Set<string>;
  readonly valueTyped: Set<string>;
  readonly stated: { readonly [Section in keyof Stated]: ReadonlyMap<string, Stated[Section]> };
  readonly used: { readonly [Section in keyof Stated]: Set<string> };
  readonly unions: Map<string, Union>;
  readonly enums: Map<string, EnumEntry>;
  readonly records: Map<string, DataRecord | null>;
  readonly building: Set<string>;
  readonly observedAt: ReadonlyMap<string, ReadonlyMap<string, readonly string[]>>;
}

function payloadTypes(table: ContractTable, rootId: string, event: string): readonly string[] {
  const member = membersOf(table, rootId).find((candidate) => candidate.name === event);
  const [signature] = member === undefined ? [] : signaturesOf(table, member.id);
  const [first] = signature === undefined ? [] : parametersOf(table, signature.id);
  return first === undefined ? [] : holdsOf(table, first.id, "value").flatMap((hold) => (hold.kind === "object" && hold.ref !== "" ? [hold.ref] : []));
}

function reachedType(table: ContractTable, rootId: string, module: string, path: readonly string[]): string | undefined {
  const named = pathType(table, module, path);
  if (named !== undefined) return named;
  const [event = "", ...rest] = path;
  const reached = new Set(payloadTypes(table, rootId, event).flatMap((start) => walkedPath(table, start, rest) ?? []));
  const [only] = reached;
  return reached.size === 1 ? only : undefined;
}

function observedAt(table: ContractTable, config: GenerateConfig, probe: ProbeRecord, rootId: string): ReadonlyMap<string, ReadonlyMap<string, readonly string[]>> {
  const found = new Map<string, Map<string, string[]>>();
  for (const [key, members] of probe.members) {
    const [module = "", mirror = ""] = key.split("|");
    const segments = mirror.split(".");
    const ref = reachedType(table, rootId, module, segments[0] === config.root.name ? segments.slice(1) : segments);
    if (ref === undefined) continue;
    const held = found.get(ref) ?? new Map<string, string[]>();
    for (const member of members) held.set(member.name, [...(held.get(member.name) ?? []), member.observed]);
    found.set(ref, held);
  }
  return found;
}

export function createContext(table: ContractTable, config: GenerateConfig, probe: ProbeRecord): Context {
  const rootId = typeId(table, config.root.module, config.root.name);
  const taken = new Set([config.slice, ...membersOf(table, rootId).map((member) => pascal(member.name))]);
  if ((config.valueTyped ?? []).length > 0 && config.generic !== "TValue") throw refusal("valueTypedNotGeneric", config.slice);
  return {
    table,
    config,
    probe,
    rootId,
    root: { name: config.slice, key: rootId, module: config.root.module, mirror: config.root.name, bare: config.root.name, doc: "", probed: false, only: null, declaredBy: [], evented: true, doors: [] },
    classes: new Map(),
    queue: [],
    verdicts: [],
    taken,
    classNames: new Set(),
    valueTyped: new Set(config.valueTyped ?? []),
    stated: {
      unheard: new Map(Object.entries(config.unheard ?? {})),
      hand: new Map(Object.entries(config.hand ?? {})),
      inPlaceOf: new Map(Object.entries(config.inPlaceOf ?? {})),
      arguments: config.argumentTypes ?? new Map(),
      returns: new Map(Object.entries(config.returns ?? {})),
      fixed: new Map(Object.entries(config.fixed ?? {})),
      literals: new Map(Object.entries(config.literals ?? {})),
    },
    used: { unheard: new Set(), hand: new Set(), inPlaceOf: new Set(), fixed: new Set(), literals: new Set(), returns: new Set(), arguments: new Set() },
    unions: new Map(),
    enums: new Map(),
    records: new Map(),
    building: new Set(),
    observedAt: observedAt(table, config, probe, rootId),
  };
}

export function stated<Section extends keyof Stated>(context: Context, section: Section, key: string): Stated[Section] | undefined {
  const value = context.stated[section].get(key);
  if (value !== undefined) context.used[section].add(key);
  return value;
}

export function door(context: Context, decided: Door): readonly Door[] {
  context.verdicts.push(decided);
  return [decided];
}

export function skip(context: Context, skipped: Skip): readonly Door[] {
  context.verdicts.push(skipped);
  return [];
}

function className(context: Context, candidates: readonly string[]): string {
  const name = candidates.find((candidate) => !context.taken.has(candidate) && !context.classNames.has(candidate) && !reserved(candidate) && !writtenType(candidate));
  if (name === undefined) throw refusal("noClassName", candidates);
  context.classNames.add(name);
  return name;
}

export function nested(context: Context, ref: string, only: readonly string[] | null): string | null {
  const known = context.classes.get(ref);
  if (known !== undefined) return known.name;
  if (declaredTwice(context.table, ref)) return null;
  const type = context.table.types.get(ref);
  if (type === undefined) throw refusal("noType", ref);
  const base = pascal(type.bare);
  const module = modulePascal(type.module);
  const entry: ClassEntry = {
    name: className(context, [base, base + "Object", module + base, module + base + "Object"]),
    key: ref,
    module: type.module,
    mirror: type.name,
    bare: type.bare,
    doc: documentedOf(context.table, ref).text,
    probed: false,
    only,
    declaredBy: [],
    evented: extendsComponent(context.table, ref),
    doors: [],
  };
  context.classes.set(ref, entry);
  context.queue.push(entry);
  return entry.name;
}

export function synthetic(context: Context, mirror: string, candidates: readonly string[], module: string, declaredBy: readonly string[]): string {
  const key = module + "|" + mirror;
  const known = context.classes.get(key);
  if (known !== undefined) return known.name;
  const entry: ClassEntry = { name: className(context, candidates), key, module, mirror, bare: mirror, doc: "", probed: true, only: null, declaredBy, evented: false, doors: [] };
  context.classes.set(key, entry);
  context.queue.push(entry);
  return entry.name;
}
