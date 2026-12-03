import type { UiTreeElement } from "@ui-sdk/web/tree";

interface Child {
  readonly value: string;
  readonly label: string;
  readonly hasChildren: boolean;
}

interface Demand {
  readonly key: string;
  readonly ticket: string;
}

interface Pending {
  readonly group: Element;
  readonly complete: () => void;
  readonly fail: (reason: Error) => void;
  readonly release: () => void;
}

function treeChild(child: Child): HTMLElement {
  const item = document.createElement("ui-tree-item");
  item.setAttribute("value", child.value);
  const label = document.createElement("ui-tree-item-label");
  label.textContent = child.label;
  if (child.hasChildren) item.append(document.createElement("ui-tree-item-indicator"));
  item.append(label);
  if (child.hasChildren) item.append(document.createElement("ui-tree-group"));
  return item;
}

class TreeLoader extends HTMLElement {
  #tree: UiTreeElement | undefined;
  #pending = new Map<string, Pending>();

  connectedCallback(): void {
    const tree = this.closest("ui-tree");
    if (tree === null) throw new Error("Place the NativeWeb tree loader inside its ui-tree.");
    if (tree.loadChildren !== undefined) throw new Error("A ui-tree can own one child loader.");
    this.#tree = tree;
    tree.loadChildren = this.#load;
  }

  disconnectedCallback(): void {
    if (this.#tree?.loadChildren === this.#load) {
      Reflect.set(this.#tree, "loadChildren", undefined);
    }
    this.#tree = undefined;
    for (const ticket of this.#pending.keys()) this.failed(ticket);
  }

  #load = (key: string, { signal }: { signal: AbortSignal }): Promise<void> => {
    return new Promise((resolve, reject) => {
      const group = [...this.#tree?.querySelectorAll("ui-tree-item") ?? []].find(item =>
        item.closest("ui-tree") === this.#tree && item.getAttribute("value") === key)?.querySelector(":scope > ui-tree-group");
      if (group === null || group === undefined || signal.aborted) throw new Error("The requested tree branch is unavailable.");
      const ticket = crypto.randomUUID();
      const cancel = () => { this.failed(ticket); };
      signal.addEventListener("abort", cancel, { once: true });
      this.#pending.set(ticket, { group, complete: resolve, fail: reject, release: () => { signal.removeEventListener("abort", cancel); } });
      this.dispatchEvent(new CustomEvent<Demand>("childrenrequested", { detail: { key, ticket } }));
    });
  };

  accept(ticket: string, children: readonly Child[]): void {
    const pending = this.#take(ticket);
    if (pending === undefined) return;
    try {
      pending.group.replaceChildren(...children.map(treeChild));
      pending.complete();
    } catch (error) {
      pending.fail(error instanceof Error ? error : new Error(String(error)));
    }
  }

  failed(ticket: string): void {
    this.#take(ticket)?.fail(new Error("The tree children could not be loaded."));
  }

  #take(ticket: string): Pending | undefined {
    const pending = this.#pending.get(ticket);
    pending?.release();
    this.#pending.delete(ticket);
    return pending;
  }
}

customElements.define("alis-native-web-tree-loader", TreeLoader);
