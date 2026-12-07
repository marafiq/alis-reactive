import { attempt, captureBusy, prepare, routeFor, sentParts, type Answer } from "../RequestsAndResponses/index";
import type { HttpSend, RequestStatement, Statement } from "../Schema/index";
import { heldOrNull, value, type Read } from "../ValuesAndSources/index";
import { bind, under, type Context } from "./context";
import { evaluate } from "./expressions";
import { execute } from "./statements";

export type Outcome =
  | { readonly kind: "completed" }
  | { readonly kind: "opens"; readonly frame: Frame }
  | { readonly kind: "forks"; readonly blocks: readonly (readonly Statement[])[]; readonly context: Context }
  | { readonly kind: "waits"; readonly on: Promise<unknown>; readonly settled: (read: Read) => void }
  | { readonly kind: "stops"; readonly reason: string }
  | { readonly kind: "ends" };

export type Frame = BlockFrame | RequestFrame;

export interface LayerSignals {
  ofALayer(): AbortSignal;
}

type AfterRequest = { readonly kind: "chained"; readonly context: Context } | { readonly kind: "after" };

type RequestState =
  | { readonly kind: "check" }
  | { readonly kind: "loading" | "guard"; readonly send: HttpSend; readonly busy: ReturnType<typeof captureBusy> }
  | { readonly kind: "attempt"; readonly request: ReturnType<typeof prepare> }
  | { readonly kind: "route"; readonly request: ReturnType<typeof prepare>; readonly answer: Answer }
  | { readonly kind: "finally"; readonly after: AfterRequest }
  | AfterRequest;

const completed: Outcome = { kind: "completed" };
const ends: Outcome = { kind: "ends" };

function completesNothing(): void {
  return undefined;
}

function releasesNothing(): void {
  return undefined;
}

export class BlockFrame {
  readonly kind = "block";
  readonly isAFinally: boolean;
  readonly #statements: readonly Statement[];
  readonly #completes: () => void;
  #context: Context;
  #next = 0;

  constructor(statements: readonly Statement[], context: Context, isAFinally: boolean, completes: () => void) {
    this.#statements = statements;
    this.#context = context;
    this.isAFinally = isAFinally;
    this.#completes = completes;
  }

  static of(statements: readonly Statement[], context: Context): BlockFrame {
    return new BlockFrame(statements, context, false, completesNothing);
  }

  step(): Outcome {
    const statement = this.#statements[this.#next];
    if (statement === undefined) {
      this.#completes();
      return ends;
    }
    this.#next += 1;
    const step = execute(statement, this.#context);
    switch (step.kind) {
      case "completed":
        this.#context = step.context;
        return completed;
      case "block":
        return { kind: "opens", frame: BlockFrame.of(step.statements, this.#context) };
      case "blocks":
        return { kind: "forks", blocks: step.blocks, context: this.#context };
      case "request":
        return { kind: "opens", frame: new RequestFrame(step.statement, this.#context) };
      case "wait":
        return {
          kind: "waits",
          on: step.on,
          settled: (read) => {
            this.#context = step.settled(read);
          },
        };
      case "stop":
        return { kind: "stops", reason: step.reason };
    }
  }
}

export class RequestFrame {
  readonly kind = "request";
  readonly #statement: RequestStatement;
  #context: Context;
  #state: RequestState = { kind: "check" };
  #loaded = 0;
  #owed = 0;
  #abrupt = false;
  #release: () => void = releasesNothing;

  constructor(statement: RequestStatement, context: Context) {
    this.#statement = statement;
    this.#context = context;
  }

  get endsAbruptly(): boolean {
    return this.#abrupt;
  }

  step(signals: LayerSignals): Outcome {
    const state = this.#state;
    switch (state.kind) {
      case "check": {
        const send = sentParts(heldOrNull(evaluate(this.#statement.send, this.#context)) as HttpSend);
        this.#context = bind(this.#context, this.#statement.argument, value(send));
        this.#state = { kind: "loading", send, busy: captureBusy(send.busy) };
        return { kind: "opens", frame: BlockFrame.of(this.#statement.check, this.#context) };
      }
      case "loading": {
        const layer = this.#statement.layers[this.#loaded];
        if (layer === undefined) {
          this.#state = { kind: "guard", send: state.send, busy: state.busy };
          return completed;
        }
        return {
          kind: "opens",
          frame: new BlockFrame(layer.whileLoading, this.#context, false, () => {
            this.#loaded += 1;
          }),
        };
      }
      case "guard": {
        const request = prepare(state.send, this.#context.plan.timeZone, this.#context.plan.culture, state.busy);
        this.#release = request.releaseBusy;
        this.#state = { kind: "attempt", request };
        return completed;
      }
      case "attempt":
        return {
          kind: "waits",
          on: attempt(state.request, this.#statement, this.#context.signal, location.href, this.#context.trace.send()),
          settled: read => {
            this.#state = { kind: "route", request: state.request, answer: heldOrNull(read) as Answer };
          },
        };
      case "route": {
        const reply = state.answer.reply;
        if (reply.outcome !== "ok" && reply.outcome !== "status") {
          console.error("Request '" + state.request.method + " " + state.request.url + "' ended with " + reply.outcome + ".");
        }
        state.answer.saveDownload();
        const context = bind(this.#context, this.#statement.reply, value(reply));
        this.#owed = this.#loaded;
        this.#state = { kind: "finally", after: reply.outcome === "ok" ? { kind: "chained", context } : { kind: "after" } };
        return { kind: "opens", frame: BlockFrame.of(routeFor(reply, this.#statement).do, context) };
      }
      case "finally": {
        const layer = this.#statement.layers[this.#owed - 1];
        if (layer === undefined) {
          const release = this.#release;
          this.#release = releasesNothing;
          release();
          this.#state = this.#abrupt ? { kind: "after" } : state.after;
          return completed;
        }
        this.#owed -= 1;
        return { kind: "opens", frame: new BlockFrame(layer.finally, under(this.#context, signals.ofALayer()), true, completesNothing) };
      }
      case "chained":
        this.#state = { kind: "after" };
        return { kind: "opens", frame: BlockFrame.of(this.#statement.chained, state.context) };
      case "after":
        return ends;
    }
  }

  marksAbrupt(): void {
    this.#abrupt = true;
  }

  unwinds(): void {
    this.#abrupt = true;
    if (this.#state.kind === "finally" || this.#state.kind === "after") return;
    this.#owed = this.#loaded;
    this.#state = { kind: "finally", after: { kind: "after" } };
  }
}
