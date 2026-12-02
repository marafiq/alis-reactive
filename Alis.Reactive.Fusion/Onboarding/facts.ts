import path from "node:path";
import type { Locator, Page } from "playwright-core";
import type { Refused } from "./report.ts";

export type Box = NonNullable<Awaited<ReturnType<Locator["boundingBox"]>>>;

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
  readonly takesNull?: readonly string[];
  readonly valueTyped?: readonly string[];
  readonly arguments?: Readonly<Record<string, string>>;
  readonly returns?: Readonly<Record<string, string>>;
  readonly fixed?: Readonly<Record<string, string>>;
  readonly literals?: Readonly<Record<string, Literal>>;
}

export type SliceConfig = SliceFacts & { readonly slice: string };

export interface Slice {
  readonly kind: "slice";
  readonly name: string;
  readonly folder: string;
  readonly facts: SliceFacts;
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
  takesNull: true,
  valueTyped: true,
  arguments: true,
  returns: true,
  fixed: true,
  literals: true,
};

export const factKeys: readonly string[] = Object.keys(keys);

export const scriptEnding = ".onboard.ts";

export function sliceOf(script: string, facts: SliceFacts): Slice | Refused {
  const folder = path.dirname(script);
  const name = path.basename(script, scriptEnding);
  const unknown = Object.keys(facts).filter((key) => !factKeys.includes(key));
  if (unknown.length > 0) return { kind: "refused", slice: name, reason: "its script holds " + unknown.join(", ") + ", no key of SliceFacts" };
  if (path.basename(script) !== name + scriptEnding) return { kind: "refused", slice: name, reason: "its script's name does not end in " + scriptEnding };
  if (path.basename(folder) !== name) return { kind: "refused", slice: name, reason: "its script stands in the folder " + path.basename(folder) };
  if (name !== "Fusion" + facts.root.name) return { kind: "refused", slice: name, reason: "its script states the root " + facts.root.name + ", so its name is Fusion" + facts.root.name };
  return { kind: "slice", name, folder, facts };
}
