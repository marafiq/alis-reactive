import {
  closeWith,
  endRunsWith,
  ownerAround,
  ownersEndedBy,
  ownsTheSlot,
  releaseSlot,
  slotOwner,
  slotsNamedBy,
  type AnnouncesUnmount,
  type Owner,
  type Placed,
  type ReleaseStep,
  type Thrown,
} from "../OwnershipAndState/index";
import { assertNever, type PlanDocument, type PlanRead } from "../Schema/index";
import { Stop } from "../ValuesAndSources/index";

export interface PlanScript {
  readonly read: PlanRead;
  readonly script: Placed;
}

export interface SlotPage<Element extends Placed, Content> {
  readonly elementById: (id: string) => Element | null;
  readonly holdsContent: (container: Element) => boolean;
  readonly parsed: (html: string) => Content;
  readonly plansIn: (content: Content) => readonly PlanScript[];
  readonly admits: (plan: PlanDocument, place: string, leaving: readonly Owner[]) => void;
  readonly replaces: (container: Element, content: Content) => void;
  readonly empties: (container: Element) => void;
  readonly runsScripts: (container: Element) => void;
  readonly mounts: (root: Placed) => void;
  readonly unmounts: (root: Placed) => void;
  readonly starts: (plan: PlanDocument, owner: Owner) => void;
  readonly started: () => void;
  readonly cuts: (owners: readonly Owner[], returned: () => void) => Asker;
  readonly logs: (error: string) => void;
}

export type Asker = "goes on" | "ends" | "waits";

export interface Placement {
  readonly asker: Asker;
  readonly placed: Promise<boolean>;
}

export interface Slot {
  load(html: unknown): Placement;
  unload(): Placement;
}

interface Loaded {
  readonly plan: PlanDocument;
  readonly script: Placed;
}

type Released =
  | { readonly kind: "placed" }
  | { readonly kind: "stopped"; readonly placed: boolean; readonly stop: Stop };

export class Slots<Element extends Placed, Content> {
  readonly #page: SlotPage<Element, Content>;
  readonly #announcesUnmount: AnnouncesUnmount;

