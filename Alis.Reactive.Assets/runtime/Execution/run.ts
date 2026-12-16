import type { Owner } from "../OwnershipAndState/index";
import type { Asker } from "../PartialsAndSlots/index";
import type { Statement } from "../Schema/index";
import type { Attributes, EventName, SpanOutcome, Traced } from "../Tracing/index";
import { Stop, value, type Read } from "../ValuesAndSources/index";
import { under, within, type Context } from "./context";
import { BlockFrame, type Frame, type Outcome } from "./frames";

export type Status = "idle" | "running" | "waiting" | "ended";

export type Cut = "replace" | "dispose";

type Block = readonly Statement[];

interface Halted {
  readonly kind: "halts";
  readonly reason: string;
}

interface Thrown {
  readonly kind: "throws";
  readonly error: unknown;
}

interface Recorded {
  readonly name: EventName;
  readonly attributes: Attributes;
}

const aPageMismatch: Recorded = { name: "alis.stop", attributes: {} };
const anError: Recorded = { name: "alis.error", attributes: {} };

function runsNothing(): void {
  return undefined;
}

function messageOf(error: unknown): string {
  return error instanceof Error ? error.message : String(error);
}

function rejected(error: unknown): string {
  return "An awaited step rejected, so its pipeline stops: " + messageOf(error);
}

function aRefusedCheck(reason: string): Recorded {
  return { name: "alis.refused", attributes: { "alis.reason": reason } };
}

function outcomeOf(cause: Cut): SpanOutcome {
  return cause === "replace" ? "replaced" : "disposed";
}

const inTheirStep: Run[] = [];

export function cutsRunsInTheirStep(owners: readonly Owner[], returned: () => void): Asker {
  const ending = inTheirStep.filter((run) => owners.includes(run.owner));
  const [outermost] = ending;
  const asker = inTheirStep.at(-1);
  if (outermost === undefined || asker === undefined) return "goes on";
  for (const run of ending) run.cut("dispose");
  outermost.afterItReturns(returned);
  return ending.includes(asker) ? "ends" : "waits";
}

export class Run {
  readonly #block: Block;
  readonly #context: Context;
  readonly #trace: Traced;
  readonly #ownSignals: readonly AbortController[];
  readonly #layerSignals: AbortController[] = [];
  readonly #frames: Frame[] = [];
  readonly #afterItReturns: (() => void)[] = [];
  readonly #afterItEnds: (() => void)[] = [];
  readonly #parent: Run | undefined;
  readonly #root: Run;
  #driving = 0;
  #status: Status = "idle";
  #cut: Cut | "none";
  #cutsInItsStep: Cut[] = [];
  #branches: Run[] = [];
  #unwindsAtItsJoin = false;
  #waited = 0;
  #outcome: SpanOutcome = "completed";

  private constructor(block: Block, context: Context, trace: Traced, ownSignals: readonly AbortController[], cut: Cut | "none", parent: Run | undefined) {
    this.#block = block;
    this.#context = within(context, trace);
    this.#trace = trace;
    this.#ownSignals = ownSignals;
    this.#cut = cut;
    this.#parent = parent;
    this.#root = parent === undefined ? this : parent.#root;
  }

  static ofAHandler(block: Block, context: Context): Run {
    const own = new AbortController();
    return new Run(block, under(context, own.signal), context.trace.run(), [own], "none", undefined);
  }

  get status(): Status {
    return this.#status;
  }

  get inItsStep(): boolean {
    return this.#root.#driving > 0;
  }

  get owner(): Owner {
    return this.#context.owner;
  }

  begin(): void {
    this.#frames.push(BlockFrame.of(this.#block, this.#context));
    this.#drive();
  }

