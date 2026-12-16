import { describe, expect, test, vi } from "vitest";
import type { Asker, PlanScript, SlotPage } from "./index";

async function theSlots() {
  vi.resetModules();
  return import("./index");
}

class Box {
  readonly id: string;
  parentElement: Box | null;

  constructor(id: string, parentElement: Box | null) {
    this.id = id;
    this.parentElement = parentElement;
  }
}

interface Content {
  readonly name: string;
  readonly nodes: readonly Box[];
  readonly plans: readonly PlanScript[];
  readonly scripts: readonly string[];
}

type Page = SlotPage<Box, Content>;
type Plan = Parameters<Page["starts"]>[0];
type Owner = Parameters<Page["starts"]>[1];
type Root = Parameters<Page["mounts"]>[0];

const eventTargets = { kind: "method", subscribe: "addEventListener", unsubscribe: "removeEventListener" } as const;
const none = { kind: "none" } as const;

function aPlan(planId: string, slots: readonly string[]): Plan {
  return {
    version: 7,
    planId,
    culture: {
      name: "en-US",
      collation: "en-US",
      decimal: ".",
      group: ",",
      negative: "-",
      positive: "+",
      hyphen: true,
      integer: { group: false, exponent: false },
      fraction: { group: true, exponent: true },
    },
    timeZone: { kind: "clock" },
    trace: { kind: "off" },
    vendors: {},
    objects: Object.fromEntries(slots.map((slot) => ["$slot:" + slot, { kind: "plugin", name: "alis.slot", key: slot, listen: eventTargets, data: none }])),
    handlers: [],
  };
}

function itsScript(plan: Plan, script: Box): PlanScript {
  return { read: { kind: "plan", plan }, script };
}

class Hall implements Page {
  readonly chart: string[] = [];
  readonly body = new Box("", null);
  readonly stuck = new Set<string>();
  readonly torn = new Set<string>();
  readonly onInsert = new Map<string, () => void>();
  readonly onStart = new Map<string, () => void>();
  readonly holding = new Map<string, string>();
  asker: Asker = "goes on";
  readonly #boxes: Box[] = [];
  readonly #contents = new Map<string, Content>();
  readonly #inside = new Map<Box, Content>();
  readonly #waiting: (() => void)[] = [];

  box(id: string, parentElement: Box | null): Box {
    const box = new Box(id, parentElement);
    this.#boxes.push(box);
    return box;
  }

  writes(content: Content): string {
    this.#contents.set(content.name, content);
    return content.name;
  }

