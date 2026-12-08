import { assertNever, type Locator } from "../Schema/index";
import type { Attributes } from "../Tracing/index";

export const streamPlugin = "alis.stream";
export const hubPlugin = "alis.hub";

export type ConnectionState = "connecting" | "open" | "reconnecting" | "closed";

export interface ReconnectContract {
  show(retry: () => void): unknown;
  hide(): unknown;
}

export interface Offered {
  retries(): void;
}

export class ReconnectOffer {
  readonly #reconnect: () => ReconnectContract;
  readonly #logs: (error: string) => void;
  readonly #offered = new Set<Offered>();

  constructor(reconnect: () => ReconnectContract, logs: (error: string) => void) {
    this.#reconnect = reconnect;
    this.#logs = logs;
  }

  contract(): ReconnectContract {
    return this.#reconnect();
  }

  holds(connection: Offered): boolean {
    return this.#offered.has(connection);
  }

  counts(connection: Offered, unanswered: boolean): void {
    const before = this.#offered.size;
    if (unanswered) this.#offered.add(connection);
    else this.#offered.delete(connection);
    this.#tells(before);
  }

  withdraws(connection: Offered): void {
    this.counts(connection, false);
  }

  #tells(before: number): void {
    const after = this.#offered.size;
    if (before === 0 && after > 0) this.#asks("show(retry)", (contract) => contract.show(() => {
      this.#retries();
    }));
    if (before > 0 && after === 0) this.#asks("hide()", (contract) => contract.hide());
  }

  #asks(member: string, call: (contract: ReconnectContract) => unknown): void {
    let returned: unknown;
    try {
      returned = call(this.#reconnect());
    } catch (error) {
      this.#logs("The plugin 'reconnect' threw from " + member + ": " + messageOf(error));
      return;
    }
    if (!isThenable(returned)) return;
    Promise.resolve(returned).then(runsNothing, (error: unknown) => {
      this.#logs("The plugin 'reconnect' rejected from " + member + ": " + messageOf(error));
    });
  }

  #retries(): void {
    for (const connection of [...this.#offered]) connection.retries();
  }
}

export function transportOf(locator: Locator): Attributes {
  switch (locator.kind) {
    case "plugin":
      if (locator.name === streamPlugin) return { "alis.transport": "server-sent events" };
      return locator.name === hubPlugin ? { "alis.transport": "SignalR" } : {};
    case "element":
      return {};
    default:
      return assertNever(locator);
  }
}

export function callsAHub(locator: Locator): boolean {
  switch (locator.kind) {
    case "plugin":
      return locator.name === hubPlugin;
    case "element":
      return false;
    default:
      return assertNever(locator);
  }
}

export function reconnectContract(found: unknown): ReconnectContract {
  if (typeof found !== "object" || found === null) throw new Error("The plugin 'reconnect' is no object.");
  const show: unknown = Reflect.get(found, "show");
  const hide: unknown = Reflect.get(found, "hide");
  if (typeof show !== "function" || typeof hide !== "function") throw new Error("The plugin 'reconnect' has no show(retry) and hide().");
  return {
    show: (retry): unknown => Reflect.apply(show, found, [retry]),
    hide: (): unknown => Reflect.apply(hide, found, []),
  };
}

function isThenable(value: unknown): value is PromiseLike<unknown> {
  return typeof value === "object" && value !== null && typeof Reflect.get(value, "then") === "function";
}

function runsNothing(): void {
  return undefined;
}

function messageOf(error: unknown): string {
  return error instanceof Error ? error.message : String(error);
}
