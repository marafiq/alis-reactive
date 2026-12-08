import { pageInputs } from "../InputsAndIds/index";
import { holdSlots, isLive, placeOf, slotsNamedBy, type Owner } from "../OwnershipAndState/index";
import { assertNever, type Expression, type FnExpression, type Handler, type InputBinding, type Locator, type PathStep, type PlanDocument, type Trace } from "../Schema/index";
import type { Traced } from "../Tracing/index";
import { transportOf } from "../Realtime/index";
import { pageForms } from "../Validation/index";
import { got, heldOrNull, Stop, value } from "../ValuesAndSources/index";
import { subscribe } from "../Vendors/index";
import { bind, isAnObject, within, type Context, type PluginFor } from "./context";
import { applied, evaluate } from "./expressions";
import { Lane } from "./lane";
import { heldBy, located, locatorOf, type ElementFor, type Located } from "./objects";

type Heard = (...args: unknown[]) => void;

const payloadName = "e";
const argumentsName = "arguments";

export type TraceOf = (trace: Trace) => Traced;

export type Holds = (plan: PlanDocument, owner: Owner) => void;

export function start(plan: PlanDocument, owner: Owner, elementFor: ElementFor, pluginFor: PluginFor, traceOf: TraceOf, holds: Holds): void {
  const traced = traceOf(plan.trace);
  const boot = traced.span("alis.boot", { "alis.plan_id": plan.planId });
  const context: Context = { plan, owner, pluginFor: pageForms.objectsOf(plan, pluginFor), scope: new Map(), signal: new AbortController().signal, trace: traced };
  try {
    pageInputs.join(plan, owner, placeOf(owner), (expression: Expression): unknown => heldOrNull(evaluate(expression, context)));
    pageForms.join(plan, owner, (fn: FnExpression, args: readonly unknown[]): unknown => applied(fn, args, context));
  } catch (stopped) {
    if (!(stopped instanceof Stop)) throw stopped;
    console.error(stopped.reason);
    boot.event("alis.stop", {});
    boot.end("stopped");
    return;
  }
  holds(plan, owner);
  holdSlots(slotsNamedBy(plan), owner);
  for (const [index, handler] of plan.handlers.entries()) {
    if (!isLive(owner)) break;
    try {
      listen(handler, within(context, traced.handler(index, handler.event).heardOn(transportOf(locatorOf(context, handler.on)))), elementFor);
    } catch (thrown) {
      console.error("The handler of '" + handler.event + "' on " + named(locatorOf(context, handler.on)) + " did not start: " + messageOf(thrown));
      boot.event("alis.error", {});
    }
  }
  for (const [inputId, binding] of inputsOf(plan)) {
    if (!isLive(owner)) break;
    try {
      hears(context, inputId, [], binding.committed, elementFor, () => { pageForms.checkLive({ id: inputId, binding }); });
    } catch (thrown) {
      console.error("The commit of input '" + inputId + "' is not heard: " + messageOf(thrown));
      boot.event("alis.error", {});
    }
  }
  boot.end("completed");
}

function listen(handler: Handler, context: Context, elementFor: ElementFor): void {
  const lane = new Lane(handler.policy, handler.do, context.owner);
  context.owner.runs(() => {
    lane.dispose();
  });
  hears(context, handler.on, handler.path, handler.event, elementFor, (...args: unknown[]) => {
    const payload = got(value(args), handler.payload, handler.members);
    lane.raise(bind(bind(context, payloadName, payload), argumentsName, value(args)));
  });
}

function hears(context: Context, on: string, path: readonly PathStep[], event: string, elementFor: ElementFor, heard: Heard): void {
  const source = located(context, on, elementFor);
  const raiser = got(value(source.object), path, "required");
  if (raiser.kind === "nothing" || !isAnObject(raiser.value)) throw new Stop("The object that raises '" + event + "' is not on the page.");
  const stillHeld = stillHeldOf(source, context);
  const released = { released: false };
  subscribe(raiser.value, source.listen, event, (...args: unknown[]) => {
    if (released.released) return;
    try {
      heard(...args);
    } catch (stopped) {
      if (!(stopped instanceof Stop)) throw stopped;
      console.error(stopped.reason);
    }
  }, (unsubscribe) => {
    context.owner.listens(() => {
      released.released = true;
      if (stillHeld()) unsubscribe();
    });
  });
}

function messageOf(thrown: unknown): string {
  return thrown instanceof Error ? thrown.message : String(thrown);
}

function inputsOf(plan: PlanDocument): [string, InputBinding][] {
  return Object.values(plan.objects).flatMap(locator =>
    locator.kind === "plugin" && locator.name === "alis.model" && locator.data.kind === "model" ? Object.entries(locator.data.inputs) : []);
}

function stillHeldOf(source: Located, context: Context): () => boolean {
  switch (source.kind) {
    case "element": {
      const holds = heldBy(source.element, source.vendor, context);
      const object = source.object;
      return () => holds(object);
    }
    case "plugin":
      return () => true;
    default:
      return assertNever(source);
  }
}

function named(locator: Locator): string {
  switch (locator.kind) {
    case "element":
      return "the element '" + locator.id + "' of the vendor '" + locator.vendor + "'";
    case "plugin":
      return "the plugin '" + locator.name + "'";
    default:
      return assertNever(locator);
  }
}