  returns(): void {
    this.chart.push("the run in its step returned");
    for (const returned of this.#waiting.splice(0)) returned();
  }

  readonly elementById = (id: string): Box | null => this.#boxes.find((box) => box.id === id && this.#isOnThePage(box)) ?? null;

  readonly holdsContent = (container: Box): boolean => this.#boxes.some((box) => box.parentElement === container);

  readonly parsed = (html: string): Content => {
    const content = this.#contents.get(html);
    if (content === undefined) throw new Error("The hall writes no content named " + html + ".");
    return content;
  };

  readonly plansIn = (content: Content): readonly PlanScript[] => content.plans;

  readonly admits = (arriving: readonly { readonly plan: Plan; readonly place: string }[]): void => {
    for (const { plan, place } of arriving) {
      const holder = this.holding.get(plan.planId);
      if (holder !== undefined) throw new Error("Input 'ward' is already held by plan '" + holder + "' on the page; plan '" + plan.planId + "' " + place + " did not start.");
    }
  };

  readonly replaces = (container: Box, content: Content): void => {
    if (this.torn.has(content.name)) throw new Error("The markup of " + content.name + " is torn.");
    this.#leaves(container);
    for (const node of content.nodes) node.parentElement = container;
    this.#inside.set(container, content);
    this.chart.push("'" + container.id + "' shows " + content.name);
    this.onInsert.get(content.name)?.();
  };

  readonly empties = (container: Box): void => {
    this.#leaves(container);
    this.#inside.delete(container);
    this.chart.push("'" + container.id + "' emptied");
  };

  readonly runsScripts = (container: Box): void => {
    for (const script of this.#inside.get(container)?.scripts ?? []) this.chart.push(script + " ran");
  };

  readonly mounts = (root: Root): void => {
    this.chart.push("the mount of '" + root.id + "' announced");
  };

  readonly unmounts = (root: Root): void => {
    this.chart.push("the unmount of '" + root.id + "' announced");
  };

  readonly starts = (plan: Plan, owner: Owner): void => {
    this.chart.push(plan.planId + " started");
    owner.runs(() => {
      this.chart.push(plan.planId + "'s runs ended");
    });
    owner.listens(() => {
      if (this.stuck.has(plan.planId)) throw new Error("The radio is stuck.");
      this.chart.push(plan.planId + "'s listeners removed");
    });
    this.onStart.get(plan.planId)?.();
  };

  readonly started = (): void => {
    this.chart.push("the on loads ran");
  };

  readonly cuts = (_owners: readonly Owner[], returned: () => void): Asker => {
    if (this.asker === "goes on") return this.asker;
    this.#waiting.push(returned);
    this.chart.push("the release waits for the run in its step");
    return this.asker;
  };

  readonly logs = (error: string): void => {
    this.chart.push("logged: " + error);
  };

  #leaves(container: Box): void {
    for (const node of this.#inside.get(container)?.nodes ?? []) node.parentElement = null;
  }

  #isOnThePage(box: Box): boolean {
    for (let at: Box | null = box; at !== null; at = at.parentElement) if (at === this.body) return true;
    return false;
  }
}

function aBoard(hall: Hall, name: string): string {
  const noteSlot = hall.box("note-slot", null);
  const script = hall.box("", null);
  return hall.writes({ name, nodes: [noteSlot, script], plans: [itsScript(aPlan(name, ["note-slot"]), script)], scripts: ["the board's stamp"] });
}

function aNote(hall: Hall, name: string): string {
  const script = hall.box("", null);
  return hall.writes({ name, nodes: [script], plans: [itsScript(aPlan(name, []), script)], scripts: [] });
}

describe("when a slot loads (D12.4, M9.D1, M1.D1)", () => {
  test("D12.3: a slot no plan gave an owner announces the unmount of its content, then shows the content, runs its scripts, announces its mount and starts its plans, and the on loads run last", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);

    void slots.of("board-slot").load(aBoard(hall, "the board"));

    expect(hall.chart).toStrictEqual([
      "the unmount of 'board-slot' announced",
      "'board-slot' shows the board",
      "the board's stamp ran",
      "the mount of 'board-slot' announced",
      "the board started",
      "the on loads ran",
    ]);
  });

