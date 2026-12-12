let rounds = 0;

interface RosterRounds {
  next(): number;
  nextLater(): Promise<number>;
}

const rosterRounds: RosterRounds = {
  next(): number {
    rounds += 1;
    return rounds;
  },
  nextLater(): Promise<number> {
    rounds += 1;
    return Promise.resolve(rounds);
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

provide("roster-rounds", rosterRounds);
