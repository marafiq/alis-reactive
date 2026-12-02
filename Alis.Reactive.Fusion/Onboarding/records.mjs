import { ROWS, identifier, pascal, summary } from "./rules.mjs";
import { branches, modulePascal, shape } from "./shapes.mjs";
import { holdsOf, membersOf } from "./table.mjs";

const valueType = (branch, recordOf) => {
  switch (branch.kind) {
    case "value": case "values": return branch.cs;
    case "row": return "TRow";
    case "rows": return "IReadOnlyList<TRow>";
    case "object": return recordOf(branch.ref);
    case "objects": { const record = recordOf(branch.ref); return record === null ? null : "IReadOnlyList<" + record + ">"; }
    default: return null;
  }
};

export function recordWriter(model, config, context, rootId, alias) {
  const records = new Map();
  const building = new Set();
  function recordOf(ref) {
    if (records.has(ref)) { const entry = records.get(ref); return entry === null ? null : entry.name + (entry.generic ? "<TRow>" : ""); }
    const type = model.types.get(ref);
    if (!["interface", "alias"].includes(type?.kind) || building.has(ref)) return null;
    building.add(ref);
    const members = [];
    let plain = true;
    for (const member of membersOf(model, ref)) {
      const documented = model.documented.get(member.id) ?? {};
      if (documented.hidden || documented.deprecated) continue;
      if (!identifier(member.name)) { if (member.optional) continue; plain = false; break; }
      if (member.kind === "method" || member.callable) { plain = false; break; }
      const parts = shape(model, holdsOf(model, member.id, "read"), rootId).parts;
      const found = branches(context, parts, member.name, { alias: alias(documented.typeText), owner: type.name });
      const rows = ROWS.has(member.name) ? found.find((branch) => branch.kind === "rows" || branch.kind === "row") : undefined;
      const cs = rows !== undefined ? valueType(rows, recordOf) : found.length === 1 ? valueType(found[0], recordOf) : null;
      if (cs === null && member.optional) continue;
      if (cs === null) { plain = false; break; }
      members.push({ name: member.name, cs: pascal(member.name), type: cs, optional: member.optional || member.readsNull, doc: summary(documented.text, "EJ2's " + member.name + ".") });
    }
    building.delete(ref);
    if (!plain || members.length === 0) { records.set(ref, null); return null; }
    const bare = type.name.replace(/#[0-9]+$/, "").replace(/^I(?=[A-Z])/, "");
    const name = [config.slice + bare, config.slice + modulePascal(type.module) + bare].find((candidate) => ![...records.values()].some((entry) => entry?.name === candidate));
    if (name === undefined) throw new Error("two EJ2 types of one module are both written as the record " + config.slice + bare);
    const entry = { name, ref, module: type.module, mirror: type.name, generic: members.some((member) => /(^|<)TRow(>|$)/.test(member.type)), members, doc: model.documented.get(ref)?.text };
    records.set(ref, entry);
    return name + (entry.generic ? "<TRow>" : "");
  }
  return { recordOf, records: () => [...records.values()].filter((entry) => entry !== null).sort((left, right) => left.name < right.name ? -1 : 1) };
}