  cut(cause: Cut): void {
    if (this.#status === "ended" || this.#cut === "dispose" || this.#cut === cause) return;
    this.#cut = cause;
    if (this.#status === "running") {
      this.#cutsInItsStep = [cause];
      if (!this.#goesOnInItsFinally(cause)) for (const branch of this.#branches) branch.cut(cause);
      return;
    }
    this.#lands(cause);
    if (this.#isRunning()) this.#drive();
  }

  afterItReturns(returned: () => void): void {
    this.#root.#afterItReturns.push(returned);
  }

  afterItEnds(ended: () => void): void {
    this.#afterItEnds.push(ended);
  }

  ofALayer(): AbortSignal {
    const layer = new AbortController();
    if (this.#cut === "dispose") layer.abort();
    this.#layerSignals.push(layer);
    return layer.signal;
  }

  #drive(): void {
    const root = this.#root;
    this.#status = "running";
    root.#driving += 1;
    inTheirStep.push(this);
    try {
      while (this.#isRunning()) {
        this.#steps();
        for (const cause of this.#cutsInItsStep.splice(0)) this.#lands(cause);
      }
    } finally {
      inTheirStep.pop();
      root.#driving -= 1;
    }
    if (root.#driving === 0) for (const returned of root.#afterItReturns.splice(0)) returned();
  }

  #isRunning(): boolean {
    return this.#status === "running";
  }

  #steps(): void {
    const frame = this.#frames.at(-1);
    if (frame === undefined) {
      this.#ends();
      return;
    }
    const outcome = this.#outcomeOf(frame);
    switch (outcome.kind) {
      case "completed":
        return;
      case "opens":
        this.#frames.push(outcome.frame);
        return;
      case "forks":
        this.#forks(outcome.blocks, outcome.context);
        return;
      case "waits":
        this.#waits(outcome.on, outcome.settled);
        return;
      case "stops":
        this.#stops(outcome.reason, aRefusedCheck(outcome.reason));
        return;
      case "halts":
        this.#stops(outcome.reason, aPageMismatch);
        return;
      case "throws":
        this.#stops(messageOf(outcome.error), anError);
        return;
      case "ends":
        this.#frames.pop();
        if (frame.kind === "request" && frame.endsAbruptly) this.#unwinds();
        return;
    }
  }

  #outcomeOf(frame: Frame): Outcome | Halted | Thrown {
    try {
      return frame.kind === "request" ? frame.step(this) : frame.step();
    } catch (thrown) {
      return thrown instanceof Stop ? { kind: "halts", reason: thrown.reason } : { kind: "throws", error: thrown };
    }
  }

  #forks(blocks: readonly Block[], context: Context): void {
    this.#branches = [];
    for (const block of blocks) {
      if (this.#cutsInItsStep.some((cause) => !this.#goesOnInItsFinally(cause))) break;
      const branch = new Run(block, context, context.trace.span("alis.all", {}), [], this.#cut === "dispose" ? "dispose" : "none", this);
      this.#branches.push(branch);
      branch.begin();
    }
    this.#branches = this.#branches.filter(isInFlight);
    if (this.#branches.length === 0) return;
    this.#waits(Promise.all(this.#branches.map((branch) => branch.#whenItEnds())), runsNothing);
  }

  #whenItEnds(): Promise<void> {
    return new Promise((resolve) => {
      this.#afterItEnds.push(resolve);
    });
  }

  #waits(on: Promise<unknown>, settled: (read: Read) => void): void {
    if (this.#cut === "dispose") {
      on.then(runsNothing, runsNothing);
      this.#unwinds();
      return;
    }
    this.#waited += 1;
    const wait = this.#waited;
    this.#status = "waiting";
    on.then(
      (held) => {
        this.#settles(wait, () => {
          settled(value(held));
        });
      },
      (error: unknown) => {
        this.#settles(wait, () => {
          if (error instanceof Stop) this.#stops(error.reason, aPageMismatch);
          else this.#stops(rejected(error), anError);
        });
      },
    );
  }

  #settles(wait: number, goesOn: () => void): void {
    if (wait !== this.#waited) return;
    this.#branches = [];
    goesOn();
    this.#drive();
  }

  #aBranchEnded(): void {
    if (!this.#unwindsAtItsJoin || this.#branches.some(isInFlight)) return;
    this.#leavesItsJoin();
    this.#drive();
  }

  #leavesItsJoin(): void {
    this.#waited += 1;
    this.#branches = [];
    this.#unwindsAtItsJoin = false;
    this.#unwinds();
  }

  #stops(reason: string, recorded: Recorded): void {
    console.error(reason);
    this.#trace.event(recorded.name, recorded.attributes);
    if (this.#outcome === "completed") this.#outcome = "stopped";
    this.#unwinds();
  }

  #unwinds(): void {
    for (let frame = this.#frames.at(-1); frame !== undefined; frame = this.#frames.at(-1)) {
      if (frame.kind === "request") {
        frame.unwinds();
        return;
      }
      this.#frames.pop();
    }
  }

  #lands(cause: Cut): void {
    if (this.#outcome === "completed") this.#outcome = outcomeOf(cause);
    for (const own of this.#ownSignals) own.abort();
    if (cause === "dispose") for (const layer of this.#layerSignals) layer.abort();
    if (this.#goesOnInItsFinally(cause)) {
      for (const frame of this.#frames.slice(0, this.#outermostFinally())) if (frame.kind === "request") frame.marksAbrupt();
      return;
    }
    for (const branch of this.#branches) branch.cut(cause);
    if (this.#branches.some(isInFlight)) {
      this.#unwindsAtItsJoin = true;
      return;
    }
    this.#leavesItsJoin();
    this.#status = "running";
  }

  #goesOnInItsFinally(cause: Cut): boolean {
    return this.#outermostFinally() >= 0 && (cause === "replace" || this.#isRunning());
  }

  #outermostFinally(): number {
    return this.#frames.findIndex((frame) => frame.kind === "block" && frame.isAFinally);
  }

  #ends(): void {
    this.#status = "ended";
    this.#trace.end(this.#outcome);
    for (const ended of this.#afterItEnds.splice(0)) ended();
    if (this.#parent !== undefined) this.#parent.#aBranchEnded();
  }
}

function isInFlight(run: Run): boolean {
  return run.status !== "ended";
}
