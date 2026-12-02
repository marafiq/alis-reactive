import { holdsOf, membersOf, parametersOf, signaturesOf, typeId } from "./table.mjs";
import { camel, csName, ELEMENT_MEMBERS, enumMember, EVENT_MEMBERS, FIELDS, identifier, integer, parameter, pascal, PLUMBING, product, RESERVED, ROWS, HIDDEN_LIVE, SHARED_REASON, TWIN, summary, TEMPLATE_ARGUMENTS, xml } from "./rules.mjs";
import { branches, isTemplate, modulePascal, shape, sharedOnly, untypedFunction, usableValue } from "./shapes.mjs";
import { recordWriter } from "./records.mjs";
import { emptyProbe } from "./observed.mjs";

const smallest = (set) => [...set].sort()[0];
const FORM_ORDER = ["string", "value", "values", "element", "elements", "object", "objects"];
const VALUE_SUFFIX = { double: "Number", int: "Number", bool: "Boolean", DateTime: "Date" };
const FORM_SUFFIX = { values: "List", element: "Element", elements: "Elements", object: "Object", objects: "Objects" };
const alias = (text) => /^[A-Z][A-Za-z0-9]*$/.test(text ?? "") ? text : undefined;

function nameUnions(unions, typeEnums, slice) {
  const base = (union) => smallest(union.aliases) ?? smallest(union.members) ?? "Value";
  const names = new Map();
  const groups = new Map();
  for (const union of [...unions].sort((left, right) => left.key < right.key ? -1 : 1)) groups.set(base(union), [...(groups.get(base(union)) ?? []), union]);
  for (const [name, group] of groups) {
    if (group.length === 1 && !typeEnums.has(slice + name)) { names.set(group[0].token, slice + name); continue; }
    for (const union of group) {
      const qualified = slice + (smallest(union.owners) ?? "") + name;
      if ([...names.values()].includes(qualified) || typeEnums.has(qualified)) throw new Error("two unions of literals are both named " + qualified + "; add the rule that tells them apart: " + group.map((other) => other.key).join(" and "));
      names.set(union.token, qualified);
    }
  }
  return names;
}

