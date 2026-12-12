import { describe, expect, test } from "vitest";
import { Hubs, ReconnectOffer, type HubConnection, type ReconnectContract } from "./index";

type PlanDocument = Parameters<Hubs["holds"]>[0];
type Owner = Parameters<Hubs["holds"]>[1];
type Removal = Parameters<Owner["holds"]>[0];

class Connection implements HubConnection {
  connectionId: string | null = null;
  readonly #handlers = new Map<string, ((...args: unknown[]) => void)[]>();
  readonly #starts: { resolve: () => void; reject: (error: Error) => void }[] = [];
  #reconnecting: () => void = () => undefined;
  #reconnected: (connectionId?: string) => void = () => undefined;
  #closed: () => void = () => undefined;
  #connected = false;
  stopped = false;

  start(): Promise<void> {
    return new Promise((resolve, reject) => {
      this.#starts.push({ resolve, reject });
    });
  }

  stop(): Promise<void> {
    this.stopped = true;
    return Promise.resolve();
  }

  on(name: string, handler: (...args: unknown[]) => void): void {
    this.#handlers.set(name, [...(this.#handlers.get(name) ?? []), handler]);
  }

  off(name: string, handler: (...args: unknown[]) => void): void {
    this.#handlers.set(name, (this.#handlers.get(name) ?? []).filter((held) => held !== handler));
  }

