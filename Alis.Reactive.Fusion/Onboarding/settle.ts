interface Settle {
  readonly poll: number;
  readonly quiet: number;
  readonly bound: number;
}

export const SETTLE: Settle = { poll: 50, quiet: 1000, bound: 10000 };

export function settled(seen: () => readonly { readonly name: string }[], timing: Settle): Promise<void> {
  const start = seen().length;
  return new Promise((resolve, reject) => {
    const poll = (count: number, still: number, waited: number): void => {
      const calls = seen();
      const now = calls.length;
      const quiet = now === count ? still + timing.poll : 0;
      if (quiet >= timing.quiet) {
        resolve();
        return;
      }
      if (waited >= timing.bound) {
        reject(new Error("the calls the probe saw still grew " + String(timing.bound) + " ms after a gesture: " + [...new Set(calls.slice(start).map((call) => call.name))].sort().join(", ")));
        return;
      }
      setTimeout(() => {
        poll(now, quiet, waited + timing.poll);
      }, timing.poll);
    };
    setTimeout(() => {
      poll(start, 0, timing.poll);
    }, timing.poll);
  });
}
