import { nested, skip, stated, type ClassEntry, type Context } from "./context.ts";
import { ELEMENT_MEMBERS, EVENT_MEMBERS, FIELDS } from "./ej2.ts";
import { enumOfStated } from "./enums.ts";
import { mentions, named, orNull, sameType, type Branch, type CsType, type Door, type Parameter } from "./ir.ts";
import { alias, pascal } from "./names.ts";
import { refusal, type SkipReason } from "./reasons.ts";
import { recordOf } from "./records.ts";
import { branches, shape, sharedOnly, type Part } from "./shapes.ts";
import { hiddenWithBehavior, holdsOf, parametersOf, signaturesOf, typeId, type TableMember, type TableParameter } from "./table.ts";

type Candidate = { readonly kind: "arg"; readonly type: CsType } | { readonly kind: "source"; readonly mirror: string };

interface Option {
  readonly parameter: TableParameter;
  readonly typed: readonly Candidate[];
  readonly shared: boolean;
  readonly takesNull: boolean;
}

const stringType = named("string");
const stringList = named("IReadOnlyList", [stringType]);

function* product<Item>(lists: readonly (readonly Item[])[]): Generator<readonly Item[]> {
  const [first, ...rest] = lists;
  if (first === undefined) {
    yield [];
    return;
  }
  for (const head of first) for (const tail of product(rest)) yield [head, ...tail];
}

function usableValue(branch: Branch): boolean {
  return branch.kind === "value" || branch.kind === "values" || branch.kind === "row" || branch.kind === "rows" || branch.kind === "object" || branch.kind === "element";
}

function sameCandidates(left: readonly Candidate[], right: readonly Candidate[]): boolean {
  return (
    left.length === right.length &&
    left.every((candidate, index) => {
      const other = right[index];
      if (other === undefined) return false;
      if (candidate.kind === "arg") return other.kind === "arg" && sameType(candidate.type, other.type);
      return other.kind === "source" && other.mirror === candidate.mirror;
    })
  );
}

function candidates(context: Context, member: TableMember, owner: ClassEntry, parameter: TableParameter, parts: readonly Part[], hidden: Set<string>): readonly Candidate[] {
  const literal = stated(context, "literals", member.name + "." + parameter.name);
  const found: readonly Branch[] =
    literal === undefined
      ? branches(context, parts, parameter.name, { alias: alias(parameter.typeText), owner: owner.bare }).filter(
          (branch) => usableValue(branch) || (branch.kind === "objects" && recordOf(context, branch.ref) !== null),
        )
      : [{ kind: "value", type: enumOfStated(context, pascal(parameter.name), literal.values) }];
  const domEvents = found.filter((branch) => branch.kind === "object" && branch.domEvent);
  const joined: readonly Branch[] = domEvents.length > 1 ? [...found.filter((branch) => !domEvents.includes(branch)), { kind: "object", ref: typeId(context.table, "lib.dom", "Event"), domEvent: true }] : found;
  return joined.flatMap((branch): readonly Candidate[] => {
    switch (branch.kind) {
      case "value":
      case "values":
      case "row":
      case "rows":
        if (FIELDS.has(parameter.name) && sameType(branch.type, stringList)) return [];
        return [{ kind: "arg", type: FIELDS.has(parameter.name) && sameType(branch.type, stringType) ? named("Field") : branch.type }];
      case "object":
      case "objects":
      case "element": {
        const mapped = stated(context, "arguments", context.table.types.get(branch.ref)?.name ?? "");
        if (mapped !== undefined) return [{ kind: "arg", type: mapped }];
        const record = (branch.kind === "object" || branch.kind === "objects") && branch.domEvent ? null : recordOf(context, branch.ref);
        if (record !== null) return [{ kind: "arg", type: branch.kind === "objects" ? named("IReadOnlyList", [record]) : record }];
        if (hiddenWithBehavior(context.table, branch.ref)) {
          hidden.add(parameter.name);
          return [];
        }
        const mirror = nested(context, branch.ref, branch.kind === "object" || branch.kind === "objects" ? (branch.domEvent ? EVENT_MEMBERS : null) : ELEMENT_MEMBERS);
        return mirror === null ? [] : [{ kind: "source", mirror }];
      }
      case "elements":
      case "weak":
      case "self":
      case "function":
      case "promise":
      case "template":
      case "other":
        return [];
    }
  });
}

