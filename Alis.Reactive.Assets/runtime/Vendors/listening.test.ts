import { describe, expect, test } from "vitest";
import { subscribe as subscribeKeeping, type Listener, type Unsubscribe } from "./index";

type Listening = Parameters<typeof subscribeKeeping>[1];

function subscribe(raiser: object, listening: Listening, event: string, listener: Listener): Unsubscribe {
  const kept: Unsubscribe[] = [];
  subscribeKeeping(raiser, listening, event, listener, (remove) => {
    kept.push(remove);
  });
  const [remove] = kept;
  if (remove === undefined) throw new Error("The subscribe kept no removal.");
  return remove;
}

async function rejectionsLeftUnheard(act: () => void): Promise<unknown[]> {
  const host = Reflect.get(globalThis, "process") as {
    on(event: "unhandledRejection", listener: (reason: unknown) => void): void;
    off(event: "unhandledRejection", listener: (reason: unknown) => void): void;
  };
  const unheard: unknown[] = [];
  const hears = (reason: unknown): void => { unheard.push(reason); };
  host.on("unhandledRejection", hears);
  try {
    act();
    await new Promise((settled) => { setTimeout(settled, 20); });
  } finally {
    host.off("unhandledRejection", hears);
  }
  return unheard;
}

class WardFeed {
  readonly listeners = new Map<string, Set<Listener>>();

  readonly removals: string[] = [];

  on(event: string, listener: Listener): void {
    let listeners = this.listeners.get(event);
    if (listeners === undefined) {
      listeners = new Set();
      this.listeners.set(event, listeners);
    }
    listeners.add(listener);
  }

  off(event: string, listener: Listener): void {
    this.removals.push(event);
    this.post(event, "during removal");
    this.listeners.get(event)?.delete(listener);
  }

  subscribe(event: string, listener: Listener): () => void {
    this.on(event, listener);
    return () => {
      this.off(event, listener);
    };
  }

  post(event: string, ...args: unknown[]): void {
    for (const listener of this.listeners.get(event) ?? []) listener(...args);
  }
}

function collector(): () => void {
  const host = Reflect.get(globalThis, "process") as {
    getBuiltinModule(name: "v8"): { setFlagsFromString(flags: string): void };
    getBuiltinModule(name: "vm"): { runInNewContext(source: string): unknown };
  };
  host.getBuiltinModule("v8").setFlagsFromString("--expose-gc");
  const collect = host.getBuiltinModule("vm").runInNewContext("gc");
  if (typeof collect !== "function") throw new Error("V8 did not expose collection.");
  return () => { Reflect.apply(collect, undefined, []); };
}

function nextTask(): Promise<void> {
  return new Promise((resolve) => { setTimeout(resolve, 0); });
}

function raisedOnce(feed: WardFeed): WeakRef<object> {
  const payload = { bed: "4" };
  feed.post("posted", payload);
  return new WeakRef(payload);
}

describe("when a vendor listens by a method pair", () => {
  test("ListenLeavesWithItsOwner: the named pair hears the named event and removes only its own listener", () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const release = subscribe(feed, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", (...args) => {
      heard.push(["card", ...args]);
    });
    subscribe(feed, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", (...args) => {
      heard.push(["page", ...args]);
    });

    feed.post("another", "unheard");
    feed.post("posted", "water", 4);
    release();
    feed.post("posted", "tea", 7);
    release();

    expect(heard).toStrictEqual([["card", "water", 4], ["page", "water", 4], ["page", "during removal"], ["page", "tea", 7]]);
    expect(feed.removals).toStrictEqual(["posted"]);
    expect(feed.listeners.get("posted")?.size).toBe(1);
  });

  test.each([undefined, "not a function"])("D12.8: a subscribe member held as %s is refused", (on) => {
    const feed = { on, off: () => undefined };

    expect(() => subscribe(feed, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", () => undefined))
      .toThrow(expect.objectContaining({ name: "Stop", message: "The method 'on' is not on the object that should hold it." }));
  });

  test.each([undefined, "not a function"])("D12.8: an unsubscribe member held as %s is refused before subscribing", (off) => {
    const added: string[] = [];
    const feed = {
      on(event: string): void {
        added.push(event);
      },
      off,
    };

    expect(() => subscribe(feed, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", () => undefined))
      .toThrow(expect.objectContaining({ name: "Stop", message: "The method 'off' is not on the object that should hold it." }));
    expect(added).toStrictEqual([]);
  });

  test("ThrownListenerRunsNothing: a method release silences its listener before a removal that raises and throws", () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    Object.defineProperty(feed, "off", {
      value(event: string): never {
        feed.post(event, "during failed removal");
        throw new Error("The feed refused removal.");
      },
    });
    const release = subscribe(feed, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", (...args) => {
      heard.push(args);
    });
    feed.post("posted", "before");

    expect(release).toThrow(new Error("The feed refused removal."));
    feed.post("posted", "after");
    release();

    expect(heard).toStrictEqual([["before"]]);
  });

  test("ListenLeavesWithItsOwner: release keeps the unsubscribe found with the subscribe", () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const release = subscribe(feed, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", (...args) => {
      heard.push(args);
    });
    Object.defineProperty(feed, "off", { value: undefined });
    feed.post("posted", "before");

    release();
    feed.post("posted", "after");

    expect(heard).toStrictEqual([["before"]]);
    expect(feed.removals).toStrictEqual(["posted"]);
  });
});

