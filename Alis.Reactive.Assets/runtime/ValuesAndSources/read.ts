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

export function isAPromise(held: unknown): held is PromiseLike<unknown> {
  return Object.prototype.toString.call(held) === "[object Promise]";
}

export function stoppedAt(promise: PromiseLike<unknown>, reason: string): Stop {
  void Promise.resolve(promise).catch(unheard);
  return new Stop(reason);
}

function unheard(): undefined {
  return undefined;
}