  test("it releases every owner inside its content, innermost first, then its own, each in D12.4's order, before its content is replaced", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    void slots.of("note-slot").load(aNote(hall, "the note"));
    hall.chart.splice(0);

    void slots.of("board-slot").load(aBoard(hall, "the second board"));

    expect(hall.chart).toStrictEqual([
      "the note's runs ended",
      "the unmount of 'note-slot' announced",
      "the note's listeners removed",
      "the board's runs ended",
      "the unmount of 'board-slot' announced",
      "the board's listeners removed",
      "'board-slot' shows the second board",
      "the board's stamp ran",
      "the mount of 'board-slot' announced",
      "the second board started",
      "the on loads ran",
    ]);
  });

  test("M9.X3: a plan the content holds inside another slot's container belongs to that slot, whose own unload releases it alone, and the on loads run after every plan of the load started", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const noteSlot = hall.box("note-slot", null);
    const boardScript = hall.box("", null);
    const noteScript = hall.box("", noteSlot);
    const board = hall.writes({
      name: "the board",
      nodes: [boardScript, noteSlot],
      plans: [itsScript(aPlan("the board", ["note-slot"]), boardScript), itsScript(aPlan("the note", []), noteScript)],
      scripts: [],
    });
    const slots = new Slots(hall);
    void slots.of("board-slot").load(board);
    const loaded = hall.chart.splice(0);

    void slots.of("note-slot").unload();

    expect([loaded, hall.chart]).toStrictEqual([
      [
        "the unmount of 'board-slot' announced",
        "'board-slot' shows the board",
        "the mount of 'board-slot' announced",
        "the board started",
        "the note started",
        "the on loads ran",
      ],
      ["the note's runs ended", "the unmount of 'note-slot' announced", "the note's listeners removed", "'note-slot' emptied"],
    ]);
  });

  test("X12.8: the owner a plan the server rendered in a slot finds at boot announces its unmount through the page at the slot's first load", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    const steps = hall.box("move-in-step", hall.body);
    const slots = new Slots(hall);
    hall.starts(aPlan("the resident step", []), slots.ownerAround(hall.box("", steps), new Set(["move-in-step"])));
    hall.chart.splice(0);

    void slots.of("move-in-step").load(aNote(hall, "the room step"));

    expect(hall.chart).toStrictEqual([
      "the resident step's runs ended",
      "the unmount of 'move-in-step' announced",
      "the resident step's listeners removed",
      "'move-in-step' shows the room step",
      "the mount of 'move-in-step' announced",
      "the room step started",
      "the on loads ran",
    ]);
  });

  test("M9.D2: content that holds a plan the page refuses stops the step with one error naming the slot, before anything is released or replaced", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    hall.chart.splice(0);
    const script = hall.box("", null);
    const torn = hall.writes({
      name: "the torn board",
      nodes: [script],
      plans: [{ read: { kind: "refused", error: "This plan's text is not JSON." }, script }],
      scripts: ["the torn board's stamp"],
    });

    expect(() => {
      void slots.of("board-slot").load(torn);
    }).toThrow("The content loaded into the slot 'board-slot' holds a plan this page refuses: This plan's text is not JSON.");
    expect(hall.chart).toStrictEqual([]);
  });

  test("M9.X46001: content whose plan renders an input a live plan it does not release holds stops the step with one error naming the plan's place, before anything is released or replaced", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    hall.chart.splice(0);
    hall.holding.set("the second ward form", "the ward form");
    const noteSlot = hall.box("note-slot", null);
    const script = hall.box("", noteSlot);
    const second = hall.writes({
      name: "the second ward form",
      nodes: [noteSlot],
      plans: [itsScript(aPlan("the second ward form", ["note-slot"]), script)],
      scripts: ["the second form's stamp"],
    });

    expect(() => {
      void slots.of("board-slot").load(second);
    }).toThrow("Input 'ward' is already held by plan 'the ward form' on the page; plan 'the second ward form' in slot 'note-slot' did not start.");
    expect(hall.chart).toStrictEqual([]);
  });

  test("a reply whose body reads nothing stops the step with one error naming the slot, before anything is released", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    hall.chart.splice(0);

    expect(() => {
      void slots.of("board-slot").load(null);
    }).toThrow("The slot 'board-slot' was handed no HTML to load.");
    expect(hall.chart).toStrictEqual([]);
  });

  test("M9.X5: a load or an unload of a slot whose element left with the slot around it stops its step and runs nothing", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    void slots.of("board-slot").unload();
    hall.chart.splice(0);
    const note = aNote(hall, "the note");

    expect(() => {
      void slots.of("note-slot").load(note);
    }).toThrow("No element has the id 'note-slot'.");
    expect(() => {
      void slots.of("note-slot").unload();
    }).toThrow("No element has the id 'note-slot'.");
    expect(hall.chart).toStrictEqual([]);
  });
});

describe("when the page boots (D12.9, SlotHolds.tla's Init)", () => {
  test("a slot a boot plan names that holds what the server rendered gets its own owner, so a plan in that content belongs to it and ends at the slot's unload, and a named slot not on the page is passed over", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    const notes = hall.box("notes", hall.body);
    hall.box("Ada slept through the night.", notes);
    const script = hall.box("", notes);
    const slots = new Slots(hall);

    slots.holdsWhatTheServerRendered(new Set(["notes", "drawer"]));
    hall.starts(aPlan("the notes' plan", []), slots.ownerAround(script, new Set()));
    hall.chart.splice(0);
    void slots.of("notes").unload();

    expect(hall.chart).toStrictEqual([
      "the notes' plan's runs ended",
      "the unmount of 'notes' announced",
      "the notes' plan's listeners removed",
      "'notes' emptied",
    ]);
  });
});

describe("when a slot unloads (D12.4, D12.9)", () => {
  test("it releases its owner and empties its content, starts nothing, and a slot nothing loaded into announces its unmount and empties as well", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    hall.chart.splice(0);

    void slots.of("board-slot").unload();
    void slots.of("board-slot").unload();

    expect(hall.chart).toStrictEqual([
      "the board's runs ended",
      "the unmount of 'board-slot' announced",
      "the board's listeners removed",
      "'board-slot' emptied",
      "the unmount of 'board-slot' announced",
      "'board-slot' emptied",
    ]);
  });
});

