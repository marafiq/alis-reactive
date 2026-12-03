import type { UiSelectElement } from "@ui-sdk/web/select";

interface Option {
  readonly value: string;
  readonly label: string;
}

interface Page {
  readonly items: readonly Option[];
  readonly hasMore: boolean;
}

function part<T extends Element>(node: T | null, name: string): T {
  if (node === null) throw new Error("NativeWebSelect is missing " + name);
  return node;
}

class OptionWindow extends HTMLElement {
  #items: Option[] = [];
  #mounted = new Map<number, HTMLElement>();
  #query = "";
  #pending = false;
  #more = true;
  #open = false;
  #listeners!: AbortController;
  #select!: UiSelectElement;
  #scroll!: HTMLElement;
  #rows!: HTMLElement;
  #status!: HTMLElement;
  #retry!: HTMLButtonElement;
  #rowHeight = 0;
  #overscan = 0;

  connectedCallback() {
    this.#listeners = new AbortController();
    const options = { signal: this.#listeners.signal };
    this.#select = part(this.querySelector("ui-select"), "ui-select");
    this.#scroll = part(this.querySelector<HTMLElement>(".nw-scroll"), ".nw-scroll");
    this.#rows = part(this.querySelector<HTMLElement>(".nw-rows"), ".nw-rows");
    this.#status = part(this.querySelector<HTMLElement>('[role="status"]'), "status");
    this.#retry = part(this.querySelector<HTMLButtonElement>("[data-retry]"), "[data-retry]");
    this.#rowHeight = Number(this.dataset["rowHeight"]);
    this.#overscan = Number(this.dataset["overscan"]);
    this.style.display = "block";
    this.#scroll.style.overflowY = "auto";
    this.#scroll.style.overscrollBehavior = "contain";
    this.#scroll.style.setProperty("overflow-anchor", "none");
    this.#rows.style.position = "relative";
    this.#scroll.style.height = String(this.#rowHeight * Number(this.dataset["viewportRows"])) + "px";
    this.#scroll.addEventListener("scroll", () => {
      this.#render();
      if (this.#items.length > 0 && this.#scroll.scrollTop + this.#scroll.clientHeight >= this.#items.length * this.#rowHeight) this.#demand();
    }, options);
    this.#select.addEventListener("openchange", event => {
      this.#open = event.detail.value;
      if (this.#open && (this.#items.length === 0 || this.#query !== this.#select.query)) {
        this.#search(this.#select.query);
      }
    }, options);
    this.#select.addEventListener("querychange", event => {
      if (this.#open && this.#query !== event.detail.value) this.#search(event.detail.value);
    }, options);
    this.#select.addEventListener("loadmore", () => { this.#demand(); }, options);
    this.#select.addEventListener("highlight", event => { this.#reveal(event.detail.index); }, options);
    this.#select.addEventListener("valuechange", event => {
      const selected = this.#items.find(item => item.value === event.detail.value);
      if (selected !== undefined) part(this.#select.querySelector("ui-select-value"), "ui-select-value").textContent = selected.label;
    }, options);
    this.#retry.addEventListener("click", () => { this.#demand(); }, options);
  }

  disconnectedCallback() {
    this.#listeners.abort();
    this.#pending = false;
    this.#open = false;
  }

  #search(query: string) {
    this.#query = query;
    this.#items = [];
    this.#pending = true;
    this.#more = true;
    this.#scroll.scrollTop = 0;
    this.#render();
    this.#select.items = [];
    this.#pending = false;
    this.#demand();
  }

  #demand() {
    if (!this.#open || this.#pending || !this.#more) return;
    this.#pending = true;
    this.#retry.hidden = true;
    this.#status.textContent = "Loading options…";
    this.dispatchEvent(new CustomEvent("pagedemand", {
      detail: { query: this.#query, offset: this.#items.length },
    }));
  }

  accept(page: Page) {
    this.#items = this.#items.concat(page.items);
    this.#more = page.hasMore && page.items.length > 0;
    this.#render();
    this.#select.items = this.#items;
    this.#pending = false;
    this.#status.textContent = String(this.#items.length) + " options loaded";
  }

  failed() {
    this.#pending = false;
    this.#status.textContent = "Could not load options.";
    this.#retry.hidden = false;
  }

  #reveal(index: number) {
    if (index < 0 || index >= this.#items.length) return;
    const top = index * this.#rowHeight;
    const height = this.#scroll.clientHeight;
    if (height === 0) return;
    if (top < this.#scroll.scrollTop) this.#scroll.scrollTop = top;
    else if (top + this.#rowHeight > this.#scroll.scrollTop + height) {
      this.#scroll.scrollTop = top + this.#rowHeight - height;
    }
    this.#render();
  }

  #render() {
    const height = this.#rowHeight;
    const top = this.#scroll.scrollTop;
    const first = Math.max(0, Math.floor(top / height) - this.#overscan);
    const end = Math.min(this.#items.length, Math.ceil((top + this.#scroll.clientHeight) / height) + this.#overscan);
    this.#rows.style.height = String(this.#items.length * height) + "px";
    for (const [index, row] of this.#mounted) {
      if (index < first || index >= end) {
        row.remove();
        this.#mounted.delete(index);
      }
    }
    for (let index = end - 1; index >= first; index--) {
      if (this.#mounted.has(index)) continue;
      const item = this.#items[index];
      if (item === undefined) throw new Error("Missing loaded option at " + String(index));
      const row = document.createElement("ui-select-item");
      row.setAttribute("value", item.value);
      row.setAttribute("label", item.label);
      row.setAttribute("index", String(index));
      row.style.position = "absolute";
      row.style.insetInline = "0";
      row.style.boxSizing = "border-box";
      row.style.top = String(index * height) + "px";
      row.style.height = String(height) + "px";
      row.textContent = item.label;
      this.#rows.insertBefore(row, this.#mounted.get(index + 1) ?? null);
      this.#mounted.set(index, row);
    }
  }
}

customElements.define("alis-native-web-select-window", OptionWindow);
