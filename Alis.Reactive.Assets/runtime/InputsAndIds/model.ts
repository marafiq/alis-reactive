import type { Owner } from "../OwnershipAndState/index";
import {
  assertNever, type BinderMessage, type CheckedBody as CheckedForm, type Container, type ContainerCapture, type Expression, type FieldPrefix, type InputBinding, type InputCapture, type InputEntry, type InputSent,
  type ItemWhenNothing, type ModelPluginData, type PathStep, type PlanDocument, type SentInput, type SentInputs, type ValueRead, type WhenBlank,
} from "../Schema/index";
import { converted, heldOrNull, isBlank, ordinalUpper, Stop, value } from "../ValuesAndSources/index";

type ReadValue = (expression: Expression) => unknown;
type Inside = (containerId: string) => ((inputId: string) => boolean) | null;
type HiddenOf = (containerId: string) => readonly HiddenInput[] | null;

export interface HiddenInput {
  readonly name: string;
  readonly value: string;
}

export interface ContainerBody {
  readonly members: object;
  readonly hidden: readonly HiddenInput[];
}

export interface CheckedEntry {
  readonly path: readonly PathStep[];
  readonly value: ValueRead;
}

export interface CheckedBody {
  readonly body: object;
  readonly inputs: readonly SentInput[];
}

interface Contribution {
  readonly plan: PlanDocument;
  readonly owner: Owner;
  readonly place: string;
  readonly data: ModelPluginData;
  readonly read: ReadValue;
}

interface Input {
  readonly binding: InputBinding;
  readonly sent: InputSent;
  readonly contribution: Contribution;
}

interface Bound {
  readonly value: unknown;
  readonly blank: boolean;
  readonly refused: string | null;
}

export interface LiveCheck {
  readonly plan: PlanDocument;
  readonly registration: string;
  readonly body: CheckedForm;
  readonly inputs: readonly SentInput[];
}

export interface Arrival {
  readonly plan: PlanDocument;
  readonly place: string;
}

export interface CapturedContainer {
  readonly kind: "captured";
  readonly id: string;
  readonly body: object;
  readonly inputs: readonly SentInput[];
}

export class PageInputs {
  readonly #inside: Inside;
  readonly #hiddenOf: HiddenOf;
  readonly #inputs = new Map<string, Input>();
  readonly #containers = new Map<string, Map<Contribution, Container>>();
  readonly #refused = new Map<string, string | null>();
  readonly #typed = new WeakMap<SentInput, { readonly text: string | null }>();
  #held: { readonly id: string; readonly model: string; readonly capture: CapturedContainer } | null = null;

  constructor(inside: Inside, hiddenOf: HiddenOf) {
    this.#inside = inside;
    this.#hiddenOf = hiddenOf;
  }

  admits(arriving: readonly Arrival[], leaving: readonly Owner[]): void {
    const before = new Map<string, Arrival>();
    for (const arrival of arriving) {
      for (const model of modelsOf(arrival.plan)) {
        for (const id of Object.keys(model.inputs)) {
          const first = this.#inputs.get(id);
          if (first !== undefined && !leaving.includes(first.contribution.owner)) throw new Stop(heldAlready(id, first.contribution, arrival));
          const earlier = before.get(id);
          if (earlier !== undefined && earlier.plan !== arrival.plan) throw new Stop(heldTogether(id, earlier, arrival));
          before.set(id, earlier ?? arrival);
        }
      }
    }
  }