describe("when a release meets a throw (D12.4, X12.15)", () => {
  test("every owner is released past it, the content is replaced and its plans start, and then the step stops with one error naming each slot and its step", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("card-slot").load(aBoard(hall, "Ada's card"));
    void slots.of("note-slot").load(aNote(hall, "Ada's notes"));
    hall.stuck.add("Ada's card");
    hall.stuck.add("Ada's notes");
    hall.chart.splice(0);
    const bensCard = aNote(hall, "Ben's card");

    expect(() => {
      void slots.of("card-slot").load(bensCard);
    }).toThrow(
      "Releasing the slot 'card-slot' threw, and every owner was released past it: the slot 'note-slot' threw while removing its listeners (The radio is stuck.); the slot 'card-slot' threw while removing its listeners (The radio is stuck.)",
    );
    expect(hall.chart).toStrictEqual([
      "Ada's notes's runs ended",
      "the unmount of 'note-slot' announced",
      "Ada's card's runs ended",
      "the unmount of 'card-slot' announced",
      "'card-slot' shows Ben's card",
      "the mount of 'card-slot' announced",
      "Ben's card started",
      "the on loads ran",
    ]);
  });
});

describe("when a load's own steps end its placement (D12.4, Partials.tla's ACardsPlanListensOnlyUnderItsCard)", () => {
  test("M9.X63002: a load whose insertion unloads the slot, as a custom element's connected callback does, starts none of the content's plans", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    const card = aNote(hall, "the recalled card");
    hall.onInsert.set("the recalled card", () => {
      void slots.of("card-slot").unload();
    });

    void slots.of("card-slot").load(card);

    expect(hall.chart).toStrictEqual([
      "the unmount of 'card-slot' announced",
      "'card-slot' shows the recalled card",
      "the unmount of 'card-slot' announced",
      "'card-slot' emptied",
    ]);
  });

  test("M9.X63003: a load whose first plan's start unloads the slot starts none of its later plans", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    const first = hall.box("", null);
    const second = hall.box("", null);
    const card = hall.writes({
      name: "the bed card",
      nodes: [first, second],
      plans: [itsScript(aPlan("the bed card", []), first), itsScript(aPlan("the call desk", []), second)],
      scripts: [],
    });
    hall.onStart.set("the bed card", () => {
      void slots.of("card-slot").unload();
    });

    void slots.of("card-slot").load(card);

    expect(hall.chart).toStrictEqual([
      "the unmount of 'card-slot' announced",
      "'card-slot' shows the bed card",
      "the mount of 'card-slot' announced",
      "the bed card started",
      "the bed card's runs ended",
      "the unmount of 'card-slot' announced",
      "the bed card's listeners removed",
      "'card-slot' emptied",
    ]);
  });

  test("a load whose first plan's start ends the slot's owner, its release waiting on the run around the load, starts none of its later plans", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    const first = hall.box("", null);
    const second = hall.box("", null);
    const card = hall.writes({
      name: "the inner card",
      nodes: [first, second],
      plans: [itsScript(aPlan("the inner card", []), first), itsScript(aPlan("the inner desk", []), second)],
      scripts: [],
    });
    hall.onStart.set("the inner card", () => {
      hall.asker = "ends";
      void slots.of("card-slot").unload();
      hall.asker = "goes on";
    });

    void slots.of("card-slot").load(card);
    hall.returns();

    expect(hall.chart).toStrictEqual([
      "the unmount of 'card-slot' announced",
      "'card-slot' shows the inner card",
      "the mount of 'card-slot' announced",
      "the inner card started",
      "the release waits for the run in its step",
      "the inner card's runs ended",
      "the run in its step returned",
      "the unmount of 'card-slot' announced",
      "the inner card's listeners removed",
      "'card-slot' emptied",
    ]);
  });

  test("M9.X63005: a placement that goes on at once and whose replacement throws stops the step with one error naming the slot and then each owner its release threw at", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("card-slot").load(aNote(hall, "Ada's card"));
    hall.stuck.add("Ada's card");
    hall.torn.add("the torn card");
    const torn = aNote(hall, "the torn card");

    expect(() => {
      void slots.of("card-slot").load(torn);
    }).toThrow(
      "The slot 'card-slot' threw while its content was placed: The markup of the torn card is torn.; Releasing the slot 'card-slot' threw, and every owner was released past it: the slot 'card-slot' threw while removing its listeners (The radio is stuck.)",
    );
  });
});

