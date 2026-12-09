interface BedFreed {
  readonly bed: string;
}

type FreedListener = (freed: BedFreed) => void;

interface BedBoard {
  onFreed: FreedListener | null;
}

let lastFreed: BedFreed = { bed: "7" };

let freedListener: FreedListener | null = null;

const bedBoard: BedBoard = {
  get onFreed(): FreedListener | null {
    return freedListener;
  },
  set onFreed(listener: FreedListener | null) {
    freedListener = listener;
    listener?.(lastFreed);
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

provide("bedboard", bedBoard);

elementOf("free-bed-4").addEventListener("click", () => {
  lastFreed = { bed: "4" };
  freedListener?.(lastFreed);
});