  join(plan: PlanDocument, owner: Owner, place: string, read: ReadValue): void {
    this.admits([{ plan, place }], []);
    for (const model of modelsOf(plan)) {
      const contribution: Contribution = { plan, owner, place, data: model, read };
      for (const [id, binding] of Object.entries(model.inputs)) this.#inputs.set(id, { binding, sent: read(binding.sent) as InputSent, contribution });
      for (const [id, container] of Object.entries(model.containers)) {
        let renderings = this.#containers.get(id);
        if (renderings === undefined) {
          renderings = new Map();
          this.#containers.set(id, renderings);
        }
        renderings.set(contribution, container);
      }
      owner.registers(() => { this.#drop(contribution); });
    }
  }

  sent(containerId: string, modelKey: string): object {
    return this.captured(containerId, modelKey).body;
  }

  captured(containerId: string, modelKey: string): CapturedContainer {
    const held = this.#held;
    if (held !== null && held.id === containerId && held.model === modelKey) return held.capture;
    const inside = this.#inside(containerId);
    if (inside === null) throw new Stop("No element has the id '" + containerId + "'.");
    const prefix = this.#prefixOf(containerId, modelKey);
    const inputs = [...this.#inputs].filter(([id]) => inside(id));
    const names = new Map<string, string>();
    for (const [id, input] of inputs) {
      if (!opens(prefix, input.binding)) {
        throw new Stop("Input '" + id + "' binds '" + input.binding.name + "' inside container '" + containerId + "', whose field prefix '" + prefix.name +
          "' does not open it.");
      }
      const first = names.get(input.binding.name);
      if (first !== undefined) throw new Stop("Inputs '" + first + "' and '" + id + "' both bind '" + input.binding.name + "' inside container '" + containerId + "'.");
      names.set(input.binding.name, id);
    }
    const read = inputs.map(([id, input]) => ({ input, sent: sentInput(id, input, prefix) }));
    const [first] = read;
    const body = first !== undefined && typeof first.sent.path[0] === "number" ? [] : {};
    const leftUnlessAlone: SentInput[] = [];
    const written: SentInput[] = [];
    for (const { input, sent } of read) {
      const bound = this.#bound(sent.entry.id, input);
      this.#typed.set(sent, { text: bound.refused });
      const whenBlank = bound.blank ? whenBlankOf(input.sent) : "send";
      if (whenBlank === "leaveUnlessAlone") leftUnlessAlone.push(sent);
      if (whenBlank !== "send") continue;
      refuseAnItemThatReadsNothing(input, bound.value);
      write(body, sent.path, bound.value);
      written.push(sent);
    }
    for (const sent of leftUnlessAlone) refuseAnItemLeftWithNoField(body, sent, containerId);
    for (const sent of written) refuseAPositionPastAHole(body, sent, containerId);
    return { kind: "captured", id: containerId, body, inputs: read.map(({ sent }) => sent) };
  }

  liveChecksOf(inputId: string): readonly LiveCheck[] {
    return [...this.#containers].flatMap(([containerId, renderings]) => {
      const inside = this.#inside(containerId);
      if (inside === null) return [];
      if (!inside(inputId)) return [];
      return [...renderings].flatMap(([contribution, container]) => {
        if (container.live.length === 0) return [];
        const capture = this.captured(containerId, container.model);
        this.#held = { id: containerId, model: container.model, capture };
        try {
          return container.live.map(live => ({ plan: contribution.plan, registration: live.validator + ":" + live.ruleSet, body: contribution.read(live.body) as CheckedForm, inputs: capture.inputs }));
        } finally {
          this.#held = null;
        }
      });
    });
  }

  entries(): readonly InputEntry[] {
    return [...this.#inputs].map(([id, input]) => ({ id, binding: input.binding }));
  }

  sends(containerId: string, modelKey: string): ContainerCapture {
    const hidden = this.#hiddenOf(containerId);
    if (hidden === null) return { kind: "missing", id: containerId };
    const captured = this.captured(containerId, modelKey);
    const framework = new Set(captured.inputs.map(input => ordinalUpper(input.entry.binding.name)));
    const body: ContainerBody = { members: captured.body, hidden: hidden.filter(input => !framework.has(ordinalUpper(input.name))) };
    return { ...captured, body };
  }

  input(inputId: string, name: string, path: readonly PathStep[], binderMessage: BinderMessage): InputCapture {
    const input = this.#inputs.get(inputId);
    if (input === undefined) return { kind: "missing", id: inputId, name };
    return { kind: "captured", input: { name, path, entry: { id: inputId, binding: input.binding }, sent: input.sent, binderMessage } };
  }

  valueOf(inputId: string): unknown {
    const input = this.#inputs.get(inputId);
    return input === undefined ? undefined : this.#bound(inputId, input).value;
  }

  checked(inputs: SentInputs, sentValue: unknown, entries: readonly CheckedEntry[]): CheckedBody | null {
    const individual: SentInput[] = [];
    for (const capture of inputs.individual) {
      switch (capture.kind) {
        case "missing":
          return null;
        case "captured":
          individual.push(capture.input);
          break;
        case "leftOut":
          break;
        default:
          assertNever(capture);
      }
    }
    const body = typeof sentValue === "object" && sentValue !== null ? structuredClone(sentValue) : {};
    for (const entry of entries) if (entry.value.kind === "held") write(body, entry.path, entry.value.value);
    const container = inputs.container;
    switch (container.kind) {
      case "none":
        return { body, inputs: individual };
      case "missing":
        return null;
      case "captured": {
        const members = (container.body as ContainerBody).members;
        for (const input of container.inputs) if (holds(members, input.path)) write(body, input.path, readAt(members, input.path));
        return { body, inputs: [...container.inputs, ...individual] };
      }
      default:
        return assertNever(container);
    }
  }

  holds(entry: InputEntry): boolean {
    return this.#inputs.get(entry.id)?.binding === entry.binding;
  }

  summaryOf(containerId: string): string {
    const renderings = this.#containers.get(containerId);
    const [rendering] = renderings === undefined ? [] : renderings.values();
    if (rendering === undefined) throw new Stop("No live plan renders container '" + containerId + "', whose summary shows the request's failures.");
    return rendering.summary;
  }

  typedText(sent: SentInput): string | null {
    const typed = this.#typed.get(sent);
    const refused = typed === undefined ? this.#refused.get(sent.entry.id) : typed.text;
    if (refused === undefined || this.#inputs.get(sent.entry.id)?.binding !== sent.entry.binding) {
      throw new Stop("Input '" + sent.entry.id + "' left the page before its check read it.");
    }
    return refused;
  }

  #bound(inputId: string, input: Input): Bound {
    const bound = boundOf(input);
    this.#refused.set(inputId, bound.refused);
    return bound;
  }

  #prefixOf(containerId: string, modelKey: string): FieldPrefix {
    const renderings = this.#containers.get(containerId);
    if (renderings === undefined) throw new Stop("No live plan renders container '" + containerId + "' for model '" + modelKey + "'.");
    const rendered = [...renderings.values()];
    const own = rendered.filter(container => container.model === modelKey);
    const [first] = own;
    if (first === undefined) {
      throw new Stop("Container '" + containerId + "' is rendered for model '" + [...new Set(rendered.map(container => container.model))].join("', '") + "', not '" +
        modelKey + "'.");
    }
    const other = own.find(container => container.prefix.name !== first.prefix.name);
    if (other !== undefined) {
      throw new Stop("Container '" + containerId + "' is rendered under the field prefixes '" + first.prefix.name + "' and '" + other.prefix.name + "'.");
    }
    return first.prefix;
  }

  #drop(contribution: Contribution): void {
    for (const id of Object.keys(contribution.data.inputs)) {
      this.#inputs.delete(id);
      this.#refused.delete(id);
    }
    for (const id of Object.keys(contribution.data.containers)) {
      const renderings = this.#containers.get(id);
      renderings?.delete(contribution);
      if (renderings?.size === 0) this.#containers.delete(id);
    }
  }
}

