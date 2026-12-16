import { createContext, door, skip, type ClassEntry, type Context } from "./context.ts";
import { summary, xml } from "./docs.ts";
import { nameEnums } from "./enums.ts";
import type { GenerateConfig } from "./facts.ts";
import { doorParameters, inputOf, mentions, mirrorsOf, refuseClashes, typesOf, type Owner, type SliceModel } from "./ir.ts";
import { declare } from "./properties.ts";
import { refusal } from "./reasons.ts";
import { emptyRecord, type ProbeRecord } from "./record.ts";
import { recordList } from "./records.ts";
import { declareSeen } from "./seen.ts";
import { membersOf, privatesOf, type ContractTable } from "./table.ts";

const sections = ["unheard", "hand", "inPlaceOf", "fixed", "literals", "returns", "arguments"] as const;

function bindsValue(entry: ClassEntry, bound: ReadonlySet<string>): boolean {
  return entry.doors.some((door) => typesOf(door).some((type) => mentions(type, "TValue")) || mirrorsOf(door).some((mirror) => bound.has(mirror)));
}

function privates(context: Context, entry: ClassEntry): readonly string[] {
  const names = privatesOf(context.table, entry.key);
  for (const name of names) skip(context, { kind: "skip", owner: entry.name, js: name, reason: "private" });
  return names;
}

function camelCased(js: string): boolean {
  const first = js.charAt(0);
  return first === first.toLowerCase();
}

export function generate(table: ContractTable, config: GenerateConfig, probe: ProbeRecord = emptyRecord()): SliceModel {
  const context = createContext(table, config, probe);
  for (const member of membersOf(table, context.rootId)) context.root.doors.push(...declare(context, member, context.root));
  privates(context, context.root);
  for (let entry = context.queue.shift(); entry !== undefined; entry = context.queue.shift()) {
    if (entry.probed) {
      for (const seen of probe.members.get(entry.key) ?? []) entry.doors.push(...declareSeen(context, { ...seen, refusesNull: false }, entry));
      continue;
    }
    const declared = new Set<string>();
    for (const member of membersOf(table, entry.key)) {
      if (entry.only !== null && !entry.only.includes(member.name)) continue;
      declared.add(member.name);
      entry.doors.push(...declare(context, member, entry));
    }
    if (entry.only !== null) continue;
    for (const name of privates(context, entry)) declared.add(name);
    for (const seen of probe.members.get(entry.module + "|" + entry.mirror) ?? []) if (!declared.has(seen.name)) entry.doors.push(...declareSeen(context, { ...seen, refusesNull: false }, entry));
  }
  const owners = [context.root, ...context.classes.values()];
  const taken = new Set(owners.flatMap((entry) => entry.doors.flatMap((each) => doorParameters(each).flatMap((parameter) => (parameter.kind === "source" ? [parameter.mirror] : [])))));
  for (const entry of owners) {
    const sources = entry.doors.flatMap((each) => (each.kind === "LiveObject" && taken.has(each.mirror) ? door(context, { kind: "LiveSource", owner: each.owner, js: each.js, cs: each.cs + "Source", doc: each.doc, mirror: each.mirror, optional: each.optional, nullable: each.nullable || each.optional }) : []));
    entry.doors.push(...sources);
  }
  for (const entry of owners) {
    const camel = new Set(entry.doors.filter((each) => camelCased(each.js)).map((each) => each.cs));
    const twins = entry.doors.filter((each) => !camelCased(each.js) && camel.has(each.cs));
    for (const twin of new Set(twins.map((each) => each.js))) skip(context, { kind: "skip", owner: entry.name, js: twin, reason: "caseTwin" });
    entry.doors.splice(0, entry.doors.length, ...entry.doors.filter((each) => !twins.includes(each)));
  }
  const input = config.input === undefined || config.input === null ? null : inputOf(config.slice, context.verdicts, config.input);
  for (const name of context.valueTyped) throw refusal("valueTypedUnheld", name, config.slice);
  for (const section of sections) for (const key of context.stated[section].keys()) if (!context.used[section].has(key)) throw refusal("keyUnused", section, key, config.slice);
  for (const [key, pair] of context.stated.inPlaceOf) if (!context.root.doors.some((each) => each.kind === "Event" && each.js === pair.event)) throw refusal("inPlaceOfNoDoor", key, pair.event, config.slice);
  const { enums, unions } = nameEnums(context);
  const entries = [...context.classes.values()];
  const generic = config.generic === "TValue";
  const bound = new Set<string>();
  for (let grew = generic; grew; ) {
    const binding = entries.filter((entry) => !bound.has(entry.name) && bindsValue(entry, bound));
    for (const entry of binding) bound.add(entry.name);
    grew = binding.length > 0;
  }
  const root: Owner = { name: config.slice, module: config.root.module, mirror: config.root.name, doc: xml(config.summary), valueBound: generic, evented: true, doors: context.root.doors };
  const classes = entries.map(
    (entry): Owner => ({ name: entry.name, module: entry.module, mirror: entry.mirror, doc: summary(entry.doc, "What EJ2 passes or holds as " + entry.mirror + "."), valueBound: bound.has(entry.name), evented: entry.evented, doors: entry.doors }),
  );
  for (const owner of [root, ...classes]) refuseClashes(owner);
  return { slice: config.slice, generic, partial: config.handPart !== undefined, input, root, classes, records: recordList(context), enums, unions, verdicts: context.verdicts };
}
