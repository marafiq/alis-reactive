import { PLUMBING } from "./ej2.ts";
import type { Gesture, SliceConfig } from "./facts.ts";
import type { Target } from "./record.ts";
import { isTemplate, shape } from "./shapes.ts";
import { documentedOf, holdsOf, membersOf, parametersOf, signaturesOf, typeId, type ContractTable, type TableMember } from "./table.ts";

interface Act {
  readonly name: string;
  readonly act: Gesture;
}

export interface Scene {
  readonly options: Readonly<Record<string, unknown>>;
  readonly inject: readonly string[];
  readonly acts: readonly Act[];
  readonly reads: boolean;
  readonly clear: boolean;
}

interface Listened {
  readonly member: TableMember;
  readonly target: Target;
}

function payloadTarget(table: ContractTable, config: SliceConfig, member: TableMember, rootId: string): Target {
  const [signature] = signaturesOf(table, member.id);
  const [first] = signature === undefined ? [] : parametersOf(table, signature.id);
  const parts = first === undefined ? [] : shape(table, holdsOf(table, first.id, "value"), rootId).parts;
  const [only] = parts;
  const object = parts.length === 1 && only?.kind === "object" && !only.items ? table.types.get(only.ref) : undefined;
  return object === undefined ? { module: config.root.module, mirror: config.root.name + "." + member.name, named: false } : { module: object.module, mirror: object.name, named: true };
}

function answers(table: ContractTable, member: TableMember): boolean {
  const [signature] = signaturesOf(table, member.id);
  return signature !== undefined && holdsOf(table, signature.id, "returns").some((hold) => hold.text !== "void" && hold.text !== "undefined");
}

export function listened(table: ContractTable, config: SliceConfig): { readonly events: readonly (Listened & { readonly answers: boolean })[]; readonly templates: readonly Listened[] } {
  const rootId = typeId(table, config.root.module, config.root.name);
  const events: (Listened & { readonly answers: boolean })[] = [];
  const templates: Listened[] = [];
  for (const member of membersOf(table, rootId)) {
    if (member.kind === "method" || PLUMBING.has(member.name) || documentedOf(table, member.id).hidden) continue;
    const parts = shape(table, holdsOf(table, member.id, member.kind === "writeonly" ? "write" : "read"), rootId).parts;
    if (isTemplate(parts, member.name)) templates.push({ member, target: { module: config.root.module, mirror: config.root.name + "." + member.name, named: false } });
    else if (parts.some((p) => p.kind === "function")) events.push({ member, target: payloadTarget(table, config, member, rootId), answers: answers(table, member) });
  }
  return { events, templates };
}

export function scenesOf(config: SliceConfig, watched: readonly string[], inputWritesNull: boolean): readonly Scene[] {
  const gestures = Object.entries(config.gestures);
  for (const [name] of gestures) if (!watched.includes(name)) throw new Error("a gesture names " + name + ", which is not an event or template of " + config.root.name);
  const inject = config.inject ?? [];
  const shared = gestures.flatMap(([name, gesture]) => (typeof gesture === "function" ? [{ name, act: gesture }] : []));
  const input = config.generic === "TValue" ? undefined : config.input;
  const scenes: Scene[] = [
    { options: config.options, inject, acts: shared, reads: input !== undefined, clear: false },
    ...gestures.flatMap(([name, gesture]) =>
      typeof gesture === "function"
        ? []
        : [{ options: { ...config.options, ...gesture.options }, inject: [...new Set([...inject, ...(gesture.inject ?? [])])], acts: [{ name, act: gesture.act }], reads: false, clear: false }],
    ),
  ];
  const value = config.input?.value;
  if (value === undefined) return scenes;
  const withoutValue = Object.fromEntries(Object.entries(config.options).filter(([key]) => key !== value));
  scenes.push({ options: withoutValue, inject, acts: shared, reads: input !== undefined, clear: false });
  if (input !== undefined && (inputWritesNull || (config.takesNull ?? []).includes(input.value))) scenes.push({ options: config.options, inject, acts: [], reads: true, clear: true });
  return scenes;
}