export function generate(model, config, probe = emptyProbe()) {
  const rootId = typeId(model, config.root.module, config.root.name);
  const classes = new Map();
  const enums = new Map();
  const coverage = [];
  const rootMembers = membersOf(model, rootId);
  const taken = new Set([config.slice, ...rootMembers.map((m) => pascal(m.name))]);
  const classNames = new Set();
  const className = (candidates) => {
    const name = candidates.find((candidate) => !taken.has(candidate) && !classNames.has(candidate) && !RESERVED.has(candidate));
    if (name === undefined) throw new Error("no free class name among " + candidates.join(", ") + "; add the rule that tells them apart");
    classNames.add(name);
    return name;
  };
  const unions = new Map();
  const context = {
    enumOf(member, values, naming = {}) {
      const key = values.slice().sort().join("|");
      const union = unions.get(key) ?? { key, token: "@@union" + unions.size + "@@", values: values.slice().sort(), aliases: new Set(), members: new Set(), owners: new Set() };
      if (naming.alias) union.aliases.add(naming.alias);
      else union.members.add(pascal(member));
      if (naming.owner) union.owners.add(pascal(naming.owner.replace(/#[0-9]+$/, "").replace(/Model$/, "")));
      unions.set(key, union);
      return union.token;
    },
    enumOfStated(name, values) {
      const full = config.slice + name;
      const entry = { name: full, values: Object.entries(values).map(([cs, js]) => ({ js, cs })), numeric: false };
      const existing = enums.get(full);
      if (existing !== undefined && JSON.stringify(existing.values) !== JSON.stringify(entry.values)) throw new Error("two stated enums are both written as " + full);
      enums.set(full, entry);
      return full;
    },
    enumOfType(ref) {
      const type = model.types.get(ref);
      const existing = [...enums.values()].find((entry) => entry.ref === ref);
      if (existing) return existing.name;
      let name = config.slice + type.name.replace(/#[0-9]+$/, "");
      if (enums.has(name)) name = config.slice + modulePascal(type.module) + type.name.replace(/#[0-9]+$/, "");
      if (enums.has(name)) throw new Error("two EJ2 enums are both written as " + name);
      const values = (model.enums.get(ref) ?? []).map((value) => ({ js: value.value, cs: enumMember(value.name), member: value.name }));
      enums.set(name, { name, ref, values, numeric: values.every((value) => /^-?[0-9]+$/.test(value.js)), doc: model.documented.get(ref)?.text });
      return name;
    },
  };
  const writer = recordWriter(model, config, context, rootId, alias);
  const queue = [];
  const nested = (ref, depth, wanted, only) => {
    if (classes.has(ref)) return classes.get(ref).name;
    if (twin(ref)) return null;
    const type = model.types.get(ref);
    const base = wanted ?? pascal(type.name.replace(/#[0-9]+$/, ""));
    const name = className([base, base + "Object", modulePascal(type.module) + base, modulePascal(type.module) + base + "Object"]);
    const entry = { name, ref, module: type.module, mirror: type.name, depth, members: [], doc: model.documented.get(ref)?.text, probed: false, only };
    classes.set(ref, entry);
    queue.push(entry);
    return name;
  };
  const synthetic = (mirror, wanted, module = config.root.module) => {
    const key = module + "|" + mirror;
    if (classes.has(key)) return classes.get(key).name;
    const entry = { name: className(Array.isArray(wanted) ? wanted : [wanted, wanted + "Object"]), ref: key, module, mirror, depth: 1, members: [], doc: undefined, probed: true };
    classes.set(key, entry);
    queue.push(entry);
    return entry.name;
  };
  const twin = (ref) => { const type = model.types.get(ref); return type !== undefined && (model.names.get(type.module + "|" + type.name) ?? []).length > 1; };
  const hiddenLive = (ref) => model.documented.get(ref)?.hidden === true && membersOf(model, ref).some((member) => {
    const documented = model.documented.get(member.id) ?? {};
    return !documented.hidden && !documented.deprecated && (member.kind === "method" || member.callable);
  });
  const payload = (holds, mirror, wanted, depth) => {
    const found = branches(context, shape(model, holds, rootId).parts, "");
    const object = found.find((branch) => branch.kind === "object");
    if (found.length === 1 && object) return nested(object.ref, depth, null);
    if (probe.types.has(config.root.module + "|" + mirror)) return synthetic(mirror, wanted);
    return null;
  };

  const used = { fixed: new Set(), literals: new Set(), returns: new Set(), arguments: new Set() };
  if ((config.valueTyped ?? []).length > 0 && config.generic !== "TValue") throw new Error("valueTyped names members of the value's type, and " + config.slice + " has no generic value");
  const valueTyped = new Set(config.valueTyped ?? []);
  const keyed = (section, key) => { const value = config[section]?.[key]; if (value !== undefined) used[section].add(key); return value; };
  const root = { name: config.slice, ref: rootId, members: [], depth: 0, module: config.root.module, mirror: config.root.name };
  for (const member of rootMembers) root.members.push(...declare(member, root, 1));
  while (queue.length > 0) {
    const entry = queue.shift();
    if (entry.probed) {
      for (const seen of probe.members.get(entry.ref) ?? []) entry.members.push(...declareSeen(seen, entry));
      continue;
    }
    const names = new Set();
    for (const member of membersOf(model, entry.ref)) { if (entry.only && !entry.only.includes(member.name)) continue; names.add(member.name); entry.members.push(...declare(member, entry, entry.depth + 1)); }
    if (!entry.only) for (const seen of probe.members.get(entry.module + "|" + entry.mirror) ?? []) if (!names.has(seen.name)) entry.members.push(...declareSeen(seen, entry));
  }
  if (config.input) {
    const rows = coverage.filter((row) => row[0] === config.slice);
    const held = rows.filter((row) => row[1] === config.input.value);
    if (!held.some((row) => row[2] === "door" && /^(Property|ReadOnly|LiveObjects)</.test(row[3]))) throw new Error("input names " + config.input.value + ", which has no readable door on " + config.slice + (held.length === 0 ? ": no member of that name" : ": " + held.map((row) => row[3]).join("; ")));
    if (!rows.some((row) => row[1] === config.input.committedBy && row[2] === "door" && /^Event(<|$)/.test(row[3]))) throw new Error("input names the event " + config.input.committedBy + ", which " + config.slice + " has no event door for");
  }
  for (const name of valueTyped) throw new Error("valueTyped names " + name + ", which no member of " + config.slice + " holds");
  for (const section of Object.keys(used)) for (const key of Object.keys(config[section] ?? {})) if (!used[section].has(key)) throw new Error(section + " names " + key + ", which no " + (section === "arguments" ? "member" : "method") + " of " + config.slice + " takes");
  const named = nameUnions([...unions.values()], new Set(enums.keys()), config.slice);
  for (const union of unions.values()) enums.set(named.get(union.token), { name: named.get(union.token), key: union.key, values: union.values.map((value) => ({ js: value, cs: enumMember(value) })), numeric: false });
  const resolve = (text) => text.replace(/@@union[0-9]+@@/g, (token) => named.get(token));
  const resolveAll = (value) => typeof value === "string" ? resolve(value) : Array.isArray(value) ? value.map(resolveAll) : value !== null && typeof value === "object" ? Object.fromEntries(Object.entries(value).map(([key, inner]) => [key, resolveAll(inner)])) : value;
  for (const owner of [root, ...classes.values()]) {
    const named = new Map();
    for (const { line } of owner.members) {
      const head = line.split(" => ")[0];
      const call = head.endsWith(")");
      const name = (call ? head.slice(0, head.indexOf("(")) : head).split(" ").pop().replace(/<.*$/, "");
      const key = call ? name + head.slice(head.indexOf("(")) : name;
      const others = named.get(name) ?? [];
      if (others.some((other) => !other.call || !call || other.key === key)) throw new Error(owner.name + " would hold two members named " + name + ": " + [...others.map((other) => other.line), line].join(" | "));
      named.set(name, [...others, { call, key, line }]);
    }
  }
  return resolveAll({ root, classes: [...classes.values()], records: writer.records(), enums: [...enums.values()].sort((left, right) => left.name < right.name ? -1 : left.name > right.name ? 1 : 0), coverage });

  function skip(member, owner, reason) {
    coverage.push([owner.name, member.name, "skip", reason]);
    return [];
  }
  function door(member, owner, line, doc) {
    coverage.push([owner.name, member.name, "door", line.split(" => ")[1]?.split("(")[0] ?? line]);
    return [{ doc, line }];
  }
  function flags(member, extra = []) {
    const list = [];
    if (camel(member.cs ?? csName(member)) !== member.name) list.push("name: \"" + member.name + "\"");
    if (member.optional) list.push("optional: true");
    return [...list, ...extra];
  }
  function eventFlags(member) {
    return flags({ ...member, optional: false });
  }
  function declare(member, owner, depth) {
    const documented = model.documented.get(member.id) ?? {};
    if (documented.hidden) return skip(member, owner, "@hidden");
    if (documented.deprecated) return skip(member, owner, "@deprecated");
    if (owner === root && PLUMBING.has(member.name)) return skip(member, owner, "EJ2 base plumbing");
    if (!identifier(member.name)) return skip(member, owner, "not a C# identifier");
    const cs = csName(member, owner);
    member = { ...member, cs };
    const doc = summary(documented.text, "Mirrors EJ2's " + member.name + ".");
    if (member.kind === "method") return method(member, owner, cs, doc, depth);
    const read = holdsOf(model, member.id, member.kind === "writeonly" ? "write" : "read");
    const value = shape(model, read, rootId);
    if (sharedOnly(value.parts)) return skip(member, owner, SHARED_REASON);
    if (model.promised.has(member.id)) return skip(member, owner, "holds a promise: a member that holds a promise is not supported");
    if (value.parts.some((p) => p.s === "function")) return callable(member, owner, cs, doc, depth);
    if (untypedFunction(value.parts, member.name)) return skip(member, owner, "a Function EJ2 gives no signature");
    if (isTemplate(value.parts, member.name)) return template(member, owner, cs, doc);
    if (owner === root && valueTyped.has(member.name)) {
      valueTyped.delete(member.name);
      const type = "TValue" + (member.readsNull || model.defaultNull.has(member.id) ? "?" : "");
      const valueKind = member.kind === "readonly" ? "ReadOnly" : member.kind === "writeonly" ? "WriteOnly" : "Property";
      return door(member, owner, "public " + valueKind + "<" + type + "> " + cs + " => " + valueKind + "<" + type + ">(" + flags(member).join(", ") + ");", doc);
    }
    if (config.input && owner === root && member.name === config.input.value && config.generic === "TValue") {
      const type = "TValue" + (member.readsNull || model.defaultNull.has(member.id) ? "?" : "");
      return door(member, owner, "public Property<" + type + "> " + cs + " => Property<" + type + ">(" + flags(member).join(", ") + ");", doc);
    }
    const branched = branches(context, value.parts, member.name, { alias: alias(documented.typeText), owner: owner.mirror });
    const found = branched.length > 1 && branched.every((branch) => branch.kind === "element") ? [{ kind: "element", ref: typeId(model, "lib.dom", "HTMLElement"), cs: "HTMLElement" }]
      : branched.length > 1 && branched.every((branch) => branch.kind === "object" && branch.dom === EVENT_MEMBERS) ? [{ kind: "object", ref: typeId(model, "lib.dom", "Event"), cs: "Event", dom: EVENT_MEMBERS }]
      : branched;
    const seen = (probe.members.get(owner.module + "|" + owner.mirror) ?? []).find((other) => other.name === member.name);
    const confirmsUnion = found.length > 1 && seen?.observed.startsWith("mixed:");
    const rowOrRows = ROWS.has(member.name) && found.length === 2 && found.some((branch) => branch.kind === "row") && found.some((branch) => branch.kind === "rows");
    const pair = twoForms(found);
    const inputUnion = owner === root && config.input?.value === member.name && found.length > 1 && found.every((branch) => branch.kind === "value");
    if (seen && (owner !== root || inputUnion) && !rowOrRows && pair === null && (["row", "rows", "value"].includes(seen.observed) || (found.length !== 1 && !confirmsUnion) || found.every((branch) => branch.kind === "weak" || branch.kind === "row" || branch.kind === "rows"))) return declareSeen({ ...seen, optional: member.optional, refusesNull: !member.writesNull }, owner);
    const kind = member.kind === "readonly" ? "ReadOnly" : member.kind === "writeonly" ? "WriteOnly" : "Property";
    const takesNull = owner === root && probe.takesNull.has(config.root.module + "|" + config.root.name + "|" + member.name);
    const nullable = member.readsNull || model.defaultNull.has(member.id) || takesNull || seen?.readsNull === true;
    const access = nullable && !member.writesNull && !takesNull && kind === "Property" ? "ReadOnly" : kind;
    if (rowOrRows) {
      const row = "TRow" + (nullable ? "?" : "");
      const list = { ...member, cs: cs + "Rows" };
      return [
        ...door(member, owner, "public " + access + "<" + row + "> " + cs + "<TRow>() => " + access + "<" + row + ">(" + flags(member).join(", ") + ");", doc),
        ...door(list, owner, "public " + kind + "<IReadOnlyList<TRow>> " + list.cs + "<TRow>() => " + kind + "<IReadOnlyList<TRow>>(" + flags(list).join(", ") + ");", doc),
      ];
    }
    if (ROWS.has(member.name) && (value.parts.some((p) => p.items && p.s === "weak") || found.some((branch) => branch.kind === "rows"))) {
      const rows = "IReadOnlyList<TRow>" + (nullable ? "?" : "");
      const records = found.filter((branch) => branch.kind === "object" && writer.recordOf(branch.ref) !== null).map((branch) => ({ name: cs + model.types.get(branch.ref).name.replace(/^I(?=[A-Z])/, ""), type: writer.recordOf(branch.ref) }));
      return [
        ...door(member, owner, "public " + access + "<" + rows + "> " + cs + "<TRow>() => " + access + "<" + rows + ">(" + flags(member).join(", ") + ");", doc),
        ...records.flatMap((record) => door({ ...member, cs: record.name }, owner, "public WriteOnly<" + record.type + "> " + record.name + "<TRow>() => WriteOnly<" + record.type + ">(" + flags({ ...member, cs: record.name }).join(", ") + ");", doc)),
      ];
    }
    if (found.length > 1 && member.kind !== "readonly" && found.every((branch) => branch.kind === "value") && found.some((branch) => branch.cs === "string")) {
      const suffix = { string: "", double: "Number", int: "Number", bool: "Boolean" };
      return found.filter((branch) => suffix[branch.cs] !== undefined).flatMap((branch) => door({ ...member, cs: cs + suffix[branch.cs] }, owner, "public WriteOnly<" + branch.cs + (takesNull ? "?" : "") + "> " + cs + suffix[branch.cs] + " => WriteOnly<" + branch.cs + (takesNull ? "?" : "") + ">(" + flags({ ...member, cs: cs + suffix[branch.cs] }).join(", ") + ");", doc));
    }
    if (pair !== null) {
      const second = cs + pair.suffix;
      if (owner === root && classNames.has(second)) throw new Error(member.name + ": the door " + second + " and a nested class share a name; add the rule that tells them apart");
      if (owner === root) taken.add(second);
      return [...single(member, owner, pair.first, cs, doc, depth, kind, access, nullable), ...single({ ...member, cs: second }, owner, pair.second, second, doc, depth, kind, access, nullable)];
    }
    if (found.length !== 1) return skip(member, owner, found.length === 0 ? "holds no value" : "a union of " + found.map((b) => b.kind + (b.cs ? " " + b.cs : "")).join(", "));
    return single(member, owner, found[0], cs, doc, depth, kind, access, nullable);
  }
  function twoForms(found) {
    if (found.length !== 2 || found.every((branch) => branch.kind === "value")) return null;
    const rank = (branch) => FORM_ORDER.indexOf(branch.kind === "value" && branch.cs === "string" ? "string" : branch.kind);
    if (found.some((branch) => rank(branch) === -1)) return null;
    const [first, second] = found.slice().sort((left, right) => rank(left) - rank(right));
    const suffix = second.kind === "value" ? VALUE_SUFFIX[second.cs] : FORM_SUFFIX[second.kind];
    return suffix === undefined || rank(first) === rank(second) ? null : { first, second, suffix };
  }
  function single(member, owner, branch, cs, doc, depth, kind, access, nullable) {
    switch (branch.kind) {
      case "value": case "values": {
        const type = branch.cs + (nullable ? "?" : "");
        return door(member, owner, "public " + access + "<" + type + "> " + cs + " => " + access + "<" + type + ">(" + flags(member).join(", ") + ");", doc);
      }
      case "row": case "rows": {
        const type = branch.kind === "rows" ? "IReadOnlyList<TRow>" : "TRow" + (nullable ? "?" : "");
        const rowKind = branch.kind === "row" ? access : kind;
        return door(member, owner, "public " + rowKind + "<" + type + "> " + cs + "<TRow>() => " + rowKind + "<" + type + ">(" + flags(member).join(", ") + ");", doc);
      }
      case "object": case "objects": case "element": case "elements": {
        const mapped = keyed("arguments", model.types.get(branch.ref)?.name);
        if (mapped !== undefined && owner === root) return door(member, owner, "public WriteOnly<" + mapped + "> " + cs + "<TRow>() => WriteOnly<" + mapped + ">(" + flags(member).join(", ") + ");", doc);
        if (member.kind === "writeonly") return skip(member, owner, "a write-only object");
        if (hiddenLive(branch.ref)) return skip(member, owner, HIDDEN_LIVE);
        const name = branch.kind.startsWith("element") ? nested(branch.ref, depth, null, ELEMENT_MEMBERS) : nested(branch.ref, depth, null, branch.dom);
        if (name === null) return skip(member, owner, TWIN);
        const extra = nullable ? ["nullable: true"] : [];
        return branch.kind === "object" || branch.kind === "element"
          ? door(member, owner, "public " + name + " " + cs + " => LiveObject<" + name + ">(" + flags(member, extra).join(", ") + ");", doc)
          : door(member, owner, "public LiveObjects<" + name + "> " + cs + " => LiveObjects<" + name + ">(" + flags(member, extra).join(", ") + ");", doc);
      }
      default: return skip(member, owner, describe(branch));
    }
  }
  function describe(branch) {
    return { weak: "untyped (any or Object), not observed by the probe", promise: "holds a promise: a member that holds a promise is not supported", domevent: "a DOM event", self: "the component itself" }[branch.kind] ?? "holds " + branch.kind + (branch.cs ? " " + branch.cs : "");
  }
  function positional(member, wanted, template) {
    const seen = (probe.arguments.get(member.name) ?? []).filter((argument) => argument.observed !== "object");
    if (template && (probe.arguments.get(member.name) ?? []).some((argument) => argument.position === 0) && !seen.some((argument) => argument.position === 0)) seen.push({ position: 0, observed: "row", readsNull: false });
    const first = seen.find((argument) => argument.position === 0);
    if (first?.observed.startsWith("event:")) return { name: declareSeen({ name: "event", observed: first.observed, kind: "readonly" }, { name: wanted, mirror: "", module: "" }, true) };
    const named = seen.filter((argument) => !template || (argument.position < TEMPLATE_ARGUMENTS.length && argument.position !== 1));
    if (named.length === 0 || !named.some((argument) => argument.position === 0 || template)) return null;
    const mirror = config.root.name + "." + member.name;
    const key = config.root.module + "|" + mirror;
    if (!classes.has(key)) {
      const entry = { name: className([wanted, wanted + "Object"]), ref: key, module: config.root.module, mirror, depth: 1, members: [], doc: undefined, probed: true, positional: true };
      classes.set(key, entry);
      queue.push(entry);
      for (const argument of named) {
        const js = template ? TEMPLATE_ARGUMENTS[argument.position] : "argument" + argument.position;
        const type = { string: "string", number: integer(js) ? "int" : "double", boolean: "bool", row: "TRow", value: "TValue" }[argument.observed];
        if (type === undefined) { coverage.push([entry.name, js, "skip", "argument " + argument.position + " holds " + argument.observed]); continue; }
        const nullable = argument.readsNull ? "?" : "";
        const cs = pascal(js);
        const line = type === "TRow" ? "public ReadOnly<TRow" + nullable + "> " + cs + "<TRow>() => Argument<TRow" + nullable + ">(" + argument.position + ");" : "public ReadOnly<" + type + nullable + "> " + cs + " => Argument<" + type + nullable + ">(" + argument.position + ");";
        coverage.push([entry.name, js, "door", "Argument"]);
        entry.members.push({ doc: "Gets argument " + argument.position + " EJ2 passes here (seen by the probe).", line });
      }
    }
    return { name: classes.get(key).name };
  }
  function callable(member, owner, cs, doc, depth) {
    const signatures = signaturesOf(model, member.id);
    if (signatures.length === 0) return skip(member, owner, "a function with no signature");
    const signature = signatures[0];
    const first = parametersOf(model, signature.id)[0];
    const holds = first ? holdsOf(model, first.id, "value") : [];
    const answer = branches(context, shape(model, holdsOf(model, signature.id, "returns"), rootId).parts, "");
    const mirror = config.root.name + "." + member.name;
    if (first && branches(context, shape(model, holds, rootId).parts, "").some((branch) => branch.kind === "object" && twin(branch.ref))) return skip(member, owner, "its payload is " + TWIN);
    const args = positional(member, cs + "EventArgs", false)?.name ?? (first ? payload(holds, mirror, cs + "EventArgs", depth) : null);
    if (answer.length === 0) {
      if (first && args === null && probe.unraised.has(member.name)) return skip(member, owner, "the probe's gestures did not raise it");
      if (first && args === null) return skip(member, owner, "its payload has no type and the probe saw none");
      return door(member, owner, args === null ? "public Event " + cs + " => Event(" + eventFlags(member).join(", ") + ");" : "public Event<" + args + "> " + cs + " => Event<" + args + ">(" + eventFlags(member).join(", ") + ");", doc);
    }
    if (signature.mode !== "none") return skip(member, owner, "a callback that answers with a promise");
    if (answer.length !== 1 || answer[0].kind !== "value" || args === null) return skip(member, owner, "a callback whose answer or argument has no single type");
    return door(member, owner, "public Callback<" + args + ", " + answer[0].cs + "> " + cs + " => Callback<" + args + ", " + answer[0].cs + ">(" + flags(member).join(", ") + ");", doc);
  }
  function template(member, owner, cs, doc) {
    const mirror = config.root.name + "." + member.name;
    const textType = probe.takesNull.has(config.root.module + "|" + config.root.name + "|" + member.name) ? "string?" : "string";
    const text = door(member, owner, "public WriteOnly<" + textType + "> " + cs + " => WriteOnly<" + textType + ">(" + flags(member).join(", ") + ");", doc);
    const args = positional(member, cs + "Args", true)?.name ?? (probe.types.has(config.root.module + "|" + mirror) ? synthetic(mirror, cs + "Args") : null);
    if (args === null) return [...text, ...skip({ ...member, name: member.name + " as a function" }, owner, "a template the probe never saw called")];
    const callback = { ...member, cs: cs + "Callback" };
    return [...text, ...door(callback, owner, "public Callback<" + args + ", string> " + cs + "Callback => Callback<" + args + ", string>(" + flags(callback).join(", ") + ");", doc)];
  }
  function method(member, owner, cs, doc, depth) {
    if (probe.threw.has(owner.module + "|" + owner.mirror + "|" + member.name)) return skip(member, owner, "EJ2 threw on the probe's sample call, so whether it returns its receiver is unknown");
    const lines = [];
    const signatures = new Set();
    for (const signature of signaturesOf(model, member.id)) {
      const named = keyed("returns", member.name);
      const returnedParts = named === undefined ? shape(model, holdsOf(model, signature.id, "returns"), rootId).parts : [{ s: "object", ref: typeId(model, config.root.module, named) }];
      const record = returnedParts.some((p) => p.s === "weak");
      const returned = record ? [{ kind: returnedParts.some((p) => p.s === "weak" && p.items) ? "rows" : "row", cs: "TRow" }] : branches(context, returnedParts, member.name, { owner: owner.mirror });
      const result = signature.mode === "none" ? returned : returned.filter((branch) => ["value", "values", "rows"].includes(branch.kind) || (["object", "objects"].includes(branch.kind) && writer.recordOf(branch.ref) !== null));
      if (result.length > 1) { coverage.push([owner.name, member.name, "skip", "a return that is a union"]); continue; }
      const fixedAt = (p) => keyed("fixed", member.name + "." + p.name);
      const allParameters = parametersOf(model, signature.id);
      const parameters = allParameters.filter((p) => fixedAt(p) === undefined);
      const pinned = allParameters.filter((p) => fixedAt(p) !== undefined);
      if (pinned.length > 0 && allParameters.slice(0, parameters.length).some((p) => fixedAt(p) !== undefined || p.optional)) throw new Error(member.name + ": a fixed parameter follows only required ones");
      const pins = pinned.map((p) => "Fixed(" + JSON.stringify(fixedAt(p)) + ")");
      const options = [];
      const hidden = new Set();
      for (const p of parameters) {
        const parts = p.rest ? [] : shape(model, holdsOf(model, p.id, "value"), rootId).parts;
        const stated = keyed("literals", member.name + "." + p.name);
        const found = stated !== undefined ? [{ kind: "value", cs: context.enumOfStated(pascal(p.name), stated.values) }] : branches(context, parts, p.name ?? "", { alias: alias(p.typeText), owner: owner.mirror }).filter((branch) => usableValue(branch) || (branch.kind === "objects" && writer.recordOf(branch.ref) !== null));
        const typed = found.flatMap((branch) => {
          if (FIELDS.has(p.name) && branch.cs === "IReadOnlyList<string>") return [];
          if (!["object", "objects", "element"].includes(branch.kind)) return [{ ...branch, cs: FIELDS.has(p.name) && branch.cs === "string" ? "Field" : branch.cs }];
          const mapped = keyed("arguments", model.types.get(branch.ref)?.name);
          if (mapped !== undefined) return [{ ...branch, cs: mapped }];
          const record = writer.recordOf(branch.ref);
          if (record !== null) return [{ ...branch, cs: branch.kind === "objects" ? "IReadOnlyList<" + record + ">" : record }];
          if (hiddenLive(branch.ref)) { hidden.add(p.name); return []; }
          const name = nested(branch.ref, depth, null, branch.kind === "element" ? ELEMENT_MEMBERS : branch.dom);
          return name === null ? [] : [{ ...branch, cs: name, source: true }];
        });
        options.push({ p, typed, shared: sharedOnly(parts) });
      }
      if (options.some((option) => option.shared)) { coverage.push([owner.name, member.name, "skip", SHARED_REASON]); continue; }
      const required = options.findIndex((option) => option.typed.length === 0 && !option.p.optional);
      const unusable = options.findIndex((option) => option.typed.length === 0);
      if (required !== -1 && required === unusable) { coverage.push([owner.name, member.name, "skip", "parameter " + options[required].p.name + (hidden.has(options[required].p.name) ? " is " + HIDDEN_LIVE : " has no usable type")]); continue; }
      const longest = unusable === -1 ? options.length : unusable;
      const returnedRecord = ["object", "objects"].includes(result[0]?.kind) ? writer.recordOf(result[0].ref) : null;
      for (let arity = longest; arity >= 0; arity--) {
        if (arity < options.length && !options[arity].p.optional) continue;
        for (const combination of product(options.slice(0, arity).map((option) => option.typed))) {
          const key = combination.map((branch) => branch.cs).join(",");
          if (signatures.has(key)) continue;
          signatures.add(key);
          const names = options.slice(0, arity).map((option) => parameter(option.p.name));
          const generic = combination.some((branch) => branch.cs.includes("TRow")) || result[0]?.kind === "row" || result[0]?.kind === "rows" || (returnedRecord?.includes("TRow") ?? false);
          const list = combination.map((branch, index) => (branch.source ? "TypedSource<" : "Arg<") + branch.cs + "> " + names[index]).join(", ");
          const passed = names.map((name, index) => combination[index].source ? "(Arg<" + combination[index].cs + ">)" + name : name);
          const call = names.length === 0 && pins.length === 0 ? [] : ["[" + [...passed, ...(arity === parameters.length ? pins : [])].join(", ") + "]"];
          const async = signature.mode !== "none";
          const returnedBranch = result[0];
          let line;
          const head = cs + (generic ? "<TRow>" : "") + "(" + list + ")";
          if (returnedBranch === undefined) line = "public void " + head + " => " + (async ? "MethodAsync" : "Method") + "(" + [...call, ...flags(member)].join(", ") + ");";
          else if (returnedBranch.kind === "value" || returnedBranch.kind === "values" || returnedBranch.kind === "row" || returnedBranch.kind === "rows") {
            const type = (returnedBranch.kind === "rows" ? "IReadOnlyList<TRow>" : returnedBranch.cs) + (signature.readsNull || (record && returnedBranch.kind === "row") ? "?" : "");
            line = "public MethodResult<" + type + "> " + head + " => " + (async ? "MethodAsync" : "Method") + "<" + type + ">(" + [...call, ...flags(member)].join(", ") + ");";
          } else if (returnedRecord !== null) {
            const type = (returnedBranch.kind === "objects" ? "IReadOnlyList<" + returnedRecord + ">" : returnedRecord) + (signature.readsNull ? "?" : "");
            line = "public MethodResult<" + type + "> " + head + " => " + (async ? "MethodAsync" : "Method") + "<" + type + ">(" + [...call, ...flags(member)].join(", ") + ");";
          } else if (["object", "objects", "element", "elements"].includes(returnedBranch.kind)) {
            if (hiddenLive(returnedBranch.ref)) { coverage.push([owner.name, member.name, "skip", "returns " + HIDDEN_LIVE]); continue; }
            const name = returnedBranch.kind.startsWith("element") ? nested(returnedBranch.ref, depth, null, ELEMENT_MEMBERS) : nested(returnedBranch.ref, depth, null, returnedBranch.dom);
            if (name === null) { coverage.push([owner.name, member.name, "skip", "returns " + TWIN]); continue; }
            const extra = signature.readsNull ? ["nullable: true"] : [];
            if (returnedBranch.kind === "object" && probe.fluent.has(owner.module + "|" + owner.mirror + "|" + member.name)) line = "public MethodResult<" + name + "> " + head + " => Method<" + name + ">(" + [...call, ...flags(member)].join(", ") + ");";
            else line = returnedBranch.kind === "object" || returnedBranch.kind === "element"
              ? "public " + name + " " + head + " => ReturnedObject<" + name + ">(" + [...call, ...flags(member, extra)].join(", ") + ");"
              : "public LiveObjects<" + name + "> " + head + " => ReturnedObjects<" + name + ">(" + [...call, ...flags(member, extra)].join(", ") + ");";
          } else line = "public void " + head + " => " + (async ? "MethodAsync" : "Method") + "(" + [...call, ...flags(member)].join(", ") + ");";
          lines.push({ doc, line });
        }
      }
    }
    if (lines.length === 0) { if (!coverage.some((row) => row[0] === owner.name && row[1] === member.name)) coverage.push([owner.name, member.name, "skip", "no usable signature"]); return []; }
    coverage.push([owner.name, member.name, "door", lines.length + " overload" + (lines.length === 1 ? "" : "s")]);
    return lines;
  }
  function declareSeen(seen, owner, typeOnly = false) {
    if (!identifier(seen.name)) return skip(seen, owner, "not a C# identifier");
    const cs = csName(seen, owner);
    const doc = "Gets " + xml(seen.name) + ", which EJ2 passes here at run time (seen by the probe).";
    const member = { ...seen, writesNull: seen.readsNull && seen.refusesNull !== true };
    const kind = seen.kind === "readonly" || (seen.readsNull && seen.refusesNull === true) ? "ReadOnly" : "Property";
    if (seen.callable) return door(member, owner, "public void " + cs + "() => Method(" + flags(member).join(", ") + ");", doc);
    const nullable = seen.readsNull ? "?" : "";
    switch (seen.observed) {
      case "string": return door(member, owner, "public " + kind + "<string" + nullable + "> " + cs + " => " + kind + "<string" + nullable + ">(" + flags(member).join(", ") + ");", doc);
      case "number": { const type = (integer(seen.name) ? "int" : "double") + nullable; return door(member, owner, "public " + kind + "<" + type + "> " + cs + " => " + kind + "<" + type + ">(" + flags(member).join(", ") + ");", doc); }
      case "boolean": return door(member, owner, "public " + kind + "<bool" + nullable + "> " + cs + " => " + kind + "<bool" + nullable + ">(" + flags(member).join(", ") + ");", doc);
      case "value": return config.generic === "TValue" ? door(member, owner, "public " + kind + "<TValue" + nullable + "> " + cs + " => " + kind + "<TValue" + nullable + ">(" + flags(member).join(", ") + ");", doc) : skip(seen, owner, "a value with no TValue");
      case "row": return door(member, owner, "public " + kind + "<TRow" + nullable + "> " + cs + "<TRow>() => " + kind + "<TRow" + nullable + ">(" + flags(member).join(", ") + ");", doc);
      case "rows": return door(member, owner, "public " + kind + "<IReadOnlyList<TRow>> " + cs + "<TRow>() => " + kind + "<IReadOnlyList<TRow>>(" + flags(member).join(", ") + ");", doc);
      case "element": { const name = nested(typeId(model, "lib.dom", "HTMLElement"), 1, null, ELEMENT_MEMBERS); return door(member, owner, "public " + name + " " + cs + " => LiveObject<" + name + ">(" + flags(member, seen.readsNull ? ["nullable: true"] : []).join(", ") + ");", doc); }
      case "elements": { const name = nested(typeId(model, "lib.dom", "HTMLElement"), 1, null, ELEMENT_MEMBERS); return door(member, owner, "public LiveObjects<" + name + "> " + cs + " => LiveObjects<" + name + ">(" + flags(member, seen.readsNull ? ["nullable: true"] : []).join(", ") + ");", doc); }
      case "object": {
        const mirror = owner.mirror + "." + seen.name;
        if (!probe.types.has(owner.module + "|" + mirror)) return skip(seen, owner, "an object the probe did not describe");
        const name = synthetic(mirror, [owner.name + cs], owner.module);
        return door(member, owner, "public " + name + " " + cs + " => LiveObject<" + name + ">(" + flags(member, seen.readsNull ? ["nullable: true"] : []).join(", ") + ");", doc);
      }
      default: {
        const event = seen.observed?.match(/^event:([A-Za-z]+)$/)?.[1];
        if (event === undefined) return skip(seen, owner, "the probe saw " + seen.observed);
        const ids = model.names.get("lib.dom|" + event) ?? [];
        const name = nested(ids.length === 1 ? ids[0] : typeId(model, "lib.dom", "Event"), 1, null, EVENT_MEMBERS);
        if (typeOnly) return name;
        return door(member, owner, "public " + name + " " + cs + " => LiveObject<" + name + ">(" + flags(member, seen.readsNull ? ["nullable: true"] : []).join(", ") + ");", doc);
      }
    }
  }
}

export function payloadTarget(model, config, member) {
  const rootId = typeId(model, config.root.module, config.root.name);
  const signature = signaturesOf(model, member.id)[0];
  const first = signature ? parametersOf(model, signature.id)[0] : undefined;
  const parts = first ? shape(model, holdsOf(model, first.id, "value"), rootId).parts : [];
  const object = parts.length === 1 && parts[0].s === "object" && !parts[0].items ? model.types.get(parts[0].ref) : undefined;
  return object ? { module: object.module, mirror: object.name, named: true } : { module: config.root.module, mirror: config.root.name + "." + member.name, named: false };
}

function answers(model, member) {
  const signature = signaturesOf(model, member.id)[0];
  return signature !== undefined && holdsOf(model, signature.id, "returns").some((hold) => hold.text !== "void" && hold.text !== "undefined");
}

export function listened(model, config) {
  const rootId = typeId(model, config.root.module, config.root.name);
  const events = [];
  const templates = [];
  for (const member of membersOf(model, rootId)) {
    if (member.kind === "method" || PLUMBING.has(member.name) || model.documented.get(member.id)?.hidden) continue;
    const parts = shape(model, holdsOf(model, member.id, member.kind === "writeonly" ? "write" : "read"), rootId).parts;
    if (isTemplate(parts, member.name)) templates.push({ member, target: { module: config.root.module, mirror: config.root.name + "." + member.name, named: false } });
    else if (parts.some((p) => p.s === "function")) events.push({ member, target: payloadTarget(model, config, member), answers: answers(model, member) });
  }
  return { events, templates };
}