export function method(context: Context, member: TableMember, owner: ClassEntry, cs: string, doc: string): readonly Door[] {
  const { table, probe, rootId } = context;
  const skipped = (reason: SkipReason): void => {
    context.verdicts.push({ kind: "skip", owner: owner.name, js: member.name, reason });
  };
  if (probe.threw.has(owner.module + "|" + owner.mirror + "|" + member.name)) return skip(context, { kind: "skip", owner: owner.name, js: member.name, reason: "threw" });
  const doors: Door[] = [];
  const seenCalls: (readonly Candidate[])[] = [];
  for (const signature of signaturesOf(table, member.id)) {
    const returnsName = stated(context, "returns", member.name);
    const returnedParts: readonly Part[] =
      returnsName === undefined ? shape(table, holdsOf(table, signature.id, "returns"), rootId).parts : [{ kind: "object", ref: typeId(table, context.config.root.module, returnsName), items: false }];
    const untyped = returnedParts.some((p) => p.kind === "weak");
    const returned: readonly Branch[] = untyped
      ? [returnedParts.some((p) => p.kind === "weak" && p.items) ? { kind: "rows", type: named("IReadOnlyList", [named("TRow")]) } : { kind: "row", type: named("TRow") }]
      : branches(context, returnedParts, member.name, { alias: undefined, owner: owner.bare });
    const result =
      signature.mode === "none"
        ? returned
        : returned.filter((branch) => branch.kind === "value" || branch.kind === "values" || branch.kind === "rows" || ((branch.kind === "object" || branch.kind === "objects") && recordOf(context, branch.ref) !== null));
    if (result.length > 1) {
      skipped("unionReturn");
      continue;
    }
    const fixedAt = (parameter: TableParameter): string | undefined => stated(context, "fixed", member.name + "." + parameter.name);
    const all = parametersOf(table, signature.id);
    const free = all.filter((parameter) => fixedAt(parameter) === undefined);
    const pinned = all.filter((parameter) => fixedAt(parameter) !== undefined);
    if (pinned.length > 0 && all.slice(0, free.length).some((parameter) => fixedAt(parameter) !== undefined || parameter.optional)) throw refusal("fixedNotTrailing", member.name);
    const pins = pinned.map((parameter) => fixedAt(parameter) ?? "");
    const hidden = new Set<string>();
    const options: Option[] = free.map((parameter) => {
      const holds = holdsOf(table, parameter.id, "value");
      const parts = parameter.rest ? [] : shape(table, holds, rootId).parts;
      return { parameter, typed: candidates(context, member, owner, parameter, parts, hidden), shared: sharedOnly(parts), takesNull: parameter.typeText.split("|").some((text) => text.trim() === "null") };
    });
    if (options.some((option) => option.shared)) {
      skipped("shared");
      continue;
    }
    const required = options.findIndex((option) => option.typed.length === 0 && !option.parameter.optional);
    const unusable = options.findIndex((option) => option.typed.length === 0);
    const blocking = options[required];
    if (required !== -1 && required === unusable && blocking !== undefined) {
      const name = blocking.parameter.name;
      context.verdicts.push({ kind: "skip", owner: owner.name, js: member.name, reason: hidden.has(name) ? "parameterHidden" : "parameterUnusable", parameter: name });
      continue;
    }
    const longest = unusable === -1 ? options.length : unusable;
    const [returnedBranch] = result;
    const returnedRecord = returnedBranch !== undefined && (returnedBranch.kind === "object" || returnedBranch.kind === "objects") ? recordOf(context, returnedBranch.ref) : null;
    const async = signature.mode !== "none";
    for (let arity = longest; arity >= 0; arity--) {
      if (arity < options.length && options[arity]?.parameter.optional !== true) continue;
      const taken = options.slice(0, arity);
      for (const combination of product(taken.map((option) => option.typed))) {
        if (seenCalls.some((other) => sameCandidates(other, combination))) continue;
        seenCalls.push(combination);
        const parameters = combination.map((candidate, index): Parameter => {
          const option = taken[index];
          const name = option?.parameter.name ?? "";
          const takesNull = option?.takesNull === true;
          return candidate.kind === "arg" ? { kind: "arg", name, type: orNull(candidate.type, takesNull || candidate.type.nullable) } : { kind: "source", name, mirror: candidate.mirror, nullable: takesNull || option?.parameter.optional === true };
        });
        const rowGeneric =
          combination.some((candidate) => candidate.kind === "arg" && mentions(candidate.type, "TRow")) ||
          returnedBranch?.kind === "row" ||
          returnedBranch?.kind === "rows" ||
          (returnedRecord !== null && mentions(returnedRecord, "TRow"));
        const call = { owner: owner.name, js: member.name, cs, doc, rowGeneric, optional: member.optional, parameters, pins: arity === options.length ? pins : [] };
        if (returnedBranch === undefined) {
          doors.push({ kind: async ? "MethodAsync" : "Method", ...call });
          continue;
        }
        switch (returnedBranch.kind) {
          case "value":
          case "values":
          case "row":
          case "rows":
            doors.push({ kind: async ? "MethodResultAsync" : "MethodResult", ...call, type: orNull(returnedBranch.type, signature.readsNull || probe.answersNull.has(owner.module + "|" + owner.mirror + "|" + member.name) || (untyped && returnedBranch.kind === "row")) });
            continue;
          case "object":
          case "objects":
          case "element":
          case "elements": {
            if (returnedRecord !== null) {
              doors.push({ kind: async ? "MethodResultAsync" : "MethodResult", ...call, type: orNull(returnedBranch.kind === "objects" ? named("IReadOnlyList", [returnedRecord]) : returnedRecord, signature.readsNull) });
              continue;
            }
            if (hiddenWithBehavior(table, returnedBranch.ref)) {
              skipped("returnsHidden");
              continue;
            }
            const mirror = nested(context, returnedBranch.ref, returnedBranch.kind === "object" || returnedBranch.kind === "objects" ? (returnedBranch.domEvent ? EVENT_MEMBERS : null) : ELEMENT_MEMBERS);
            if (mirror === null) {
              skipped("returnsTwin");
              continue;
            }
            if (returnedBranch.kind === "object" && probe.fluent.has(owner.module + "|" + owner.mirror + "|" + member.name)) doors.push({ kind: "FluentMethod", ...call, mirror });
            else doors.push({ kind: returnedBranch.kind === "object" || returnedBranch.kind === "element" ? "ReturnedObject" : "ReturnedObjects", ...call, mirror, nullable: signature.readsNull });
            continue;
          }
          case "weak":
          case "self":
          case "function":
          case "promise":
          case "template":
          case "other":
            doors.push({ kind: async ? "MethodAsync" : "Method", ...call });
            continue;
        }
      }
    }
  }
  if (doors.length === 0) {
    if (!context.verdicts.some((verdict) => verdict.owner === owner.name && verdict.js === member.name)) skipped("unusableSignature");
    return [];
  }
  context.verdicts.push({ kind: "overloads", owner: owner.name, js: member.name, count: doors.length });
  return doors;
}
