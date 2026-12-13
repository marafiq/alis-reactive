import { door, nested, skip, stated, synthetic, type ClassEntry, type Context } from "./context.ts";
import { PLUMBING, TEMPLATE_ANSWER, TEMPLATE_ARGUMENTS } from "./ej2.ts";
import type { Naming } from "./enums.ts";
import { named, type Door } from "./ir.ts";
import { csName, pascal } from "./names.ts";
import { domEventMirror } from "./seen.ts";
import { branches, integer, shape } from "./shapes.ts";
import { declaredTwice, holdsOf, parametersOf, signaturesOf, type TableHold, type TableMember } from "./table.ts";

const unnamed: Naming = { alias: undefined, owner: undefined };

function argumentType(observed: string, js: string): string | undefined {
  switch (observed) {
    case "string":
      return "string";
    case "number":
      return integer(js) ? "int" : "double";
    case "boolean":
      return "bool";
    case "row":
      return "TRow";
    case "value":
      return "TValue";
  }
  return undefined;
}

function payload(context: Context, holds: readonly TableHold[], mirror: string, wanted: string, probed: boolean): string | null {
  const found = branches(context, shape(context.table, holds, context.rootId).parts, "", unnamed);
  const [only] = found;
  if (found.length === 1 && only?.kind === "object") return nested(context, only.ref, null);
  if (!probed) return null;
  const module = context.config.root.module;
  const declaredBy = found.flatMap((branch) => (branch.kind === "object" ? [branch.ref] : []));
  return context.probe.types.has(module + "|" + mirror) ? synthetic(context, mirror, [wanted, wanted + "Object"], module, declaredBy) : null;
}

function positional(context: Context, member: TableMember, wanted: string, template: boolean): string | null {
  const recorded = context.probe.arguments.get(member.name) ?? [];
  const seen = recorded.filter((argument) => argument.observed !== "object");
  if (template && recorded.some((argument) => argument.position === 0) && !seen.some((argument) => argument.position === 0)) seen.push({ position: 0, observed: "row", readsNull: false });
  const first = seen.find((argument) => argument.position === 0);
  if (first?.observed.startsWith("event:") === true) return domEventMirror(context, first.observed);
  const kept = seen.filter((argument) => !template || (argument.position < TEMPLATE_ARGUMENTS.length && argument.position !== 1));
  if (kept.length === 0 || !kept.some((argument) => argument.position === 0 || template)) return null;
  const root = context.config.root;
  const mirror = root.name + "." + member.name;
  const key = root.module + "|" + mirror;
  const known = context.classes.has(key);
  const name = synthetic(context, mirror, [wanted, wanted + "Object"], root.module, []);
  const entry = context.classes.get(key);
  if (known || entry === undefined) return name;
  for (const argument of kept) {
    const js = template ? (TEMPLATE_ARGUMENTS[argument.position] ?? "") : "argument" + String(argument.position);
    const type = argumentType(argument.observed, js);
    if (type === undefined) {
      context.verdicts.push({ kind: "skip", owner: entry.name, js, reason: "argumentHolds", position: argument.position, observed: argument.observed });
      continue;
    }
    entry.doors.push(
      ...door(context, {
        kind: "Argument",
        owner: entry.name,
        js,
        cs: pascal(js),
        doc: "Gets argument " + String(argument.position) + " EJ2 passes here (seen by the probe).",
        type: named(type, [], argument.readsNull),
        position: argument.position,
      }),
    );
  }
  return name;
}

function told(context: Context, js: string, owner: ClassEntry, doc: string): string {
  if (owner !== context.root) return doc;
  const stating = stated(context, "inPlaceOf", js);
  const pair = stating === undefined ? [...context.stated.inPlaceOf].find(([, other]) => other.event === js) : ([js, stating] as const);
  if (pair === undefined) return doc;
  const [raised, { event }] = pair;
  const raisedCs = csName(raised, owner.name);
  const silencedCs = csName(event, owner.name);
  return doc + " While a page listens to " + raisedCs + ", EJ2 raises " + raisedCs + " in place of " + silencedCs + ", so the page hears no " + silencedCs + ".";
}

export function callable(context: Context, member: TableMember, owner: ClassEntry, cs: string, doc: string): readonly Door[] {
  const { table, rootId } = context;
  const rooted = owner === context.root;
  const hand = rooted ? stated(context, "hand", member.name) : undefined;
  if (hand !== undefined) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "hand", text: hand });
  const [signature] = signaturesOf(table, member.id);
  if (signature === undefined) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "noSignature" });
  const [first] = parametersOf(table, signature.id);
  const holds = first === undefined ? [] : holdsOf(table, first.id, "value");
  const answer = branches(context, shape(table, holdsOf(table, signature.id, "returns"), rootId).parts, "", unnamed);
  if (answer.length === 0 && !owner.evented) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "nestedEvent" });
  if (answer.length === 0 && PLUMBING.has(member.name)) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "plumbing" });
  const unheard = rooted && answer.length === 0 ? stated(context, "unheard", member.name) : undefined;
  if (unheard !== undefined) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "unheard", text: unheard });
  const mirror = context.config.root.name + "." + member.name;
  if (first !== undefined && branches(context, shape(table, holds, rootId).parts, "", unnamed).some((branch) => branch.kind === "object" && declaredTwice(table, branch.ref))) {
    return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "payloadTwin" });
  }
  const probed = rooted || answer.length > 0;
  const args = (probed ? positional(context, member, cs + "EventArgs", false) : null) ?? (first === undefined ? null : payload(context, holds, mirror, cs + "EventArgs", probed));
  if (answer.length === 0) {
    if (first !== undefined && args === null && rooted && context.probe.unraised.has(member.name)) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "unraised" });
    if (first !== undefined && args === null) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "untypedPayload" });
    return door(context, { kind: "Event", owner: owner.name, js: member.name, cs, doc: told(context, member.name, owner, doc), payload: args });
  }
  if (signature.mode !== "none") return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "promiseCallback" });
  const [only] = answer;
  if (answer.length !== 1 || only?.kind !== "value" || args === null) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "untypedCallback" });
  return door(context, { kind: "Callback", owner: owner.name, js: member.name, cs, doc, payload: args, answer: only.type, optional: member.optional });
}

export function template(context: Context, member: TableMember, owner: ClassEntry, cs: string, doc: string): readonly Door[] {
  const root = context.config.root;
  const mirror = root.name + "." + member.name;
  const takesNull = context.probe.takesNull.has(root.module + "|" + root.name + "|" + member.name);
  const text = door(context, { kind: "WriteOnly", owner: owner.name, js: member.name, cs, doc, type: named("string", [], takesNull), rowGeneric: false, optional: member.optional });
  const args =
    positional(context, member, cs + "Args", true) ?? (context.probe.types.has(root.module + "|" + mirror) ? synthetic(context, mirror, [cs + "Args", cs + "ArgsObject"], root.module, []) : null);
  if (args === null) return [...text, ...skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "neverCalled" })];
  return [...text, ...door(context, { kind: "Callback", owner: owner.name, js: member.name, cs: cs + "Callback", doc: doc + " " + TEMPLATE_ANSWER, payload: args, answer: named("string"), optional: member.optional })];
}
