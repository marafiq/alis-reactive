import { assertNever, type Listening } from "../Schema/index";
import { isAPromise, Stop, stoppedAt } from "../ValuesAndSources/index";
import { assignListener } from "./callback-properties";

export type Listener = (...args: unknown[]) => void;

export type Unsubscribe = () => void;

interface SubscriptionState {
  active: boolean;
  readonly held: unknown[][];
}

export function subscribe(raiser: object, listening: Listening, event: string, listener: Listener): Unsubscribe {
  const state: SubscriptionState = { active: false, held: [] };
  const remove = listen(raiser, listening, event, guarding(listener, state));
  state.active = true;
  for (const args of state.held.splice(0)) listener(...args);
  return removing(remove, state);
}

function guarding(listener: Listener, state: SubscriptionState): Listener {
  return (...args) => {
    if (state.active) listener(...args);
    else state.held.push(args);
  };
}

function removing(remove: Unsubscribe, state: SubscriptionState): Unsubscribe {
  return () => {
    if (!state.active) return;
    state.active = false;
    remove();
  };
}

function listen(raiser: object, listening: Listening, event: string, listener: Listener): Unsubscribe {
  switch (listening.kind) {
    case "method":
      return methodPair(raiser, listening.subscribe, listening.unsubscribe, event, listener);
    case "assignment":
      return assignListener(raiser, event, listener);
    case "returned":
      return returned(methodOf(raiser, listening.subscribe)(event, listener), listening.subscribe);
    default:
      return assertNever(listening);
  }
}

function methodPair(raiser: object, subscribe: string, unsubscribe: string, event: string, listener: Listener): Unsubscribe {
  const add = methodOf(raiser, subscribe);
  const remove = methodOf(raiser, unsubscribe);
  const removes = (): void => {
    removed(remove(event, listener), unsubscribe);
  };
  let added: unknown;
  try {
    added = add(event, listener);
  } catch (thrown) {
    takesBack(removes, thrown, subscribe, unsubscribe);
    throw thrown;
  }
  if (isAPromise(added)) {
    const takeBack = (): unknown => remove(event, listener);
    throw stoppedAt(Promise.resolve(added).then(takeBack, takeBack), "The method '" + subscribe + "' returned a promise, so the listener it adds is not in place when it returns; a method pair adds its listener before it returns.");
  }
  return removes;
}

function removed(result: unknown, unsubscribe: string): void {
  if (isAPromise(result)) throw stoppedAt(result, "The method '" + unsubscribe + "' returned a promise, so the listener it removes is not gone when it returns; a method pair removes its listener before it returns.");
}

function takesBack(removes: () => void, thrown: unknown, subscribe: string, unsubscribe: string): void {
  try {
    removes();
  } catch (removal) {
    throw new Error("The method '" + subscribe + "' threw (" + messageOf(thrown) + "), and the method '" + unsubscribe + "' threw as it took the listener back (" + messageOf(removal) + ").", { cause: removal });
  }
}

function messageOf(thrown: unknown): string {
  return thrown instanceof Error ? thrown.message : String(thrown);
}

function returned(remove: unknown, subscribe: string): Unsubscribe {
  if (isAPromise(remove)) throw stoppedAt(remove, "The subscribe method '" + subscribe + "' returned no unsubscriber.");
  if (typeof remove !== "function") throw new Stop("The subscribe method '" + subscribe + "' returned no unsubscriber.");
  return () => {
    Reflect.apply(remove, undefined, []);
  };
}

function methodOf(holder: object, name: string): (...args: unknown[]) => unknown {
  const found: unknown = Reflect.get(holder, name);
  if (typeof found !== "function") throw new Stop("The method '" + name + "' is not on the object that should hold it.");
  return (...args: unknown[]): unknown => Reflect.apply(found, holder, args);
}
