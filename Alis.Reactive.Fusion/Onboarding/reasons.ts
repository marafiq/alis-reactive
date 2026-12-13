import { HIDDEN_LIVE, TWIN } from "./ej2.ts";

export const skipTexts = {
  hidden: "@hidden",
  private: "@private",
  notPublic: "no public declaration on its EJ2 class",
  deprecated: "@deprecated",
  plumbing: "EJ2 base plumbing",
  notIdentifier: "not a C# identifier",
  shared: "EJ2's DataManager, which the owner left out of 1.0 on 2026-12-01: the framework's HTTP feeds a component",
  promise: "holds a promise: a member that holds a promise is not supported",
  untypedFunction: "a Function EJ2 gives no signature",
  noValue: "holds no value",
  writeOnlyObject: "a write-only object",
  hiddenLive: HIDDEN_LIVE,
  twin: TWIN,
  untyped: "untyped (any or Object), not observed by the probe",
  self: "the component itself",
  noSignature: "a function with no signature",
  payloadTwin: "its payload is " + TWIN,
  unraised: "the probe's gestures did not raise it",
  nestedEvent: "an event of a nested object that is no EJ2 component: a page listens to a component's events alone",
  untypedPayload: "its payload has no type and the probe saw none",
  promiseCallback: "a callback that answers with a promise",
  untypedCallback: "a callback whose answer or argument has no single type",
  neverCalled: "a template the probe never saw called",
  threw: "EJ2 threw on the probe's sample call, so whether it returns its receiver is unknown",
  unionReturn: "a return that is a union",
  returnsHidden: "returns " + HIDDEN_LIVE,
  returnsTwin: "returns " + TWIN,
  unusableSignature: "no usable signature",
  noTValue: "a value with no TValue",
  undescribed: "an object the probe did not describe",
  caseTwin: "differs from a member EJ2 names in camelCase only by its capital, and a door reaches the camelCase of its C# name",
} as const;

export type SkipReason = keyof typeof skipTexts;

export const composedSkipTexts = {
  union: (branches: string): string => "a union of " + branches,
  holds: (what: string): string => "holds " + what,
  parameterHidden: (parameter: string): string => "parameter " + parameter + " is " + HIDDEN_LIVE,
  parameterUnusable: (parameter: string): string => "parameter " + parameter + " has no usable type",
  argumentHolds: (position: number, observed: string): string => "argument " + String(position) + " holds " + observed,
  probeSaw: (observed: string): string => "the probe saw " + observed,
  unwrittenBranch: (branch: string): string => "its branch " + branch + " has no door",
  unheard: (reason: string): string => "a page never hears it: " + reason,
  hand: (reason: string): string => "its door is the slice's hand part's: " + reason,
};

interface RefusalValues {
  readonly typeCount: [module: string, name: string, count: number];
  readonly moduleUncontracted: [module: string, name: string];
  readonly noType: [ref: string];
  readonly unionsShareName: [name: string, keys: readonly string[]];
  readonly noClassName: [candidates: readonly string[]];
  readonly statedEnumsShareName: [name: string];
  readonly typeEnumsShareName: [name: string];
  readonly recordsShareName: [name: string];
  readonly valueTypedNotGeneric: [slice: string];
  readonly valueTypedUnheld: [member: string, slice: string];
  readonly keyUnused: [section: "unheard" | "hand" | "inPlaceOf" | "fixed" | "literals" | "returns" | "arguments", key: string, slice: string];
  readonly inPlaceOfNoDoor: [key: string, event: string, slice: string];
  readonly inputUnreadable: [value: string, slice: string, held: string];
  readonly inputNoEvent: [event: string, slice: string];
  readonly doorClassShareName: [member: string, door: string];
  readonly fixedNotTrailing: [member: string];
  readonly clash: [owner: string, cs: string, doors: string];
  readonly enumMembersShareName: [name: string, cs: string, literals: readonly string[]];
}

type RefusalId = keyof RefusalValues;

const refusalTexts: { readonly [Id in RefusalId]: (...values: RefusalValues[Id]) => string } = {
  typeCount: (module, name, count) => module + " " + name + " names " + String(count) + " types in the vendor contract",
  moduleUncontracted: (module, name) => module + " " + name + " names no type, as the vendor contract imports nothing of " + module + "; add import \"" + module + "\"; to Alis.Reactive.Fusion/vendor-contract.d.ts",
  noType: (ref) => "the vendor contract holds no type " + ref,
  unionsShareName: (name, keys) => "two unions of literals are both named " + name + "; add the rule that tells them apart: " + keys.join(" and "),
  noClassName: (candidates) => "no free class name among " + candidates.join(", ") + "; add the rule that tells them apart",
  statedEnumsShareName: (name) => "two stated enums are both written as " + name,
  typeEnumsShareName: (name) => "two EJ2 enums are both written as " + name,
  recordsShareName: (name) => "two EJ2 types of one module are both written as the record " + name,
  valueTypedNotGeneric: (slice) => "valueTyped names members of the value's type, and " + slice + " has no generic value",
  valueTypedUnheld: (member, slice) => "valueTyped names " + member + ", which no member of " + slice + " holds",
  keyUnused: (section, key, slice) => section + " names " + key + ", which " + (section === "unheard" || section === "hand" || section === "inPlaceOf" ? "is no event of " + slice : "no " + (section === "arguments" ? "member" : "method") + " of " + slice + " takes"),
  inPlaceOfNoDoor: (key, event, slice) => "inPlaceOf names " + key + " in place of " + event + ", which is no event door of " + slice,
  inputUnreadable: (value, slice, held) => "input names " + value + ", which has no readable door on " + slice + ": " + held,
  inputNoEvent: (event, slice) => "input names the event " + event + ", which " + slice + " has no event door for",
  doorClassShareName: (member, door) => member + ": the door " + door + " and a nested class share a name; add the rule that tells them apart",
  fixedNotTrailing: (member) => member + ": a fixed parameter follows only required ones",
  clash: (owner, cs, doors) => owner + " would hold two members named " + cs + ": " + doors,
  enumMembersShareName: (name, cs, literals) => name + " would hold two members named " + cs + ": " + literals.join(" and ") + "; add the rule that tells them apart",
};

class Refusal extends Error {
  readonly id: RefusalId;

  constructor(id: RefusalId, message: string) {
    super(message);
    this.id = id;
  }
}

export function refusal<Id extends RefusalId>(id: Id, ...values: RefusalValues[Id]): Error {
  const text: (...values: RefusalValues[Id]) => string = refusalTexts[id];
  return new Refusal(id, text(...values));
}
