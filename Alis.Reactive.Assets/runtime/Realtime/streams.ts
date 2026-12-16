import type { Owner } from "../OwnershipAndState/index";
import { assertNever, type Locator, type PlanDocument } from "../Schema/index";
import { streamPlugin, type ConnectionState, type ReconnectOffer } from "./connections";

const connecting = 0;
const closed = 2;

type Listener = (...args: unknown[]) => void;

type Wire = (event: Event) => void;

export interface MessageSource {
  readonly readyState: number;
  onopen: ((event: Event) => void) | null;
  onerror: ((event: Event) => void) | null;
  addEventListener(type: string, listener: Wire): void;
  removeEventListener(type: string, listener: Wire): void;
  close(): void;
}

export interface StreamPorts {
  readonly opens: (url: string) => MessageSource;
  readonly logs: (error: string) => void;
}

export interface StreamMessages {
  addEventListener(name: string, listener: Listener): void;
  removeEventListener(name: string, listener: Listener): void;
}

interface StreamHold {
  readonly url: string;
  readonly offer: boolean;
}

interface Live {
  readonly kind: "live";
  readonly source: MessageSource;
  readonly heard: Map<string, Wire>;
}

type Connection = { readonly kind: "none" } | Live;

export class LiveStream {
  readonly messages: StreamMessages;
  readonly #url: string;
  readonly #page: Streams;
  readonly #lifecycle = new Map<string, Set<Listener>>();
  readonly #messages = new Map<string, Set<Listener>>();
  #connection: Connection = { kind: "none" };
  #state: ConnectionState = "connecting";
  #lost = false;
  #offer = false;

  constructor(url: string, page: Streams) {
    this.#url = url;
    this.#page = page;
    this.messages = {
      addEventListener: (name, listener) => {
        this.#listensTo(name, listener);
      },
      removeEventListener: (name, listener) => {
        this.#leaves(name, listener);
      },
    };
  }

  get state(): ConnectionState {
    return this.#state;
  }

  get offers(): boolean {
    return this.#offer;
  }

  get gaveUp(): boolean {
    return this.#state === "closed" && this.#lost;
  }

  addEventListener(name: string, listener: Listener): void {
    const listeners = this.#lifecycle.get(name) ?? new Set<Listener>();
    listeners.add(listener);
    this.#lifecycle.set(name, listeners);
  }

  removeEventListener(name: string, listener: Listener): void {
    this.#lifecycle.get(name)?.delete(listener);
  }

  close(): void {
    this.#ends();
    this.#lost = false;
    this.#state = "closed";
    this.#page.counts(this);
  }

  opens(offer: boolean): void {
    this.#offer = offer;
    this.#connects();
  }

  retries(): void {
    if (!this.gaveUp) return;
    this.#state = "reconnecting";
    this.#connects();
  }

  releases(): void {
    this.#ends();
    this.#lost = false;
    this.#state = "closed";
  }

  #listensTo(name: string, listener: Listener): void {
    const listeners = this.#messages.get(name) ?? new Set<Listener>();
    listeners.add(listener);
    this.#messages.set(name, listeners);
    if (this.#connection.kind === "live") this.#hears(this.#connection, name);
  }

  #leaves(name: string, listener: Listener): void {
    const listeners = this.#messages.get(name);
    if (listeners === undefined) return;
    listeners.delete(listener);
    if (listeners.size > 0) return;
    this.#messages.delete(name);
    if (this.#connection.kind === "live") this.#unhears(this.#connection, name);
  }

