interface WaitDetail {
  waitUntil(promise: Promise<unknown>): void;
}

interface Work {
  readonly resolve: () => void;
  readonly reject: (reason: Error) => void;
}

function waits(detail: unknown): detail is WaitDetail {
  return detail !== null && typeof detail === "object" && "waitUntil" in detail && typeof detail.waitUntil === "function";
}

class EventWork extends HTMLElement {
  #listeners: AbortController | undefined;
  #work = new Map<string, Work>();

  connectedCallback(): void {
    const sourceId = this.dataset["source"];
    const name = this.dataset["event"];
    const source = sourceId === undefined ? null : document.getElementById(sourceId);
    if (source === null || name === undefined) throw new Error("Missing event source or event name for NativeWeb event work.");
    this.#listeners = new AbortController();
    source.addEventListener(name, event => {
      if (!(event instanceof CustomEvent) || !waits(event.detail)) throw new Error(name + " did not supply its declared waitUntil method.");
      const ticket = crypto.randomUUID();
      const pending = new Promise<void>((resolve, reject) => { this.#work.set(ticket, { resolve, reject }); });
      event.detail.waitUntil(pending);
      this.dispatchEvent(new CustomEvent("workrequested", { detail: { event, ticket } }));
    }, { signal: this.#listeners.signal });
  }

  disconnectedCallback(): void {
    this.#listeners?.abort();
    for (const ticket of this.#work.keys()) this.failed(ticket);
  }

  complete(ticket: string): void {
    this.#work.get(ticket)?.resolve();
    this.#work.delete(ticket);
  }

  failed(ticket: string): void {
    this.#work.get(ticket)?.reject(new Error("The requested event work did not complete."));
    this.#work.delete(ticket);
  }
}

customElements.define("alis-native-web-event-work", EventWork);