function heldAlready(id: string, holder: Arrival, arrival: Arrival): string {
  return "Input '" + id + "' is already held by plan '" + holder.plan.planId + "' " + holder.place + "; plan '" + arrival.plan.planId + "' " + arrival.place + " did not start.";
}

function heldTogether(id: string, earlier: Arrival, arrival: Arrival): string {
  return "Input '" + id + "' is held by plan '" + earlier.plan.planId + "' " + earlier.place + " and by plan '" + arrival.plan.planId + "' " + arrival.place +
    ", which arrive together; neither plan started.";
}

function modelsOf(plan: PlanDocument): ModelPluginData[] {
  return Object.values(plan.objects).flatMap(locator =>
    locator.kind === "plugin" && locator.name === "alis.model" && locator.data.kind === "model" ? [locator.data] : []);
}

function sentInput(id: string, input: Input, prefix: FieldPrefix): SentInput {
  const rest = input.binding.name.slice(prefix.name.length);
  const name = rest.startsWith(".") ? rest.slice(1) : rest;
  return { name, path: input.binding.path.slice(prefix.path.length), entry: { id, binding: input.binding }, sent: input.sent, binderMessage: input.binding.binderMessage };
}

function opens(prefix: FieldPrefix, binding: InputBinding): boolean {
  if (prefix.path.length === 0) return true;
  return binding.path.length > prefix.path.length && prefix.path.every((step, at) => step === binding.path[at]) && binding.name.startsWith(prefix.name);
}

