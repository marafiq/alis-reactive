import type { Context, EnumEntry, Union } from "./context.ts";
import { summary } from "./docs.ts";
import { named, type CsType, type Enum } from "./ir.ts";
import { enumMember, identifier, modulePascal, parameter, pascal } from "./names.ts";
import { refusal } from "./reasons.ts";
import { documentedOf } from "./table.ts";

export interface Naming {
  readonly alias: string | undefined;
  readonly owner: string | undefined;
}

const digits = "0123456789";
const modelEnding = "Model";

function smallest(values: ReadonlySet<string>): string | undefined {
  return [...values].toSorted()[0];
}

function integerText(text: string): boolean {
  const unsigned = text.startsWith("-") ? text.slice(1) : text;
  return unsigned.length > 0 && Array.from(unsigned).every((character) => digits.includes(character));
}

export function enumOf(context: Context, member: string, values: readonly string[], naming: Naming): CsType {
  const sorted = values.toSorted();
  const key = sorted.join("|");
  const union = context.unions.get(key) ?? { key, id: context.unions.size, values: sorted, aliases: new Set<string>(), members: new Set<string>(), owners: new Set<string>() };
  if (naming.alias !== undefined) union.aliases.add(naming.alias);
  else union.members.add(pascal(member));
  if (naming.owner !== undefined && naming.owner.length > 0) union.owners.add(pascal(naming.owner.endsWith(modelEnding) ? naming.owner.slice(0, -modelEnding.length) : naming.owner));
  context.unions.set(key, union);
  return { kind: "union", id: union.id, nullable: false };
}

export function enumOfStated(context: Context, name: string, values: Readonly<Record<string, string>>): CsType {
  const full = context.config.slice + name;
  const entry: EnumEntry = { name: full, ref: null, values: Object.entries(values).map(([cs, js]) => ({ js, cs })), numeric: false, doc: "" };
  const existing = context.enums.get(full);
  const same =
    existing?.ref === null &&
    existing.values.length === entry.values.length &&
    existing.values.every((value, index) => {
      const other = entry.values[index];
      return other?.js === value.js && other.cs === value.cs;
    });
  if (existing !== undefined && !same) throw refusal("statedEnumsShareName", full);
  context.enums.set(full, entry);
  return named(full);
}

export function enumOfType(context: Context, ref: string): CsType {
  const existing = [...context.enums.values()].find((entry) => entry.ref === ref);
  if (existing !== undefined) return named(existing.name);
  const type = context.table.types.get(ref);
  if (type === undefined) throw refusal("noType", ref);
  const plain = context.config.slice + type.bare;
  const name = context.enums.has(plain) ? context.config.slice + modulePascal(type.module) + type.bare : plain;
  if (context.enums.has(name)) throw refusal("typeEnumsShareName", name);
  const values = (context.table.enums.get(ref) ?? []).map((value) => ({ js: value.value, cs: enumMember(value.name) }));
  context.enums.set(name, { name, ref, values, numeric: values.every((value) => integerText(value.js)), doc: documentedOf(context.table, ref).text });
  return named(name);
}

function unionNames(context: Context): ReadonlyMap<number, string> {
  const unions = [...context.unions.values()];
  const typeEnums = new Set(context.enums.keys());
  const slice = context.config.slice;
  const base = (union: Union): string => smallest(union.aliases) ?? smallest(union.members) ?? "Value";
  const names = new Map<number, string>();
  const groups = new Map<string, Union[]>();
  for (const union of unions.toSorted((left, right) => (left.key < right.key ? -1 : 1))) groups.set(base(union), [...(groups.get(base(union)) ?? []), union]);
  for (const [name, group] of groups) {
    const [only] = group;
    if (group.length === 1 && only !== undefined && !typeEnums.has(slice + name)) {
      names.set(only.id, slice + name);
      continue;
    }
    for (const union of group) {
      const qualified = slice + (smallest(union.owners) ?? "") + name;
      if ([...names.values()].includes(qualified) || typeEnums.has(qualified)) throw refusal("unionsShareName", qualified, group.map((other) => other.key));
      names.set(union.id, qualified);
    }
  }
  return names;
}

function literalMembers(name: string, values: readonly string[]): readonly { readonly js: string; readonly cs: string }[] {
  const taken = new Map<string, string>();
  return values.map((value) => {
    const cs = enumMember(value);
    const first = taken.get(cs);
    if (first === undefined) {
      taken.set(cs, value);
      return { js: value, cs };
    }
    const own = parameter(value);
    if (!identifier(value) || taken.has(own)) throw refusal("enumMembersShareName", name, cs, [first, value]);
    taken.set(own, value);
    return { js: value, cs: own };
  });
}

export function nameEnums(context: Context): { readonly enums: readonly Enum[]; readonly unions: readonly string[] } {
  const names = unionNames(context);
  const unions = [...context.unions.values()].map((union) => {
    const name = names.get(union.id) ?? "";
    context.enums.set(name, { name, ref: null, values: literalMembers(name, union.values), numeric: false, doc: "" });
    return name;
  });
  const enums = [...context.enums.values()]
    .toSorted((left, right) => (left.name < right.name ? -1 : left.name > right.name ? 1 : 0))
    .map((entry) => ({ name: entry.name, numeric: entry.numeric, doc: summary(entry.doc, "The values EJ2 takes here, written by name."), values: entry.values }));
  return { enums, unions };
}
