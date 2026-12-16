import { refusal, type SkipReason } from "./reasons.ts";

export type CsType =
  | { readonly kind: "named"; readonly name: string; readonly args: readonly CsType[]; readonly nullable: boolean }
  | { readonly kind: "union"; readonly id: number; readonly nullable: boolean };

export type Branch =
  | { readonly kind: "value" | "values" | "row" | "rows"; readonly type: CsType }
  | { readonly kind: "object" | "objects"; readonly ref: string; readonly domEvent: boolean }
  | { readonly kind: "element" | "elements"; readonly ref: string }
  | { readonly kind: "weak" | "self" | "function" | "promise" | "template" }
  | { readonly kind: "other"; readonly text: string };

export type Parameter = { readonly kind: "arg"; readonly name: string; readonly type: CsType } | { readonly kind: "source"; readonly name: string; readonly mirror: string; readonly nullable: boolean };

interface Member {
  readonly owner: string;
  readonly js: string;
  readonly cs: string;
  readonly doc: string;
}

interface ValueDoor extends Member {
  readonly kind: "Property" | "ReadOnly" | "WriteOnly";
  readonly type: CsType;
  readonly rowGeneric: boolean;
  readonly optional: boolean;
}

interface LiveObjectDoor extends Member {
  readonly kind: "LiveObject" | "LiveObjects";
  readonly mirror: string;
  readonly optional: boolean;
  readonly nullable: boolean;
}

interface EventDoor extends Member {
  readonly kind: "Event";
  readonly payload: string | null;
}

interface CallbackDoor extends Member {
  readonly kind: "Callback";
  readonly payload: string;
  readonly answer: CsType;
  readonly optional: boolean;
}

interface LiveSourceDoor extends Member {
  readonly kind: "LiveSource";
  readonly mirror: string;
  readonly optional: boolean;
  readonly nullable: boolean;
}

interface ArgumentDoor extends Member {
  readonly kind: "Argument";
  readonly type: CsType;
  readonly position: number;
}

interface Call extends Member {
  readonly rowGeneric: boolean;
  readonly optional: boolean;
  readonly parameters: readonly Parameter[];
  readonly pins: readonly string[];
}

interface MethodDoor extends Call {
  readonly kind: "Method" | "MethodAsync";
}

interface MethodResultDoor extends Call {
  readonly kind: "MethodResult" | "MethodResultAsync";
  readonly type: CsType;
}

interface FluentMethodDoor extends Call {
  readonly kind: "FluentMethod";
  readonly mirror: string;
}

interface ReturnedObjectDoor extends Call {
  readonly kind: "ReturnedObject" | "ReturnedObjects";
  readonly mirror: string;
  readonly nullable: boolean;
}

export type Door = ValueDoor | LiveObjectDoor | LiveSourceDoor | EventDoor | CallbackDoor | ArgumentDoor | MethodDoor | MethodResultDoor | FluentMethodDoor | ReturnedObjectDoor;

interface Skipped {
  readonly kind: "skip";
  readonly owner: string;
  readonly js: string;
}

interface PlainSkip extends Skipped {
  readonly reason: SkipReason;
}

interface UnionSkip extends Skipped {
  readonly reason: "union";
  readonly branches: readonly Branch[];
}

interface HoldsSkip extends Skipped {
  readonly reason: "holds" | "unwrittenBranch";
  readonly branch: Branch;
}

interface ParameterSkip extends Skipped {
  readonly reason: "parameterHidden" | "parameterUnusable";
  readonly parameter: string;
}

interface ArgumentSkip extends Skipped {
  readonly reason: "argumentHolds";
  readonly position: number;
  readonly observed: string;
}

interface SawSkip extends Skipped {
  readonly reason: "probeSaw";
  readonly observed: string;
}

interface UnheardSkip extends Skipped {
  readonly reason: "unheard";
  readonly text: string;
}

interface HandSkip extends Skipped {
  readonly reason: "hand";
  readonly text: string;
}

export type Skip = PlainSkip | UnionSkip | HoldsSkip | ParameterSkip | ArgumentSkip | SawSkip | UnheardSkip | HandSkip;

interface Overloads {
  readonly kind: "overloads";
  readonly owner: string;
  readonly js: string;
  readonly count: number;
}

export type Verdict = Door | Skip | Overloads;

export interface Owner {
  readonly name: string;
  readonly module: string;
  readonly mirror: string;
  readonly doc: string;
  readonly valueBound: boolean;
  readonly evented: boolean;
  readonly doors: readonly Door[];
}

interface RecordMember {
  readonly js: string;
  readonly cs: string;
  readonly type: CsType;
  readonly optional: boolean;
  readonly doc: string;
}

export interface DataRecord {
  readonly name: string;
  readonly generic: boolean;
  readonly module: string;
  readonly mirror: string;
  readonly doc: string;
  readonly members: readonly RecordMember[];
}

export interface Enum {
  readonly name: string;
  readonly numeric: boolean;
  readonly doc: string;
  readonly values: readonly { readonly js: string; readonly cs: string }[];
}

interface Input {
  readonly value: Door;
  readonly committedBy: Door;
}

export interface SliceModel {
  readonly slice: string;
  readonly generic: boolean;
  readonly partial: boolean;
  readonly input: Input | null;
  readonly root: Owner;
  readonly classes: readonly Owner[];
  readonly records: readonly DataRecord[];
  readonly enums: readonly Enum[];
  readonly unions: readonly string[];
  readonly verdicts: readonly Verdict[];
}

export function named(name: string, args: readonly CsType[] = [], nullable = false): CsType {
  return { kind: "named", name, args, nullable };
}

export function orNull(type: CsType, nullable: boolean): CsType {
  return { ...type, nullable };
}

