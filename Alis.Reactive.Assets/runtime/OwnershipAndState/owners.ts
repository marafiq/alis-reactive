import { Holdings, type Owner, type ReleaseStep } from "./owner";
import { heldSlots, holdSlots } from "./slot-holds";

export interface Placed {
  readonly id: string;
  readonly parentElement: Placed | null;
}

export interface Thrown {
  readonly slot: string;
  readonly step: ReleaseStep;
  readonly error: unknown;
}

export type AnnouncesUnmount = (root: Placed) => void;

interface LiveSlot {
  readonly container: Placed;
  readonly owner: Holdings;
}

interface Served {
  readonly script: Placed;
  readonly owner: Holdings;
}

interface Leaving {
  readonly slot: LiveSlot;
  readonly owners: readonly Holdings[];
}

const liveSlots = new Map<string, LiveSlot>();

const served: Served[] = [];

const closed = new WeakSet<Owner>();

export function slotOwner(container: Placed, announcesUnmount: AnnouncesUnmount): Owner {
  const live = liveSlots.get(container.id);
  if (live !== undefined) return live.owner;
  const owner = new Holdings();
  liveSlots.set(container.id, { container, owner });
  holdSlots([container.id], owner);
  owner.mounts(() => {
    announcesUnmount(container);
  });
  return owner;
}

export function ownsTheSlot(container: Placed, owner: Owner): boolean {
  return liveSlots.get(container.id)?.owner === owner;
}

export function ownerAround(placed: Placed, named: ReadonlySet<string>, announcesUnmount: AnnouncesUnmount): Owner {
  const held = heldSlots();
  const innermost = elementsAround(placed).find((around) => named.has(around.id) || held.has(around.id));
  if (innermost !== undefined) return slotOwner(innermost, announcesUnmount);
  const owner = new Holdings();
  served.push({ script: placed, owner });
  return owner;
}

export function placeOf(owner: Owner): string {
  const slot = [...liveSlots.values()].find((live) => live.owner === owner) ?? servedIn(owner);
  return slot === undefined ? "on the page" : "in slot '" + slot.container.id + "'";
}

export function ownersEndedBy(container: Placed): Owner[] {
  return leavingWith(container).flatMap((leaving) => leaving.owners);
}

export function isLive(owner: Owner): boolean {
  return !closed.has(owner);
}

export function closeWith(container: Placed): Owner[] {
  return closes(leavingWith(container)).flatMap((leaving) => leaving.owners);
}

export function endRunsWith(container: Placed): Thrown[] {
  return closes(leavingWith(container)).flatMap(({ slot, owners }) =>
    owners.flatMap((owner) => owner.endsRuns()).map((thrown) => ({ slot: slot.container.id, ...thrown })));
}

export function releaseSlot(container: Placed): Thrown[] {
  const leaving = closes(leavingWith(container));
  for (const { slot, owners } of leaving) {
    liveSlots.delete(slot.container.id);
    for (const owner of owners) leavesThePage(owner);
  }
  return leaving.flatMap(({ slot, owners }) => Holdings.releaseTogether(owners).map((thrown) => ({ slot: slot.container.id, ...thrown })));
}

function closes(leaving: Leaving[]): Leaving[] {
  for (const { owners } of leaving) for (const owner of owners) closed.add(owner);
  return leaving;
}

function leavingWith(container: Placed): Leaving[] {
  return [...insideInnermostFirst(container), ...liveAt(container)].map((slot) => ({ slot, owners: [slot.owner, ...servedBy(slot)] }));
}

function servedBy(slot: LiveSlot): Holdings[] {
  return served.filter((plan) => innermostLiveAround(plan.script) === slot).map((plan) => plan.owner);
}

function servedIn(owner: Owner): LiveSlot | undefined {
  const plan = served.find((one) => one.owner === owner);
  return plan === undefined ? undefined : innermostLiveAround(plan.script);
}

function leavesThePage(owner: Holdings): void {
  const at = served.findIndex((plan) => plan.owner === owner);
  if (at >= 0) served.splice(at, 1);
}

function innermostLiveAround(placed: Placed): LiveSlot | undefined {
  for (const around of elementsAround(placed)) {
    const live = liveSlots.get(around.id);
    if (live?.container === around) return live;
  }
  return undefined;
}

function insideInnermostFirst(container: Placed): LiveSlot[] {
  return [...liveSlots.values()]
    .map((slot) => ({ slot, around: elementsAround(slot.container) }))
    .filter(({ around }) => around.includes(container))
    .sort((one, other) => other.around.length - one.around.length)
    .map(({ slot }) => slot);
}

function liveAt(container: Placed): LiveSlot[] {
  const live = liveSlots.get(container.id);
  return live === undefined ? [] : [live];
}

function elementsAround(placed: Placed): Placed[] {
  const around: Placed[] = [];
  for (let element = placed.parentElement; element !== null; element = element.parentElement) around.push(element);
  return around;
}