  constructor(page: SlotPage<Element, Content>) {
    this.#page = page;
    this.#announcesUnmount = (root) => {
      page.unmounts(root);
    };
  }

  of(key: string): Slot {
    return {
      load: (html) => this.#loads(key, html),
      unload: () => this.#unloads(key),
    };
  }

  ownerAround(placed: Placed, named: ReadonlySet<string>): Owner {
    return ownerAround(placed, named, this.#announcesUnmount);
  }

  holdsWhatTheServerRendered(named: ReadonlySet<string>): void {
    for (const key of named) {
      const container = this.#page.elementById(key);
      if (container !== null && this.#page.holdsContent(container)) slotOwner(container, this.#announcesUnmount);
    }
  }

  #loads(key: string, html: unknown): Placement {
    const container = this.#containerOf(key);
    if (typeof html !== "string") throw new Stop("The slot '" + key + "' was handed no HTML to load.");
    const content = this.#page.parsed(html);
    const loaded = this.#plansOf(key, content);
    const named = new Set(loaded.flatMap(({ plan }) => slotsNamedBy(plan)));
    const leaving = ownersEndedBy(container);
    for (const { plan, script } of loaded) this.#page.admits(plan, placeIn(key, script, named), leaving);
    return this.#releases(key, container, () => {
      this.#page.replaces(container, content);
      this.#page.runsScripts(container);
      const owner = slotOwner(container, this.#announcesUnmount);
      this.#page.mounts(container);
      if (!ownsTheSlot(container, owner)) return;
      this.holdsWhatTheServerRendered(named);
      for (const { plan, script } of loaded) this.#page.starts(plan, this.ownerAround(script, named));
      this.#page.started();
    });
  }

  #unloads(key: string): Placement {
    const container = this.#containerOf(key);
    return this.#releases(key, container, () => {
      this.#page.empties(container);
    });
  }

  #containerOf(key: string): Element {
    const container = this.#page.elementById(key);
    if (container === null) throw new Stop(noElement(key));
    return container;
  }

  #plansOf(key: string, content: Content): Loaded[] {
    return this.#page.plansIn(content).map(({ read, script }) => {
      switch (read.kind) {
        case "plan":
          return { plan: read.plan, script };
        case "refused":
          throw new Stop("The content loaded into the slot '" + key + "' holds a plan this page refuses: " + read.error);
        default:
          return assertNever(read);
      }
    });
  }

  #releases(key: string, container: Element, fills: () => void): Placement {
    const endedAtTheCut: Thrown[] = [];
    let settles: (released: Released) => void = releasesNothing;
    const released = new Promise<Released>((settled) => {
      settles = settled;
    });
    const asker = this.#page.cuts(closeWith(container), () => {
      settles(this.#settledAfterTheWait(key, container, endedAtTheCut, fills));
    });
    switch (asker) {
      case "goes on": {
        const thrown = this.#released(container);
        fills();
        if (thrown.length > 0) throw new Stop(releasedPast(key, thrown));
        return { asker, placed: Promise.resolve(true) };
      }
      case "ends":
        endedAtTheCut.push(...endRunsWith(container));
        return { asker, placed: released.then((after) => this.#logged(after)) };
      case "waits":
        endedAtTheCut.push(...endRunsWith(container));
        return { asker, placed: released.then(stopsTheAsker) };
      default:
        return assertNever(asker);
    }
  }

  #settledAfterTheWait(key: string, container: Element, endedAtTheCut: readonly Thrown[], fills: () => void): Released {
    try {
      return this.#releasesAfterTheWait(key, container, endedAtTheCut, fills);
    } catch (error) {
      return { kind: "stopped", placed: false, stop: new Stop("The slot '" + key + "' threw while its content was placed: " + messageOf(error)) };
    }
  }

  #releasesAfterTheWait(key: string, container: Element, endedAtTheCut: readonly Thrown[], fills: () => void): Released {
    if (this.#page.elementById(key) !== container) return { kind: "stopped", placed: false, stop: new Stop(noElement(key)) };
    const thrown = [...endedAtTheCut, ...this.#released(container)];
    fills();
    return thrown.length > 0 ? { kind: "stopped", placed: true, stop: new Stop(releasedPast(key, thrown)) } : { kind: "placed" };
  }

  #logged(released: Released): boolean {
    switch (released.kind) {
      case "placed":
        return true;
      case "stopped":
        this.#page.logs(released.stop.reason);
        return released.placed;
      default:
        return assertNever(released);
    }
  }

  #released(container: Element): Thrown[] {
    slotOwner(container, this.#announcesUnmount);
    return releaseSlot(container);
  }
}

function releasesNothing(): void {
  return undefined;
}

function stopsTheAsker(released: Released): boolean {
  switch (released.kind) {
    case "placed":
      return true;
    case "stopped":
      throw released.stop;
    default:
      return assertNever(released);
  }
}

function placeIn(key: string, script: Placed, named: ReadonlySet<string>): string {
  for (let around = script.parentElement; around !== null; around = around.parentElement) if (named.has(around.id)) return "in slot '" + around.id + "'";
  return "in slot '" + key + "'";
}

function noElement(key: string): string {
  return "No element has the id '" + key + "'.";
}

function releasedPast(key: string, thrown: readonly Thrown[]): string {
  return "Releasing the slot '" + key + "' threw, and every owner was released past it: " + thrown.map(described).join("; ");
}

function described(thrown: Thrown): string {
  return "the slot '" + thrown.slot + "' threw while " + doing(thrown.step) + " (" + messageOf(thrown.error) + ")";
}

function doing(step: ReleaseStep): string {
  switch (step) {
    case "runs":
      return "ending its runs";
    case "unmount":
      return "announcing the unmount of its content";
    case "listeners":
      return "removing its listeners";
    case "holds":
      return "releasing its holds";
    case "registrations":
      return "dropping its registrations";
    default:
      return assertNever(step);
  }
}

function messageOf(error: unknown): string {
  return error instanceof Error ? error.message : String(error);
}