describe("when a release meets a run of its owners in its own step (D12.4, D11.11, Lanes.tla's Dispose)", () => {
  test("their runs end at the cut, inside the step, and the release, the new content and its plans wait for the run's return", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    void slots.of("note-slot").load(aNote(hall, "the note"));
    hall.chart.splice(0);
    hall.asker = "ends";

    void slots.of("board-slot").load(aBoard(hall, "the second board"));
    hall.returns();

    expect(hall.chart).toStrictEqual([
      "the release waits for the run in its step",
      "the note's runs ended",
      "the board's runs ended",
      "the run in its step returned",
      "the unmount of 'note-slot' announced",
      "the note's listeners removed",
      "the unmount of 'board-slot' announced",
      "the board's listeners removed",
      "'board-slot' shows the second board",
      "the board's stamp ran",
      "the mount of 'board-slot' announced",
      "the second board started",
      "the on loads ran",
    ]);
  });

  test("a throw the release meets after the run returned is logged as one error, since the run that asked has ended", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("card-slot").load(aNote(hall, "the card"));
    hall.stuck.add("the card");
    hall.chart.splice(0);
    hall.asker = "ends";

    const unloaded = slots.of("card-slot").unload();
    hall.returns();
    await unloaded.placed;

    expect(hall.chart).toStrictEqual([
      "the release waits for the run in its step",
      "the card's runs ended",
      "the run in its step returned",
      "the unmount of 'card-slot' announced",
      "'card-slot' emptied",
      "logged: Releasing the slot 'card-slot' threw, and every owner was released past it: the slot 'card-slot' threw while removing its listeners (The radio is stuck.)",
    ]);
  });

  test("a slot whose element left with the slot around it while the release waited runs nothing more and logs that no element has its id", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    void slots.of("note-slot").load(aNote(hall, "the note"));
    hall.chart.splice(0);
    hall.asker = "ends";
    const loading = slots.of("note-slot").load(aNote(hall, "the second note"));
    hall.asker = "goes on";

    void slots.of("board-slot").unload();
    hall.returns();
    await loading.placed;

    expect(hall.chart).toStrictEqual([
      "the release waits for the run in its step",
      "the note's runs ended",
      "the unmount of 'note-slot' announced",
      "the note's listeners removed",
      "the board's runs ended",
      "the unmount of 'board-slot' announced",
      "the board's listeners removed",
      "'board-slot' emptied",
      "the run in its step returned",
      "logged: No element has the id 'note-slot'.",
    ]);
  });
});

describe("when a release meets a run of its owners in its step that another run's step asked for (D12.4)", () => {
  test("the asker waits, and its placement settles as placed once the run in its step returned and the slot shows its content", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("card-slot").load(aNote(hall, "the card"));
    hall.chart.splice(0);
    hall.asker = "waits";

    const unloaded = slots.of("card-slot").unload();
    const settled = unloaded.placed.then((placed) => {
      hall.chart.push("the unload settled as placed: " + String(placed));
    });
    hall.returns();
    await settled;

    expect([unloaded.asker, hall.chart]).toStrictEqual([
      "waits",
      [
        "the release waits for the run in its step",
        "the card's runs ended",
        "the run in its step returned",
        "the unmount of 'card-slot' announced",
        "the card's listeners removed",
        "'card-slot' emptied",
        "the unload settled as placed: true",
      ],
    ]);
  });

  test("X12.15: a throw the release meets stops the asker with one error naming each slot and its step, after the content is replaced, and nothing is logged", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("card-slot").load(aNote(hall, "the card"));
    hall.stuck.add("the card");
    hall.chart.splice(0);
    hall.asker = "waits";

    const unloaded = slots.of("card-slot").unload();
    hall.returns();

    await expect(unloaded.placed).rejects.toThrow(
      "Releasing the slot 'card-slot' threw, and every owner was released past it: the slot 'card-slot' threw while removing its listeners (The radio is stuck.)",
    );
    expect(hall.chart).toStrictEqual([
      "the release waits for the run in its step",
      "the card's runs ended",
      "the run in its step returned",
      "the unmount of 'card-slot' announced",
      "'card-slot' emptied",
    ]);
  });

  test("a slot whose element left with the slot around it while the release waited stops the asker with the error that no element has its id, and runs nothing more", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    void slots.of("note-slot").load(aNote(hall, "the note"));
    hall.chart.splice(0);
    hall.asker = "waits";
    const loading = slots.of("note-slot").load(aNote(hall, "the second note"));
    hall.asker = "goes on";

    void slots.of("board-slot").unload();
    hall.returns();

    await expect(loading.placed).rejects.toThrow("No element has the id 'note-slot'.");
    expect(hall.chart).toStrictEqual([
      "the release waits for the run in its step",
      "the note's runs ended",
      "the unmount of 'note-slot' announced",
      "the note's listeners removed",
      "the board's runs ended",
      "the unmount of 'board-slot' announced",
      "the board's listeners removed",
      "'board-slot' emptied",
      "the run in its step returned",
    ]);
  });
});