function boundOf(input: Input): Bound {
  const { converted: as } = input.binding;
  const { culture, timeZone } = input.contribution.plan;
  const typed = input.contribution.read(as.expr);
  const read = heldOrNull(converted(value(typed), as.shape, culture, timeZone));
  return heldAs(input, read, typeof typed === "string" && read === null && !isBlank(typed) ? typed : null);
}

function heldAs(input: Input, converted: unknown, refused: string | null): Bound {
  return converted === null ? { value: input.contribution.read(input.binding.blank), blank: true, refused } : { value: converted, blank: false, refused };
}

function whenBlankOf(sent: InputSent): WhenBlank {
  switch (sent.kind) {
    case "field":
    case "enum":
      return sent.whenBlank;
    case "files":
      return "send";
    default:
      return assertNever(sent);
  }
}

function refuseAnItemLeftWithNoField(body: object, input: SentInput, containerId: string): void {
  if (holds(body, itemOf(input.path))) return;
  throw new Stop("Input '" + input.entry.binding.name + "' is left out while it holds its blank, and no other input of container '" + containerId +
    "' writes a field of its item, so the endpoint's list would end before it on both hosts.");
}

function refuseAPositionPastAHole(body: object, input: SentInput, containerId: string): void {
  let holder: unknown = body;
  for (const step of input.path) {
    if (typeof step === "number" && Array.isArray(holder)) {
      for (let position = 0; position < step; position += 1) {
        if (Object.hasOwn(holder, position)) continue;
        throw new Stop("Input '" + input.entry.binding.name + "' writes position " + String(step) + " of a list inside container '" + containerId +
          "', and no input inside it writes position " + String(position) + ", so the endpoint's list would end before it on both hosts.");
      }
    }
    holder = typeof holder === "object" && holder !== null ? Reflect.get(holder, step) : undefined;
  }
}

function itemOf(path: readonly PathStep[]): readonly PathStep[] {
  let end = path.length;
  while (end > 0 && typeof path[end - 1] !== "number") end -= 1;
  return path.slice(0, end);
}

function holds(holder: unknown, path: readonly PathStep[]): boolean {
  const [step, ...past] = path;
  if (step === undefined) return true;
  if (typeof holder !== "object" || holder === null || !Object.hasOwn(holder, step)) return false;
  return holds(Reflect.get(holder, step), past);
}

function itemWhenNothingOf(sent: InputSent): ItemWhenNothing | null {
  switch (sent.kind) {
    case "field":
    case "enum":
      return sent.form.kind === "list" ? sent.form.itemWhenNothing : null;
    case "files":
      return null;
    default:
      return assertNever(sent);
  }
}

function refuseAnItemThatReadsNothing(input: Input, value: unknown): void {
  if (itemWhenNothingOf(input.sent) !== "stop" || !Array.isArray(value)) return;
  const readsNothing = (value as readonly unknown[]).some(item => item === undefined || item === null);
  if (readsNothing) throw new Stop("The request's member '" + input.binding.name + "' must hold a list whose items all hold values.");
}

function write(holder: object, path: readonly PathStep[], value: unknown): void {
  const [step, ...past] = path;
  if (step === undefined) return;
  if (past.length === 0) {
    Object.defineProperty(holder, step, { value, enumerable: true, writable: true, configurable: true });
    return;
  }
  const held: unknown = Object.hasOwn(holder, step) ? Reflect.get(holder, step) : undefined;
  const child = typeof held === "object" && held !== null ? held : typeof past[0] === "number" ? [] : {};
  Object.defineProperty(holder, step, { value: child, enumerable: true, writable: true, configurable: true });
  write(child, past, value);
}

function readAt(holder: unknown, path: readonly PathStep[]): unknown {
  const [step, ...past] = path;
  if (step === undefined) return holder;
  return typeof holder === "object" && holder !== null ? readAt(Reflect.get(holder, step), past) : undefined;
}
