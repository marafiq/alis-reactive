import { assertNever, type Busy, type BusyTarget } from "../Schema/index";
import { called, got, Stop, value } from "../ValuesAndSources/index";
import { held } from "./wire";

type BusyElement = Pick<Element, "id" | "isConnected" | "setAttribute" | "removeAttribute">;
type ElementFor = (id: string) => BusyElement | null;
type CapturedTarget =
  | { readonly kind: "page" }
  | { readonly kind: "element"; readonly id: string; readonly element: BusyElement }
  | { readonly kind: "missing"; readonly reason: string };
interface Holding {
  count: number;
  readonly target: readonly string[];
  readonly elements: Set<BusyElement>;
  readonly contract: unknown;
}
interface Failure {
  readonly step: string;
  readonly error: unknown;
}
type Targets = Map<string | symbol, { readonly target: readonly string[]; readonly elements: Set<BusyElement> }>;
const pageTarget = Symbol("page busy");
const counts = new Map<string | symbol, Holding>();

export function captureBusy(busy: Busy, elementFor: ElementFor = id => document.getElementById(id)): CapturedBusy {
  switch (busy.kind) {
    case "none":
      return new CapturedBusy([]);
    case "page":
      return new CapturedBusy([{ kind: "page" }]);
    case "targets":
      return new CapturedBusy(busy.values.map(target => capture(target, elementFor)));
    default:
      return assertNever(busy);
  }
}

function capture(target: BusyTarget, elementFor: ElementFor): CapturedTarget {
  switch (target.kind) {
    case "missing":
      return missing(target.id);
    case "element":
      return elementOf(target.id, elementFor);
    case "component": {
      const id = held(target.id);
      if (typeof id !== "string" || id === "") return { kind: "missing", reason: "The request's busy component's element reads no id." };
      return elementOf(id, elementFor);
    }
    default:
      return assertNever(target);
  }
}

function elementOf(id: string, elementFor: ElementFor): CapturedTarget {
  const element = elementFor(id);
  return element === null ? missing(id) : { kind: "element", id, element };
}

function missing(id: string): CapturedTarget {
  return { kind: "missing", reason: missingTarget(id) };
}

function missingTarget(id: string): string {
  return "The request's busy target '" + id + "' is missing.";
}

export class CapturedBusy {
  readonly #targets: readonly CapturedTarget[];

  constructor(targets: readonly CapturedTarget[]) {
    this.#targets = targets;
  }

  hold(contract: unknown): () => void {
    const targets: Targets = new Map();
    for (const target of this.#targets) {
      switch (target.kind) {
        case "missing":
          throw new Stop(target.reason);
        case "page":
          targets.set(pageTarget, { target: [], elements: new Set() });
          break;
        case "element": {
          if (!target.element.isConnected) throw new Stop(missingTarget(target.id));
          const existing = targets.get(target.id);
          if (existing === undefined) targets.set(target.id, { target: [target.id], elements: new Set([target.element]) });
          else existing.elements.add(target.element);
          break;
        }
        default:
          assertNever(target);
      }
    }
    if (targets.size > 0) {
      for (const name of ["show", "hide"]) {
        const method = got(value(contract), [name], "required");
        if (method.kind === "nothing" || typeof method.value !== "function") throw new Stop("The busy contract's '" + name + "' is no method.");
      }
    }
    const held = new Map<string | symbol, Holding>();
    const failed = holds(targets, held, contract);
    if (failed !== undefined) throw thrownPast("Holding", [failed, ...release(held)]);
    return () => {
      const failures = release(held);
      if (failures.length > 0) throw thrownPast("Releasing", failures);
    };
  }
}

function holds(targets: Targets, held: Map<string | symbol, Holding>, contract: unknown): Failure | undefined {
  for (const [key, target] of targets) {
    const existing = counts.get(key);
    const holding = existing ?? { count: 0, target: target.target, elements: new Set<BusyElement>(), contract };
    holding.count += 1;
    counts.set(key, holding);
    held.set(key, holding);
    for (const element of target.elements) {
      holding.elements.add(element);
      try { element.setAttribute("aria-busy", "true"); } catch (error) { return { step: "setting aria-busy on '" + element.id + "'", error }; }
    }
    if (holding.count === 1) {
      try { invoke(holding, "show"); } catch (error) { return { step: "show", error }; }
    }
  }
  return undefined;
}

function thrownPast(doing: string, failures: readonly Failure[]): unknown {
  const [only, ...more] = failures;
  if (only !== undefined && more.length === 0) return only.error;
  return new Error(doing + " the request's busy targets threw, and every target was released past it: " + failures.map(described).join("; "));
}

function described(failure: Failure): string {
  return failure.step + " threw (" + messageOf(failure.error) + ")";
}

function messageOf(error: unknown): string {
  return error instanceof Error ? error.message : String(error);
}

function invoke(holding: Holding, method: string): void {
  called(value(holding.contract), [method], "required", () => holding.target, "value");
}

function release(held: Map<string | symbol, Holding>): Failure[] {
  const failures: Failure[] = [];
  for (const [key, holding] of held) {
    held.delete(key);
    holding.count -= 1;
    if (holding.count > 0) continue;
    counts.delete(key);
    for (const element of holding.elements) {
      try { element.removeAttribute("aria-busy"); } catch (error) { failures.push({ step: "removing aria-busy from '" + element.id + "'", error }); }
    }
    try { invoke(holding, "hide"); } catch (error) { failures.push({ step: "hide", error }); }
  }
  return failures;
}
