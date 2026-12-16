interface BedFreed {
  readonly bed: string;
}

type FreedListener = (freed: BedFreed) => void;

const freedListeners = new Set<FreedListener>();

function showsListeners(): void {
  elementOf("store-listeners").textContent = String(freedListeners.size);
}

interface BedStore {
  subscribe(event: "freed", listener: FreedListener): () => Promise<void>;
}

const bedStore: BedStore = {
  subscribe(event: string, listener: FreedListener): () => Promise<void> {
    if (event !== "freed") throw new Error("The bed store raises no event '" + event + "'.");
    freedListeners.add(listener);
    showsListeners();
    return async () => {
      await Promise.resolve();
      throw new Error("The bed store could not let go of its listener.");
    };
  },
};

function provide(name: string, instance: unknown): void {
  const queue: unknown = Reflect.get(window, "__alisPlugins");
  if (Array.isArray(queue)) {
    queue.push({ name, instance });
    return;
  }
  Reflect.set(window, "__alisPlugins", [{ name, instance }]);
}

function elementOf(id: string): HTMLElement {
  const element = document.getElementById(id);
  if (element === null) throw new Error("The page holds no element '" + id + "'.");
  return element;
}

provide("bedstore", bedStore);

elementOf("free-bed-4").addEventListener("click", () => {
  for (const listener of [...freedListeners]) listener({ bed: "4" });
});