describe("when the placement throws after the run in its step returned (D12.4)", () => {
  test("the asker that waits is stopped with one error naming the slot, and one whose run ended logs it, so neither waits on a placement that never comes", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    hall.box("note-slot", hall.body);
    const slots = new Slots(hall);
    hall.torn.add("the torn card");
    hall.torn.add("the torn note");
    hall.asker = "waits";
    const waited = slots.of("card-slot").load(aNote(hall, "the torn card"));
    hall.asker = "ends";
    const ended = slots.of("note-slot").load(aNote(hall, "the torn note"));

    hall.returns();

    await expect(waited.placed).rejects.toThrow("The slot 'card-slot' threw while its content was placed: The markup of the torn card is torn.");
    expect([await ended.placed, hall.chart]).toStrictEqual([
      false,
      [
        "the release waits for the run in its step",
        "the release waits for the run in its step",
        "the run in its step returned",
        "the unmount of 'card-slot' announced",
        "the unmount of 'note-slot' announced",
        "logged: The slot 'note-slot' threw while its content was placed: The markup of the torn note is torn.",
      ],
    ]);
  });
});

describe("when a slot's load or unload is traced (D20.4, Tracing.tla's SlotCall)", () => {
  test("a load settles as placed in the step that shows its content, and an unload in the step that empties it", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);

    const loaded = slots.of("card-slot").load(aNote(hall, "the card"));
    const unloaded = slots.of("card-slot").unload();

    expect([loaded.asker, unloaded.asker, await Promise.all([loaded.placed, unloaded.placed])]).toStrictEqual(["goes on", "goes on", [true, true]]);
  });

  test("a load that waits for the run in its step settles as placed only once the run returned and the slot shows its content", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("card-slot", hall.body);
    const slots = new Slots(hall);
    hall.asker = "ends";

    const settled = slots.of("card-slot").load(aNote(hall, "the card")).placed.then((placed) => {
      hall.chart.push("the load settled as placed: " + String(placed));
    });
    await Promise.resolve();
    hall.returns();
    await settled;

    expect(hall.chart).toStrictEqual([
      "the release waits for the run in its step",
      "the run in its step returned",
      "the unmount of 'card-slot' announced",
      "'card-slot' shows the card",
      "the mount of 'card-slot' announced",
      "the card started",
      "the on loads ran",
      "the load settled as placed: true",
    ]);
  });

  test("a load whose slot's element left with the slot around it while the release waited settles as not placed", async () => {
    const { Slots } = await theSlots();
    const hall = new Hall();
    hall.box("board-slot", hall.body);
    const slots = new Slots(hall);
    void slots.of("board-slot").load(aBoard(hall, "the board"));
    void slots.of("note-slot").load(aNote(hall, "the note"));
    hall.chart.splice(0);
    hall.asker = "ends";
    const settled = slots.of("note-slot").load(aNote(hall, "the second note")).placed.then((placed) => {
      hall.chart.push("the load settled as placed: " + String(placed));
    });
    hall.asker = "goes on";

    void slots.of("board-slot").unload();
    hall.returns();
    await settled;

    expect(hall.chart).toStrictEqual([
      "the release waits for the run in its step",
      "the note's runs ended",
      "the unmount of 'note-slot' announced",
      "the note's listeners removed",
      "the board's runs ended",
      "the unmount of 'board-slot' announced",
      "the board's listeners removed",
      "'board-slot' emptied",
      "the run in its step returned",
      "logged: No element has the id 'note-slot'.",
      "the load settled as placed: false",
    ]);
  });
});
