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

const nameOfAFile = getterOf(File.prototype, "name");

const sizeOfABlob = getterOf(Blob.prototype, "size");

export function isAPromise(held: unknown): held is PromiseLike<unknown> {
  return isAnObject(held) && answers(thenOfAPromise, held, [unheard, unheard]);
}

export function settledOf(promise: PromiseLike<unknown>): Promise<unknown> {
  return new Promise((fulfilled, rejected) => {
    void Reflect.apply(thenOfAPromise, promise, [fulfilled, rejected]);
  });
}

export function isADate(held: unknown): held is Date {
  return isAnObject(held) && answers(timeOfADate, held, []);
}

export function isAFile(held: unknown): held is File {
  return isAnObject(held) && answers(nameOfAFile, held, []);
}

export function isABlob(held: unknown): held is Blob {
  return isAnObject(held) && answers(sizeOfABlob, held, []);
}

function answers(member: (this: unknown, ...args: unknown[]) => unknown, held: object, args: readonly unknown[]): boolean {
  try {
    void Reflect.apply(member, held, args);
    return true;
  } catch {
    return false;
  }
}

function getterOf(prototype: object, name: string): (this: unknown) => unknown {
  const getter = Reflect.getOwnPropertyDescriptor(prototype, name)?.get;
  if (getter === undefined) throw new Error("The platform's " + name + " is read by no getter.");
  return getter;
}

function isAnObject(held: unknown): held is object {
  return (typeof held === "object" && held !== null) || typeof held === "function";
}

export function stoppedAt(promise: PromiseLike<unknown>, reason: string): Stop {
  void Reflect.apply(thenOfAPromise, promise, [unheard, unheard]);
  return new Stop(reason);
}

function unheard(): undefined {
  return undefined;
}
