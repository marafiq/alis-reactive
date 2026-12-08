export type Read = { readonly kind: "value"; readonly value: unknown } | { readonly kind: "nothing" };

export const nothing: Read = { kind: "nothing" };

export function value(held: unknown): Read {
  return held === undefined ? nothing : { kind: "value", value: held };
}

export function heldOrNull(read: Read): unknown {
  return read.kind === "value" ? read.value : null;
}

export class Stop extends Error {
  readonly reason: string;

  constructor(reason: string) {
    super(reason);
    this.name = "Stop";
    this.reason = reason;
  }
}

export class Absent extends Stop {}

const thenOfAPromise = Reflect.get(Promise.prototype, "then") as (this: unknown, ...handlers: unknown[]) => unknown;

const timeOfADate: (this: unknown) => number = Reflect.get(Date.prototype, "getTime");

export function isAPromise(held: unknown): held is PromiseLike<unknown> {
  if (!isAnObject(held) || typeof Reflect.get(held, "then") !== "function") return false;
  try {
    void Reflect.apply(thenOfAPromise, held, [unheard, unheard]);
    return true;
  } catch {
    return false;
  }
}

export function isADate(held: unknown): held is Date {
  if (!isAnObject(held)) return false;
  try {
    Reflect.apply(timeOfADate, held, []);
    return true;
  } catch {
    return false;
  }
}

function isAnObject(held: unknown): held is object {
  return (typeof held === "object" && held !== null) || typeof held === "function";
}

export function stoppedAt(promise: PromiseLike<unknown>, reason: string): Stop {
  void Promise.resolve(promise).catch(unheard);
  return new Stop(reason);
}

function unheard(): undefined {
  return undefined;
}