describe("when a vendor's subscribe registers the listener and then throws (D12.5)", () => {
  test("ListenLeavesWithItsOwner: the pair's unsubscribe takes the listener back and the subscribe's error leaves unchanged", () => {
    const feed = new WardFeed();
    const jammed = new Error("The feed jammed as it tuned in.");
    const vendor = {
      on(event: string, listener: Listener): void {
        feed.on(event, listener);
        throw jammed;
      },
      off(event: string, listener: Listener): void {
        feed.off(event, listener);
      },
    };

    expect(() => subscribe(vendor, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", () => undefined)).toThrow(jammed);

    expect(feed.removals).toStrictEqual(["posted"]);
    expect(feed.listeners.get("posted")?.size).toBe(0);
  });

  test("ListenLeavesWithItsOwner: an unsubscribe that throws as it takes the listener back is named beside the subscribe's error", () => {
    const vendor = {
      on(): void {
        throw new Error("The feed jammed as it tuned in.");
      },
      off(): void {
        throw new Error("The feed's dial is stuck.");
      },
    };

    expect(() => subscribe(vendor, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", () => undefined)).toThrow(
      "The method 'on' threw (The feed jammed as it tuned in.), and the method 'off' threw as it took the listener back (The feed's dial is stuck.).",
    );
  });
});

describe("when a vendor's pair returns a promise (D4.4, D12.5)", () => {
  const pair = { kind: "method", subscribe: "on", unsubscribe: "off" } as const;

  test("ListenLeavesWithItsOwner: a subscribe that returns a promise is refused, and the pair's unsubscribe takes back the listener it adds late", async () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const vendor = {
      on(event: string, listener: Listener): Promise<void> {
        return Promise.resolve().then(() => {
          feed.on(event, listener);
        });
      },
      off(event: string, listener: Listener): void {
        feed.off(event, listener);
      },
    };

    expect(() => subscribe(vendor, pair, "posted", (...args) => {
      heard.push(args);
    })).toThrow(expect.objectContaining({ name: "Stop", message: "The method 'on' returned a promise, so the listener it adds is not in place when it returns; a method pair adds its listener before it returns." }));
    await new Promise((settled) => { setTimeout(settled, 0); });
    feed.post("posted", "after");

    expect(feed.removals).toStrictEqual(["posted"]);
    expect(feed.listeners.get("posted")?.size).toBe(0);
    expect(heard).toStrictEqual([]);
  });

  test("ListenLeavesWithItsOwner: a subscribe's promise that rejects adds no second error", async () => {
    const vendor = {
      on(): Promise<void> {
        return Promise.reject(new Error("The feed jammed as it tuned in."));
      },
      off(): void {
        return undefined;
      },
    };

    const unheard = await rejectionsLeftUnheard(() => {
      expect(() => subscribe(vendor, pair, "posted", () => undefined)).toThrow(expect.objectContaining({ name: "Stop" }));
    });

    expect(unheard).toStrictEqual([]);
  });

  test("ThrownListenerRunsNothing: an unsubscribe that returns a promise is the listener's release error, and its rejection adds no second error", async () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const vendor = {
      on(event: string, listener: Listener): void {
        feed.on(event, listener);
      },
      off(): Promise<void> {
        return Promise.reject(new Error("The feed's dial is stuck."));
      },
    };
    const release = subscribe(vendor, pair, "posted", (...args) => {
      heard.push(args);
    });
    feed.post("posted", "before");

    const unheard = await rejectionsLeftUnheard(() => {
      expect(release).toThrow(expect.objectContaining({ name: "Stop", message: "The method 'off' returned a promise, so the listener it removes is not gone when it returns; a method pair removes its listener before it returns." }));
    });
    feed.post("posted", "after");

    expect(unheard).toStrictEqual([]);
    expect(heard).toStrictEqual([["before"]]);
  });
});

describe("when a vendor raises while its subscribe runs", () => {
  test("a returned subscribe that hands the listener its current value delivers it as the subscribe returns, in the order raised", () => {
    const heard: unknown[][] = [];
    const vendor = {
      start(event: string, listener: Listener): () => void {
        listener(event, "bed 7");
        listener(event, "bed 9");
        return () => undefined;
      },
    };

    subscribe(vendor, { kind: "returned", subscribe: "start" }, "freed", (...args) => {
      heard.push(args);
    });

    expect(heard).toStrictEqual([["freed", "bed 7"], ["freed", "bed 9"]]);
  });

  test("a pair's subscribe that raises as it adds its listener delivers the raise as the subscribe returns", () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const vendor = {
      on(event: string, listener: Listener): void {
        feed.on(event, listener);
        feed.post(event, "current");
      },
      off(event: string, listener: Listener): void {
        feed.off(event, listener);
      },
    };

    subscribe(vendor, { kind: "method", subscribe: "on", unsubscribe: "off" }, "posted", (...args) => {
      heard.push(args);
    });
    feed.post("posted", "later");

    expect(heard).toStrictEqual([["current"], ["later"]]);
  });
});

