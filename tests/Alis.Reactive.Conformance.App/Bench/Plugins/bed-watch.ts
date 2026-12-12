interface BedFreed {
  readonly bed: string;
}

type FreedListener = (freed: BedFreed) => void;

const freedListeners = new Set<FreedListener>();

function showsListeners(): void {
  elementOf("store-listeners").textContent = String(freedListeners.size);
}

let lastFreed: BedFreed = { bed: "7" };

interface BedStore {
  subscribe(event: "freed", listener: FreedListener): () => void;
}

const bedStore: BedStore = {
  subscribe(event: string, listener: FreedListener): () => void {
    if (event !== "freed") throw new Error("The bed store raises no event '" + event + "'.");
    freedListeners.add(listener);
    showsListeners();
    listener(lastFreed);
    return () => {
      freedListeners.delete(listener);
      showsListeners();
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
  lastFreed = { bed: "4" };
  for (const listener of [...freedListeners]) listener(lastFreed);
});