  listening(name: string): number {
    return (this.#handlers.get(name) ?? []).length;
  }

  invoke(method: string, ...args: unknown[]): Promise<unknown> {
    if (!this.#connected) return Promise.reject(new Error("Cannot send data if the connection is not in the 'Connected' State."));
    return Promise.resolve(method + " " + JSON.stringify(args));
  }

  send(): Promise<void> {
    if (!this.#connected) return Promise.reject(new Error("Cannot send data if the connection is not in the 'Connected' State."));
    return Promise.resolve();
  }

  onreconnecting(callback: () => void): void {
    this.#reconnecting = callback;
  }

  onreconnected(callback: (connectionId?: string) => void): void {
    this.#reconnected = callback;
  }

  onclose(callback: () => void): void {
    this.#closed = callback;
  }

  get tries(): number {
    return this.#starts.length;
  }

  accepts(connectionId: string): void {
    this.connectionId = connectionId;
    this.#connected = true;
    this.#starts.at(-1)?.resolve();
  }

  refuses(): void {
    this.#starts.at(-1)?.reject(new Error("Failed to complete negotiation with the server: Error: Service Unavailable: Status code '503'"));
  }

  drops(): void {
    this.#connected = false;
    this.#reconnecting();
  }

  reconnects(connectionId: string): void {
    this.connectionId = connectionId;
    this.#connected = true;
    this.#reconnected(connectionId);
  }

  givesUp(): void {
    this.#connected = false;
    this.#closed();
  }

  pushes(name: string, ...args: unknown[]): void {
    for (const handler of this.#handlers.get(name) ?? []) handler(...args);
  }
}

class SlotOwner implements Owner {
  readonly #held: Removal[] = [];
  readonly #other: Removal[] = [];

  runs(end: Removal): void {
    this.#other.push(end);
  }

  mounts(unmount: Removal): void {
    this.#other.push(unmount);
  }

  listens(remove: Removal): void {
    this.#other.push(remove);
  }

  holds(release: Removal): void {
    this.#held.push(release);
  }

  registers(drop: Removal): void {
    this.#other.push(drop);
  }

  release(): void {
    for (const release of this.#held.splice(0)) release();
  }
}

function planNaming(...urls: string[]): PlanDocument {
  return {
    version: 7, planId: "round",
    culture: { name: "en-US", collation: "en-US", decimal: ".", group: ",", negative: "-", positive: "+", hyphen: true, integer: { group: false, exponent: false }, fraction: { group: true, exponent: true } },
    timeZone: { kind: "clock" }, trace: { kind: "off" }, vendors: {},
    objects: Object.fromEntries(urls.map((url) => ["$hub:" + url, {
      kind: "plugin", name: "alis.hub", key: url,
      listen: { kind: "method", subscribe: "addEventListener", unsubscribe: "removeEventListener" },
      data: { kind: "hub", offer: true, waits: [0, 2000], client: "/hub.js" },
    }] as const)),
    handlers: [],
  };
}

async function settles(): Promise<void> {
  for (let turn = 0; turn < 10; turn += 1) await Promise.resolve();
}

type Waits = ConstructorParameters<typeof Hubs>[0]["waits"];

const waitsNothing: Waits = () => Promise.resolve();

function page(waits: Waits = waitsNothing) {
  const connections: [string, Connection][] = [];
  const waited: number[] = [];
  const offer: string[] = [];
  const errors: string[] = [];
  const retries: (() => void)[] = [];
  const contract: ReconnectContract = {
    show: (retry) => {
      offer.push("show");
      retries.push(retry);
    },
    hide: () => {
      offer.push("hide");
    },
  };
  const hubs = new Hubs({
    client: () => Promise.resolve({
      connection: (url) => {
        const connection = new Connection();
        connections.push([url, connection]);
        return connection;
      },
    }),
    waits: (milliseconds, cancelled) => {
      waited.push(milliseconds);
      return waits(milliseconds, cancelled);
    },
    logs: (error) => {
      errors.push(error);
    },
  }, new ReconnectOffer(() => contract, (error) => {
    errors.push(error);
  }));
  const connection = (url: string) => connections.find(([at]) => at === url)?.[1] ?? new Connection();
  const heard: string[] = [];
  const hears = (url: string, ...names: string[]) => {
    for (const name of names) hubs.of(url).addEventListener(name, (...args: unknown[]) => heard.push(name + (args.length === 0 ? "" : " " + JSON.stringify(args))));
  };
  const hearsMessages = (url: string, ...names: string[]) => {
    for (const name of names) hubs.of(url).messages.addEventListener(name, (...args: unknown[]) => heard.push("message " + name + " " + JSON.stringify(args)));
  };
  const retry = () => {
    retries.at(-1)?.();
  };
  return { hubs, connection, waited, offer, errors, heard, hears, hearsMessages, retry };
}

describe("a SignalR hub", () => {
  test("a first start refused on every try waits the plan's waits, then runs its closed steps and shows the offer, with no reconnecting", async () => {
    const line = page();
    line.hubs.holds(planNaming("/line"), new SlotOwner());
    line.hears("/line", "reconnecting", "closed");
    for (let tried = 0; tried < 3; tried += 1) {
      await settles();
      line.connection("/line").refuses();
    }
    await settles();
    expect(line.connection("/line").tries).toBe(3);
    expect(line.waited).toEqual([0, 2000]);
    expect(line.heard).toEqual(["closed"]);
    expect(line.offer).toEqual(["show"]);
  });

  test("a start the server refuses logs its cause naming the hub, while an accepted start and one its release cut log nothing", async () => {
    const line = page();
    line.hubs.holds(planNaming("/line"), new SlotOwner());
    await settles();
    line.connection("/line").refuses();
    await settles();
    line.connection("/line").accepts("second");
    await settles();
    expect(line.errors).toEqual(["The hub '/line' did not start: Failed to complete negotiation with the server: Error: Service Unavailable: Status code '503'"]);
    expect(line.hubs.of("/line").state).toBe("open");

    const cut = page();
    const card = new SlotOwner();
    cut.hubs.holds(planNaming("/line"), card);
    await settles();
    card.release();
    cut.connection("/line").refuses();
    await settles();
    expect(cut.errors).toEqual([]);
  });

  test("a retry that opens a hub that gave up runs its reconnected steps with the connection id and hides the offer", async () => {
    const line = page();
    line.hubs.holds(planNaming("/line"), new SlotOwner());
    line.hears("/line", "reconnected", "closed");
    await settles();
    line.connection("/line").accepts("first");
    await settles();
    line.connection("/line").givesUp();
    line.retry();
    await settles();
    line.connection("/line").accepts("second");
    await settles();
    expect(line.heard).toEqual(["closed", "reconnected [{\"connectionId\":\"second\"}]"]);
    expect(line.offer).toEqual(["show", "hide"]);
    expect(line.hubs.of("/line").state).toBe("open");
  });

  test("a push with one object runs its handlers with it as data, and one with two arguments logs one error and runs nothing", async () => {
    const line = page();
    line.hubs.holds(planNaming("/line"), new SlotOwner());
    line.hearsMessages("/line", "statusChanged");
    await settles();
    line.connection("/line").accepts("first");
    await settles();
    line.connection("/line").pushes("statusChanged", { resident: "Ada" }, { resident: "Ben" });
    line.connection("/line").pushes("statusChanged", { resident: "Ada" });
    expect(line.heard).toEqual(["message statusChanged [{\"data\":{\"resident\":\"Ada\"}}]"]);
    expect(line.errors).toEqual(["The hub '/line' pushed 'statusChanged' with 2 arguments, where its handlers read one object."]);
  });

  test("an invoke before the first start waits for it, and one while the hub reconnects is rejected naming the hub and the method", async () => {
    const line = page();
    line.hubs.holds(planNaming("/line"), new SlotOwner());
    const early = line.hubs.of("/line").invoke("Roster");
    await settles();
    line.connection("/line").accepts("first");
    await expect(early).resolves.toBe("Roster []");
    line.connection("/line").drops();
    await expect(line.hubs.of("/line").invoke("Roster")).rejects.toThrow("The hub '/line' did not run Roster: Cannot send data if the connection is not in the 'Connected' State.");
  });

  test("unloading the only card that holds a hub that gave up stops it and hides the offer, while a hub the page also holds keeps it", async () => {
    const round = page();
    const card = new SlotOwner();
    round.hubs.holds(planNaming("/bed"), card);
    await settles();
    round.connection("/bed").accepts("first");
    await settles();
    round.connection("/bed").givesUp();
    card.release();
    expect(round.connection("/bed").stopped).toBe(true);
    expect(round.offer).toEqual(["show", "hide"]);

    const held = page();
    const heldCard = new SlotOwner();
    held.hubs.holds(planNaming("/bed"), new SlotOwner());
    held.hubs.holds(planNaming("/bed"), heldCard);
    await settles();
    held.connection("/bed").accepts("first");
    await settles();
    held.connection("/bed").givesUp();
    heldCard.release();
    expect(held.offer).toEqual(["show"]);
  });

  test("unloading the only card that holds a hub waiting to try its first start again cancels the wait, and no try follows (D12.6)", async () => {
    const pending: AbortSignal[] = [];
    const line = page((_, cancelled) => new Promise<void>((settled) => {
      pending.push(cancelled);
      cancelled.addEventListener("abort", () => { settled(); });
    }));
    const card = new SlotOwner();
    line.hubs.holds(planNaming("/line"), card);
    await settles();
    line.connection("/line").refuses();
    await settles();
    expect(pending.map((cancelled) => cancelled.aborted)).toEqual([false]);
    card.release();
    await settles();
    expect(pending.map((cancelled) => cancelled.aborted)).toEqual([true]);
    expect(line.connection("/line").tries).toBe(1);
    expect(line.waited).toEqual([0]);
  });

  test("a push named closed runs its handlers with its data, and the hub giving up runs only its closed steps (D21.4, D21.5)", async () => {
    const line = page();
    line.hubs.holds(planNaming("/line"), new SlotOwner());
    line.hears("/line", "closed");
    line.hearsMessages("/line", "closed");
    await settles();
    line.connection("/line").accepts("first");
    await settles();
    line.connection("/line").pushes("closed", { text: "The ward closes at noon." });
    line.connection("/line").givesUp();
    expect(line.heard).toEqual(["message closed [{\"data\":{\"text\":\"The ward closes at noon.\"}}]", "closed"]);
    expect(line.errors).toEqual([]);
  });

  test("the last listener of a push leaving takes the client's handler off the connection, while another push's stays (D12.4)", async () => {
    const line = page();
    line.hubs.holds(planNaming("/line"), new SlotOwner());
    const card = (): void => { line.heard.push("card"); };
    line.hubs.of("/line").messages.addEventListener("statusChanged", card);
    line.hearsMessages("/line", "rosterChanged");
    await settles();
    line.connection("/line").accepts("first");
    await settles();
    line.hubs.of("/line").messages.removeEventListener("statusChanged", card);
    line.connection("/line").pushes("statusChanged", { resident: "Ada" }, { resident: "Ben" });
    line.connection("/line").pushes("rosterChanged", { ward: "North" });
    expect(line.connection("/line").listening("statusChanged")).toBe(0);
    expect(line.heard).toEqual(["message rosterChanged [{\"data\":{\"ward\":\"North\"}}]"]);
    expect(line.errors).toEqual([]);
  });
});

describe("the reconnect plugin's answers (D4.3)", () => {
  function offered(show: () => unknown): string[] {
    const errors: string[] = [];
    const offer = new ReconnectOffer(() => ({ show, hide: () => undefined }), (error) => {
      errors.push(error);
    });
    offer.counts({ retries: () => undefined }, true);
    return errors;
  }

  test("an answer whose then getter throws is no promise, so the offer runs no then and logs nothing", async () => {
    const errors = offered(() => ({
      get then(): never {
        throw new Error("The banner is no promise.");
      },
    }));
    await settles();
    expect(errors).toEqual([]);
  });

  test("a rejected promise whose own then is undefined is logged naming the member", async () => {
    const errors = offered(() => Object.defineProperty(Promise.reject(new Error("The banner failed.")), "then", { value: undefined }));
    await settles();
    expect(errors).toEqual(["The plugin 'reconnect' rejected from show(retry): The banner failed."]);
  });
});
