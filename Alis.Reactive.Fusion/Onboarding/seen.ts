import { door, nested, skip, synthetic, type ClassEntry, type Context } from "./context.ts";
import { xml } from "./docs.ts";
import { BROWSER_FILE, ELEMENT_MEMBERS, EVENT_MEMBERS } from "./ej2.ts";
import { named, type CsType, type Door } from "./ir.ts";
import { csName, identifier } from "./names.ts";
import { nestedMirror } from "./record.ts";
import { integer, shape } from "./shapes.ts";
import { chainTypes, documentedOf, holdsOf, membersOf, typeId } from "./table.ts";

interface SeenMember {
  readonly name: string;
  readonly kind: string;
  readonly optional: boolean;
  readonly readsNull: boolean;
  readonly callable: boolean;
  readonly observed: string;
  readonly refusesNull: boolean;
}

const eventPrefix = "event:";
const letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

export function domEventMirror(context: Context, observed: string): string | null {
  const event = observed.slice(eventPrefix.length);
  if (!observed.startsWith(eventPrefix) || event.length === 0 || !Array.from(event).every((character) => letters.includes(character))) return null;
  const ids = context.table.names.get("lib.dom|" + event) ?? [];
  const [only] = ids;
  return nested(context, ids.length === 1 && only !== undefined ? only : typeId(context.table, "lib.dom", "Event"), EVENT_MEMBERS);
}

function declaredObject(context: Context, owner: ClassEntry, name: string): string | null {
  for (const ref of owner.declaredBy) {
    const member = membersOf(context.table, ref).find((candidate) => candidate.name === name);
    if (member === undefined) continue;
    const parts = shape(context.table, holdsOf(context.table, member.id, "read"), context.rootId).parts;
    const [only] = parts;
    if (parts.length === 1 && only?.kind === "object" && !only.items) return nested(context, only.ref, null);
  }
  return null;
}

export function declareSeen(context: Context, seen: SeenMember, owner: ClassEntry): readonly Door[] {
  if (!identifier(seen.name)) return skip(context, { kind: "skip", owner: owner.name, js: seen.name, reason: "notIdentifier" });
  const declaredOn: readonly string[] = owner.probed ? owner.declaredBy : [owner.key];
  const declarations = declaredOn.flatMap((ref) => membersOf(context.table, ref).filter((candidate) => candidate.name === seen.name));
  if (declarations.some((declared) => documentedOf(context.table, declared.id).hidden)) return skip(context, { kind: "skip", owner: owner.name, js: seen.name, reason: "hidden" });
  const plainObject = !declaredOn.some((ref) => context.table.types.get(ref)?.kind === "class") && context.probe.plain.has(owner.module + "|" + owner.mirror);
  if (declarations.length === 0 && !plainObject) {
    const chained = (context.probe.chains.get(owner.module + "|" + owner.mirror) ?? []).flatMap((name) => chainTypes(context.table, name));
    const onChain = chained.flatMap((ref) => membersOf(context.table, ref).filter((candidate) => candidate.name === seen.name));
    if (!onChain.some((declared) => !documentedOf(context.table, declared.id).hidden)) return skip(context, { kind: "skip", owner: owner.name, js: seen.name, reason: onChain.length > 0 ? "hidden" : "notPublic" });
  }
  const readsNull = seen.readsNull || declarations.some((declared) => declared.readsNull || context.table.defaultNull.has(declared.id));
  const member = { owner: owner.name, js: seen.name, cs: csName(seen.name, owner.name), doc: "Gets " + xml(seen.name) + ", which EJ2 passes here at run time (seen by the probe)." };
  const kind = seen.kind === "readonly" || (readsNull && seen.refusesNull) ? "ReadOnly" : "Property";
  if (seen.callable) return door(context, { kind: "Method", ...member, rowGeneric: false, optional: seen.optional, parameters: [], pins: [] });
  const value = (type: CsType, rowGeneric: boolean): readonly Door[] => door(context, { kind, ...member, type, rowGeneric, optional: seen.optional });
  const live = (form: "LiveObject" | "LiveObjects", mirror: string | null): readonly Door[] =>
    mirror === null ? skip(context, { kind: "skip", owner: owner.name, js: seen.name, reason: "twin" }) : door(context, { kind: form, ...member, mirror, optional: seen.optional, nullable: readsNull });
  switch (seen.observed) {
    case "string":
      return value(named("string", [], readsNull), false);
    case "number":
      return value(named(integer(seen.name) ? "int" : "double", [], readsNull), false);
    case "boolean":
      return value(named("bool", [], readsNull), false);
    case "value":
      return context.config.generic === "TValue" ? value(named("TValue", [], readsNull), false) : skip(context, { kind: "skip", owner: owner.name, js: seen.name, reason: "noTValue" });
    case "row":
      return value(named("TRow", [], readsNull), true);
    case "rows":
      return value(named("IReadOnlyList", [named("TRow")]), true);
    case "element":
      return live("LiveObject", nested(context, typeId(context.table, "lib.dom", "HTMLElement"), ELEMENT_MEMBERS));
    case "elements":
      return live("LiveObjects", nested(context, typeId(context.table, "lib.dom", "HTMLElement"), ELEMENT_MEMBERS));
    case "file":
      return live("LiveObject", BROWSER_FILE);
    case "object": {
      const declared = declaredObject(context, owner, seen.name);
      if (declared !== null) return live("LiveObject", declared);
      const mirror = nestedMirror(context.root.mirror, owner.mirror, seen.name);
      if (!context.probe.types.has(owner.module + "|" + mirror)) return skip(context, { kind: "skip", owner: owner.name, js: seen.name, reason: "undescribed" });
      return live("LiveObject", synthetic(context, mirror, [owner.name + member.cs], owner.module, []));
    }
  }
  const event = domEventMirror(context, seen.observed);
  if (event === null) return skip(context, { kind: "skip", owner: owner.name, js: seen.name, reason: "probeSaw", observed: seen.observed });
  return live("LiveObject", event);
}
