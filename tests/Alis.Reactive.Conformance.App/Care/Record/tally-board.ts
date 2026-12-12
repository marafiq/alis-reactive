interface TallyBoard {
  announce(): void;
}

const board: TallyBoard = {
  announce(): void {
    let reads = 0;
    const tally = {
      get count(): number {
        reads += 1;
        return reads;
      },
    };
    document.dispatchEvent(new CustomEvent("tallyAnnounced", { detail: tally }));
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

provide("tally-board", board);
