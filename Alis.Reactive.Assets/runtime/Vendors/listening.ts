import { assertNever, type Listening } from "../Schema/index";
import { isAPromise, settledOf, Stop, stoppedAt } from "../ValuesAndSources/index";
import { assignListener } from "./callback-properties";

export type Listener = (...args: unknown[]) => void;

export type Unsubscribe = () => void;

export type Keeps = (remove: Unsubscribe) => void;

type Phase = "subscribing" | "delivering" | "active" | "released";

interface SubscriptionState {
  phase: Phase;
  readonly held: unknown[][];
}

export function subscribe(raiser: object, listening: Listening, event: string, listener: Listener, keeps: Keeps): void {
  const state: SubscriptionState = { phase: "subscribing", held: [] };
  let remove: Unsubscribe;
  try {
    remove = listen(raiser, listening, event, guarding(listener, state));
  } catch (thrown) {
    drops(state);
    throw thrown;
  }
  state.phase = "delivering";
  keeps(removing(remove, state));
  delivers(listener, state);
}

function guarding(listener: Listener, state: SubscriptionState): Listener {
  return (...args) => {
    switch (state.phase) {
      case "subscribing":
      case "delivering":
        state.held.push(args);
        return;
      case "active":
        listener(...args);
        return;
      case "released":
        return;
      default:
        assertNever(state.phase);
    }
  };
}

function delivers(listener: Listener, state: SubscriptionState): void {
  try {
    for (let args = state.held.shift(); args !== undefined; args = state.held.shift()) listener(...args);
  } finally {
    state.held.splice(0);
    if (state.phase === "delivering") state.phase = "active";
  }
}

function removing(remove: Unsubscribe, state: SubscriptionState): Unsubscribe {
  return () => {
    if (state.phase === "released") return;
    drops(state);
    remove();
  };
}

function drops(state: SubscriptionState): void {
  state.phase = "released";
  state.held.splice(0);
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
    removed(remove(event, listener), "The method '" + unsubscribe + "'", "a method pair removes its listener before it returns.");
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
    throw stoppedAt(settledOf(added).then(takeBack, takeBack), "The method '" + subscribe + "' returned a promise, so the listener it adds is not in place when it returns; a method pair adds its listener before it returns.");
  }
  return removes;
}

function removed(result: unknown, remover: string, rule: string): void {
  if (isAPromise(result)) throw stoppedAt(result, remover + " returned a promise, so the listener it removes is not gone when it returns; " + rule);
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
    removed(Reflect.apply(remove, undefined, []), "The unsubscriber of the method '" + subscribe + "'", "an unsubscriber removes its listener before it returns.");
  };
}

function methodOf(holder: object, name: string): (...args: unknown[]) => unknown {
  const found: unknown = Reflect.get(holder, name);
  if (typeof found !== "function") throw new Stop("The method '" + name + "' is not on the object that should hold it.");
  return (...args: unknown[]): unknown => Reflect.apply(found, holder, args);
}