describe("when a vendor returns its unsubscriber", () => {
  test("ListenLeavesWithItsOwner: release calls the returned function for its own listener", () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const release = subscribe(feed, { kind: "returned", subscribe: "subscribe" }, "posted", (...args) => {
      heard.push(["card", ...args]);
    });
    subscribe(feed, { kind: "returned", subscribe: "subscribe" }, "posted", (...args) => {
      heard.push(["page", ...args]);
    });

    feed.post("another", "unheard");
    feed.post("posted", "water", 4);
    release();
    feed.post("posted", "tea", 7);
    release();

    expect(heard).toStrictEqual([["card", "water", 4], ["page", "water", 4], ["page", "during removal"], ["page", "tea", 7]]);
    expect(feed.removals).toStrictEqual(["posted"]);
    expect(feed.listeners.get("posted")?.size).toBe(1);
  });

  test.each([undefined, "not a function"])("D12.8: a returned subscribe held as %s is refused", (start) => {
    expect(() => subscribe({ start }, { kind: "returned", subscribe: "start" }, "posted", () => undefined))
      .toThrow(expect.objectContaining({ name: "Stop", message: "The method 'start' is not on the object that should hold it." }));
  });

  test.each([undefined, null, "not a function", {}])("D12.8: a subscribe returning %s starts no listener", (result) => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const vendor = {
      start(event: string, listener: Listener): unknown {
        feed.on(event, listener);
        feed.post(event, "inside subscribe");
        return result;
      },
    };

    expect(() => subscribe(vendor, { kind: "returned", subscribe: "start" }, "posted", (...args) => {
      heard.push(args);
    })).toThrow(expect.objectContaining({ name: "Stop", message: "The subscribe method 'start' returned no unsubscriber." }));
    feed.post("posted", "after refusal");

    expect(heard).toStrictEqual([]);
  });

  test("ListenLeavesWithItsOwner: the returned function is called without a receiver or arguments", () => {
    const removed: unknown[][] = [];
    const vendor = {
      start(): (this: unknown, ...args: unknown[]) => void {
        return function (this: unknown, ...args: unknown[]): void {
          removed.push([this === undefined, args]);
        };
      },
    };
    const release = subscribe(vendor, { kind: "returned", subscribe: "start" }, "posted", () => undefined);

    release();

    expect(removed).toStrictEqual([[true, []]]);
  });

  test("ThrownListenerRunsNothing: a returned release silences its listener before a remover that raises and throws", () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const vendor = {
      start(event: string, listener: Listener): () => void {
        feed.on(event, listener);
        return () => {
          feed.post(event, "during failed removal");
          throw new Error("The returned remover failed.");
        };
      },
    };
    const release = subscribe(vendor, { kind: "returned", subscribe: "start" }, "posted", (...args) => {
      heard.push(args);
    });
    feed.post("posted", "before");

    expect(release).toThrow(new Error("The returned remover failed."));
    feed.post("posted", "after");
    release();

    expect(heard).toStrictEqual([["before"]]);
  });
});