export function sameType(left: CsType, right: CsType): boolean {
  if (left.nullable !== right.nullable) return false;
  if (left.kind === "union") return right.kind === "union" && left.id === right.id;
  return (
    right.kind === "named" &&
    left.name === right.name &&
    left.args.length === right.args.length &&
    left.args.every((arg, index) => {
      const other = right.args[index];
      return other !== undefined && sameType(arg, other);
    })
  );
}

export function mentions(type: CsType, name: string): boolean {
  return type.kind === "named" && (type.name === name || type.args.some((arg) => mentions(arg, name)));
}

export function doorParameters(door: Door): readonly Parameter[] {
  switch (door.kind) {
    case "Method":
    case "MethodAsync":
    case "MethodResult":
    case "MethodResultAsync":
    case "FluentMethod":
    case "ReturnedObject":
    case "ReturnedObjects":
      return door.parameters;
    case "Property":
    case "ReadOnly":
    case "WriteOnly":
    case "LiveObject":
    case "LiveObjects":
    case "Event":
    case "Callback":
    case "Argument":
    case "LiveSource":
      return [];
  }
}

export function typesOf(door: Door): readonly CsType[] {
  const parameters = doorParameters(door).flatMap((parameter) => (parameter.kind === "arg" ? [parameter.type] : []));
  switch (door.kind) {
    case "Property":
    case "ReadOnly":
    case "WriteOnly":
    case "Argument":
      return [door.type];
    case "Callback":
      return [door.answer];
    case "MethodResult":
    case "MethodResultAsync":
      return [door.type, ...parameters];
    case "Method":
    case "MethodAsync":
    case "FluentMethod":
    case "ReturnedObject":
    case "ReturnedObjects":
      return parameters;
    case "LiveObject":
    case "LiveObjects":
    case "LiveSource":
    case "Event":
      return [];
  }
}

export function mirrorsOf(door: Door): readonly string[] {
  const sources = doorParameters(door).flatMap((parameter) => (parameter.kind === "source" ? [parameter.mirror] : []));
  switch (door.kind) {
    case "LiveObject":
    case "LiveObjects":
    case "LiveSource":
    case "FluentMethod":
    case "ReturnedObject":
    case "ReturnedObjects":
      return [door.mirror, ...sources];
    case "Event":
      return door.payload === null ? [] : [door.payload];
    case "Callback":
      return [door.payload];
    case "Method":
    case "MethodAsync":
    case "MethodResult":
    case "MethodResultAsync":
      return sources;
    case "Property":
    case "ReadOnly":
    case "WriteOnly":
    case "Argument":
      return [];
  }
}

function isCall(door: Door): boolean {
  switch (door.kind) {
    case "Property":
    case "ReadOnly":
    case "WriteOnly":
      return door.rowGeneric;
    case "Argument":
      return door.type.kind === "named" && door.type.name === "TRow";
    case "Method":
    case "MethodAsync":
    case "MethodResult":
    case "MethodResultAsync":
    case "FluentMethod":
    case "ReturnedObject":
    case "ReturnedObjects":
      return true;
    case "LiveObject":
    case "LiveObjects":
    case "LiveSource":
    case "Event":
    case "Callback":
      return false;
  }
}

function sameParameter(left: Parameter, right: Parameter): boolean {
  if (left.name !== right.name) return false;
  if (left.kind === "arg" && right.kind === "arg") return sameType(left.type, right.type);
  return left.kind === "source" && right.kind === "source" && left.mirror === right.mirror;
}

function sameCall(left: Door, right: Door): boolean {
  const ours = doorParameters(left);
  const theirs = doorParameters(right);
  return ours.length === theirs.length && ours.every((parameter, index) => {
    const other = theirs[index];
    return other !== undefined && sameParameter(parameter, other);
  });
}

export function refuseClashes(owner: Owner): void {
  const seen = new Map<string, Door[]>();
  for (const door of owner.doors) {
    const others = seen.get(door.cs) ?? [];
    const call = isCall(door);
    if (others.some((other) => !isCall(other) || !call || sameCall(other, door))) {
      throw refusal("clash", owner.name, door.cs, [...others, door].map((other) => other.js + " as " + other.kind).join(" and "));
    }
    seen.set(door.cs, [...others, door]);
  }
}

function heldText(verdict: Verdict): string {
  switch (verdict.kind) {
    case "skip":
      return "skipped as " + verdict.reason;
    case "overloads":
      return String(verdict.count) + " overloads";
    case "Property":
    case "ReadOnly":
    case "WriteOnly":
    case "LiveObject":
    case "LiveObjects":
    case "LiveSource":
    case "Event":
    case "Callback":
    case "Argument":
    case "Method":
    case "MethodAsync":
    case "MethodResult":
    case "MethodResultAsync":
    case "FluentMethod":
    case "ReturnedObject":
    case "ReturnedObjects":
      return verdict.cs + " as " + verdict.kind;
  }
}

export function inputOf(slice: string, verdicts: readonly Verdict[], input: { readonly value: string; readonly committedBy: string }): Input {
  const rows = verdicts.filter((verdict) => verdict.owner === slice);
  const held = rows.filter((verdict) => verdict.js === input.value);
  const value = held.find((verdict): verdict is Door => verdict.kind === "Property" || verdict.kind === "ReadOnly" || verdict.kind === "LiveObjects");
  if (value === undefined) throw refusal("inputUnreadable", input.value, slice, held.length === 0 ? "no member of that name" : held.map(heldText).join(" and "));
  const committedBy = rows.find((verdict): verdict is Door => verdict.js === input.committedBy && verdict.kind === "Event");
  if (committedBy === undefined) throw refusal("inputNoEvent", input.committedBy, slice);
  return { value, committedBy };
}