  #connects(): void {
    let source: MessageSource;
    try {
      source = this.#page.ports.opens(this.#url);
    } catch (refused) {
      this.#connection = { kind: "none" };
      this.#state = "closed";
      this.#page.counts(this);
      this.#page.ports.logs("The stream '" + this.#url + "' did not open: " + (refused instanceof Error ? refused.message : String(refused)));
      return;
    }
    const connection: Live = { kind: "live", source, heard: new Map<string, Wire>() };
    this.#connection = connection;
    source.onopen = () => {
      if (this.#connection !== connection) return;
      this.#opened();
    };
    source.onerror = () => {
      if (this.#connection !== connection) return;
      this.#failed(source);
    };
    for (const name of this.#messages.keys()) this.#hears(connection, name);
  }

  #hears(connection: Live, name: string): void {
    if (connection.heard.has(name)) return;
    const wire: Wire = (event) => {
      if (this.#connection !== connection || !("data" in event)) return;
      this.#received(name, event.data);
    };
    connection.heard.set(name, wire);
    connection.source.addEventListener(name, wire);
  }

  #unhears(connection: Live, name: string): void {
    const wire = connection.heard.get(name);
    if (wire === undefined) return;
    connection.heard.delete(name);
    connection.source.removeEventListener(name, wire);
  }

  #received(name: string, data: unknown): void {
    const parsed = parsedJson(data);
    if (parsed.kind === "unreadable") {
      this.#page.ports.logs("The stream '" + this.#url + "' sent the event '" + name + "', whose data is not JSON.");
      return;
    }
    dispatches(this.#messages, name, [{ data: parsed.value }]);
  }

  #opened(): void {
    const wasLost = this.#lost || this.#state === "reconnecting";
    this.#state = "open";
    this.#lost = false;
    this.#page.counts(this);
    if (wasLost) dispatches(this.#lifecycle, "reconnected", []);
  }

  #failed(source: MessageSource): void {
    if (source.readyState === connecting) {
      if (this.#state !== "open") return;
      this.#state = "reconnecting";
      dispatches(this.#lifecycle, "reconnecting", []);
      return;
    }
    if (source.readyState !== closed) return;
    this.#connection = { kind: "none" };
    this.#state = "closed";
    this.#lost = true;
    this.#page.counts(this);
    dispatches(this.#lifecycle, "closed", []);
  }

  #ends(): void {
    if (this.#connection.kind === "live") this.#connection.source.close();
    this.#connection = { kind: "none" };
  }
}

function dispatches(listeners: ReadonlyMap<string, ReadonlySet<Listener>>, name: string, args: readonly unknown[]): void {
  for (const listener of [...(listeners.get(name) ?? [])]) listener(...args);
}

type Parsed = { readonly kind: "parsed"; readonly value: unknown } | { readonly kind: "unreadable" };

function parsedJson(data: unknown): Parsed {
  if (typeof data !== "string") return { kind: "unreadable" };
  try {
    return { kind: "parsed", value: JSON.parse(data) };
  } catch {
    return { kind: "unreadable" };
  }
}

interface Held {
  readonly stream: LiveStream;
  holders: number;
}

export class Streams {
  readonly ports: StreamPorts;
  readonly #held = new Map<string, Held>();
  readonly #offer: ReconnectOffer;

  constructor(ports: StreamPorts, offer: ReconnectOffer) {
    this.ports = ports;
    this.#offer = offer;
  }

  of(url: string): LiveStream {
    const held = this.#held.get(url);
    if (held === undefined) throw new Error("The stream '" + url + "' is named by no live plan.");
    return held.stream;
  }

  holds(plan: PlanDocument, owner: Owner): void {
    for (const hold of Object.values(plan.objects).flatMap(streamsNamedAt)) this.#holds(hold, owner);
  }

  counts(stream: LiveStream): void {
    this.#offer.counts(stream, stream.offers && (stream.gaveUp || (this.#offer.holds(stream) && stream.state === "reconnecting")));
  }

  #holds(hold: StreamHold, owner: Owner): void {
    const existing = this.#held.get(hold.url);
    const held = existing ?? { stream: new LiveStream(hold.url, this), holders: 0 };
    held.holders += 1;
    this.#held.set(hold.url, held);
    owner.holds(() => {
      this.#releases(hold.url, held);
    });
    if (existing === undefined) this.#opens(held.stream, hold);
  }

  #opens(stream: LiveStream, hold: StreamHold): void {
    if (hold.offer) {
      try {
        this.#offer.contract();
      } catch (error) {
        this.ports.logs("The stream '" + hold.url + "' did not open: " + (error instanceof Error ? error.message : "its reconnect offer is missing"));
        return;
      }
    }
    stream.opens(hold.offer);
  }

  #releases(url: string, held: Held): void {
    held.holders -= 1;
    if (held.holders > 0) return;
    this.#held.delete(url);
    held.stream.releases();
    this.#offer.withdraws(held.stream);
  }
}

function streamsNamedAt(locator: Locator): StreamHold[] {
  switch (locator.kind) {
    case "plugin":
      return locator.name === streamPlugin && locator.data.kind === "stream" ? [{ url: locator.key, offer: locator.data.offer }] : [];
    case "element":
      return [];
    default:
      return assertNever(locator);
  }
}