describe("when a vendor raises while its subscribe runs, the owner keeps the removal first (M12.X57001)", () => {
  test("the removal is kept before a raise held during the subscribe reaches the listener", () => {
    const order: string[] = [];
    const vendor = {
      start(event: string, listener: Listener): () => void {
        listener(event, "bed 7");
        return () => undefined;
      },
    };

    subscribeKeeping(vendor, { kind: "returned", subscribe: "start" }, "freed", (...args) => {
      order.push("heard " + String(args[1]));
    }, () => {
      order.push("kept");
    });

    expect(order).toStrictEqual(["kept", "heard bed 7"]);
  });

  test("a held raise whose listener releases the subscription drops the raises held behind it", () => {
    const heard: unknown[] = [];
    const removed: string[] = [];
    const kept: Unsubscribe[] = [];
    const vendor = {
      start(event: string, listener: Listener): () => void {
        listener("bed 7");
        listener("bed 9");
        return () => {
          removed.push(event);
        };
      },
    };

    subscribeKeeping(vendor, { kind: "returned", subscribe: "start" }, "freed", (bed) => {
      heard.push(bed);
      for (const remove of kept) remove();
    }, (remove) => {
      kept.push(remove);
    });

    expect(heard).toStrictEqual(["bed 7"]);
    expect(removed).toStrictEqual(["freed"]);
  });

  test("a raise the listener causes while held raises are delivered waits behind them, in the order raised", () => {
    const feed = new WardFeed();
    const heard: unknown[] = [];
    const vendor = {
      start(event: string, listener: Listener): () => void {
        feed.on(event, listener);
        feed.post(event, "bed 7");
        feed.post(event, "bed 9");
        return () => undefined;
      },
    };

    subscribe(vendor, { kind: "returned", subscribe: "start" }, "freed", (bed) => {
      heard.push(bed);
      if (bed === "bed 7") feed.post("freed", "bed 5");
    });
    feed.post("freed", "bed 4");

    expect(heard).toStrictEqual(["bed 7", "bed 9", "bed 5", "bed 4"]);
  });
});

describe("when a returned subscribe's unsubscriber returns a promise (M12.X57004)", () => {
  test("ThrownListenerRunsNothing: the promise is the listener's release error, and its rejection adds no second error", async () => {
    const feed = new WardFeed();
    const heard: unknown[][] = [];
    const vendor = {
      start(event: string, listener: Listener): () => Promise<void> {
        feed.on(event, listener);
        return () => Promise.reject(new Error("The store could not let go of its listener."));
      },
    };
    const release = subscribe(vendor, { kind: "returned", subscribe: "start" }, "posted", (...args) => {
      heard.push(args);
    });
    feed.post("posted", "before");

    const unheard = await rejectionsLeftUnheard(() => {
      expect(release).toThrow(expect.objectContaining({ name: "Stop", message: "The unsubscriber of the method 'start' returned a promise, so the listener it removes is not gone when it returns; an unsubscriber removes its listener before it returns." }));
    });
    feed.post("posted", "after");

    expect(unheard).toStrictEqual([]);
    expect(heard).toStrictEqual([["before"]]);
  });
});

describe("when a released listener's removal threw and its vendor still raises (D12.5)", () => {
  test("ThrownListenerRunsNothing: a raise after the release is dropped and keeps nothing it was raised with", async () => {
    const feed = new WardFeed();
    const collect = collector();
    const vendor = {
      start(event: string, listener: Listener): () => void {
        feed.on(event, listener);
        return () => {
          throw new Error("The returned remover failed.");
        };
      },
    };
    const release = subscribe(vendor, { kind: "returned", subscribe: "start" }, "posted", () => undefined);
    expect(release).toThrow(new Error("The returned remover failed."));

    const raised = raisedOnce(feed);
    await nextTask();
    collect();

    expect(raised.deref()).toBeUndefined();
  });

  test("ThrownListenerRunsNothing: a vendor that keeps the listener of a subscribe that threw keeps none of its raises", async () => {
    const feed = new WardFeed();
    const collect = collector();
    const vendor = {
      start(event: string, listener: Listener): unknown {
        feed.on(event, listener);
        return "no unsubscriber";
      },
    };
    expect(() => subscribe(vendor, { kind: "returned", subscribe: "start" }, "posted", () => undefined)).toThrow(expect.objectContaining({ name: "Stop" }));

    const raised = raisedOnce(feed);
    await nextTask();
    collect();

    expect(raised.deref()).toBeUndefined();
  });
});
