import path from "node:path";
import type { Locator, Page } from "playwright-core";
import { named, type CsType } from "./ir.ts";
import { identifier } from "./names.ts";
import type { Refused } from "./report.ts";

type Box = NonNullable<Awaited<ReturnType<Locator["boundingBox"]>>>;

export interface Probe {
  readonly seen: (event: string) => Promise<unknown>;
  readonly call: (method: string, ...values: readonly unknown[]) => Promise<void>;
  readonly box: (locator: Locator) => Promise<Box>;
}

export type Gesture = (page: Page, probe: Probe) => Promise<unknown>;

export interface OwnPage {
  readonly options?: Readonly<Record<string, unknown>>;
  readonly inject?: readonly string[];
  readonly act: Gesture;
}

export interface Literal {
  readonly from: string;
  readonly values: Readonly<Record<string, string>>;
}

export interface InPlace {
  readonly event: string;
  readonly reason: string;
}

export interface Resources {
  readonly url: string;
  readonly folder: string;
}

export interface Source {
  readonly root: { readonly module: string; readonly name: string; readonly global: string };
  readonly id: string;
  readonly options: Readonly<Record<string, unknown>>;
  readonly inject?: readonly string[];
}

export interface SliceFacts {
  readonly root: { readonly module: string; readonly name: string; readonly global: string };
  readonly summary: string;
  readonly generic: "TValue" | null;
  readonly input?: { readonly value: string; readonly committedBy: string };
  readonly html: string;
  readonly options: Readonly<Record<string, unknown>>;
  readonly inject?: readonly string[];
  readonly gestures: Readonly<Record<string, Gesture | OwnPage>>;
  readonly unraisable?: Readonly<Record<string, string>>;
  readonly unheard?: Readonly<Record<string, string>>;
  readonly hand?: Readonly<Record<string, string>>;
  readonly inPlaceOf?: Readonly<Record<string, InPlace>>;
  readonly takesNull?: readonly string[];
  readonly valueTyped?: readonly string[];
  readonly arguments?: Readonly<Record<string, string>>;
  readonly returns?: Readonly<Record<string, string>>;
  readonly fixed?: Readonly<Record<string, string>>;
  readonly literals?: Readonly<Record<string, Literal>>;
  readonly files?: readonly string[];
  readonly handPart?: string;
  readonly animated?: boolean;
  readonly speech?: string;
  readonly resources?: Resources;
  readonly source?: Source;
}

export type SliceConfig = SliceFacts & { readonly slice: string; readonly argumentTypes: ReadonlyMap<string, CsType> };

export interface GenerateConfig {
  readonly slice: string;
  readonly root: { readonly module: string; readonly name: string };
  readonly summary: string;
  readonly generic: "TValue" | null;
  readonly input?: { readonly value: string; readonly committedBy: string } | null;
  readonly valueTyped?: readonly string[];
  readonly unheard?: Readonly<Record<string, string>>;
  readonly hand?: Readonly<Record<string, string>>;
  readonly inPlaceOf?: Readonly<Record<string, InPlace>>;
  readonly argumentTypes?: ReadonlyMap<string, CsType>;
  readonly returns?: Readonly<Record<string, string>>;
  readonly fixed?: Readonly<Record<string, string>>;
  readonly literals?: Readonly<Record<string, Literal>>;
  readonly files?: readonly string[];
  readonly handPart?: string;
}

export interface Slice {
  readonly kind: "slice";
  readonly name: string;
  readonly folder: string;
  readonly facts: SliceFacts;
  readonly config: SliceConfig;
}

const keys: { readonly [Key in keyof SliceFacts]-?: true } = {
  root: true,
  summary: true,
  generic: true,
  input: true,
  html: true,
  options: true,
  inject: true,
  gestures: true,
  unraisable: true,
  unheard: true,
  hand: true,
  inPlaceOf: true,
  takesNull: true,
  valueTyped: true,
  arguments: true,
  returns: true,
  fixed: true,
  literals: true,
  files: true,
  handPart: true,
  animated: true,
  speech: true,
  resources: true,
  source: true,
};

const factKeys: readonly string[] = Object.keys(keys);

export const scriptEnding = ".onboard.ts";

export const heldUpload = "http://probe.test/held";

const nameCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

function typeAt(text: string, start: number): { readonly type: CsType; readonly end: number } | null {
  let end = start;
  while (end < text.length && nameCharacters.includes(text.charAt(end))) end += 1;
  const name = text.slice(start, end);
  if (!identifier(name)) return null;
  const args: CsType[] = [];
  if (text.charAt(end) === "<") {
    let next = end + 1;
    let closed = false;
    while (!closed) {
      const arg = typeAt(text, next);
      if (arg === null) return null;
      args.push(arg.type);
      const after = text.charAt(arg.end);
      if (after === ">") closed = true;
      else if (after !== ",") return null;
      next = after === "," && text.charAt(arg.end + 1) === " " ? arg.end + 2 : arg.end + 1;
    }
    end = next;
  }
  const nullable = text.charAt(end) === "?";
  return { type: named(name, args, nullable), end: nullable ? end + 1 : end };
}

export function sliceOf(script: string, facts: SliceFacts): Slice | Refused {
  const folder = path.dirname(script);
  const name = path.basename(script, scriptEnding);
  const unknown = Object.keys(facts).filter((key) => !factKeys.includes(key));
  if (unknown.length > 0) return { kind: "refused", slice: name, reason: "its script holds " + unknown.join(", ") + ", no key of SliceFacts" };
  if (path.basename(script) !== name + scriptEnding) return { kind: "refused", slice: name, reason: "its script's name does not end in " + scriptEnding };
  if (path.basename(folder) !== name) return { kind: "refused", slice: name, reason: "its script stands in the folder " + path.basename(folder) };
  if (name !== "Fusion" + facts.root.name) return { kind: "refused", slice: name, reason: "its script states the root " + facts.root.name + ", so its name is Fusion" + facts.root.name };
  const argumentTypes = new Map<string, CsType>();
  for (const [key, text] of Object.entries(facts.arguments ?? {})) {
    const read = typeAt(text, 0);
    if (read?.end !== text.length) return { kind: "refused", slice: name, reason: "its script's arguments map " + key + " to " + text + ", which is no C# type" };
    argumentTypes.set(key, read.type);
  }
  return { kind: "slice", name, folder, facts, config: { ...facts, slice: name, argumentTypes } };
}
