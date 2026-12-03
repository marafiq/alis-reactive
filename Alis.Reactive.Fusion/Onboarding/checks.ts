import type { Page } from "playwright-core";
import type { Literal, SliceConfig } from "./facts.ts";
import { CONSTRUCT } from "./ej2.ts";
import { generate } from "./generate.ts";
import type { SliceModel } from "./ir.ts";
import { holdsOf, membersOf, parametersOf, signaturesOf, typeId, type ContractTable, type TableHold } from "./table.ts";

interface FluentCheck {
  readonly global: string;
  readonly samples: readonly unknown[];
  readonly method: readonly string[];
}

function sample(holds: readonly TableHold[]): unknown {
  if (holds.some((hold) => hold.text === "number")) return 1;
  if (holds.some((hold) => hold.text === "string")) return "a";
  if (holds.some((hold) => hold.text === "boolean")) return true;
  return undefined;
}

export function fluentChecks(model: ContractTable, config: SliceConfig): readonly FluentCheck[] {
  const reached = new Set(generate(model, { ...config, input: null }).classes.map((entry) => entry.module + "|" + entry.mirror));
  return Object.entries(CONSTRUCT)
    .filter(([key]) => reached.has(key))
    .flatMap(([key, entry]) => {
      const [module = "", name = ""] = key.split("|");
      const id = typeId(model, module, name);
      return membersOf(model, id)
        .filter((member) => member.kind === "method")
        .flatMap((member) => {
          const signature = signaturesOf(model, member.id).find((candidate) => holdsOf(model, candidate.id, "returns").some((hold) => hold.ref === id));
          if (signature === undefined) return [];
          const samples = entry.samples[member.name] ?? parametersOf(model, signature.id).filter((parameter) => !parameter.optional).map((parameter) => sample(holdsOf(model, parameter.id, "value")));
          return samples.includes(undefined) ? [] : [{ global: entry.global, samples, method: [module, name, member.name] }];
        });
    });
}

const scalars: readonly string[] = ["string", "int", "double", "bool"];

export function scalarCalls(result: SliceModel): readonly string[] {
  return [...new Set(result.root.doors.flatMap((door) => (door.kind === "MethodResult" && door.parameters.length === 0 && door.type.kind === "named" && scalars.includes(door.type.name) ? [door.js] : [])))];
}

export async function answeredNulls(page: Page, methods: readonly string[]): Promise<readonly string[]> {
  return page.evaluate(
    (names) =>
      names.filter((name) => {
        const instance = window.probeInstance;
        if (instance === undefined) throw new Error("the probe page holds no component");
        try {
          const answer: unknown = (instance[name] as () => unknown).call(instance);
          return answer === null || answer === undefined;
        } catch {
          return false;
        }
      }),
    methods,
  );
}

export function returnedMembers(model: ContractTable, config: SliceConfig): ReadonlyMap<string, readonly string[]> {
  return new Map(Object.entries(config.returns ?? {}).map(([method, name]) => [method, membersOf(model, typeId(model, config.root.module, name)).map((member) => member.name)]));
}

export async function takenNulls(page: Page, names: readonly string[]): Promise<readonly string[]> {
  return page.evaluate(
    (members) =>
      members.filter((name) => {
        const instance = window.probeInstance;
        if (instance === undefined) throw new Error("the probe page holds no component");
        instance[name] = null;
        (instance as { readonly dataBind: () => void }).dataBind();
        return instance[name] === null;
      }),
    names,
  );
}

export async function misstatedLiterals(page: Page, literals: Readonly<Record<string, Literal>>): Promise<readonly string[]> {
  return page.evaluate(
    (stated) =>
      Object.entries(stated).flatMap(([at, entry]) => {
        const table = entry.from.split(".").reduce((scope: unknown, part) => (scope as Record<string, unknown>)[part], (window as unknown as { readonly ej: unknown }).ej) as object;
        return Object.values(entry.values)
          .filter((value) => !(value in table))
          .map((value) => at + ": " + value + " is not a key of ej." + entry.from);
      }),
    literals,
  );
}

export async function fluentAnswers(page: Page, checks: readonly FluentCheck[]): Promise<readonly (readonly string[])[]> {
  return page.evaluate(
    (list) =>
      list.map((check) => {
        const Type = check.global.split(".").reduce((scope: unknown, part) => (scope as Record<string, unknown>)[part], (window as unknown as { readonly ej: unknown }).ej) as new () => Record<string, unknown>;
        const receiver = new Type();
        try {
          const method = receiver[check.method[2] ?? ""] as (...samples: unknown[]) => unknown;
          return [...check.method, String(method.apply(receiver, [...check.samples]) === receiver)];
        } catch {
          return [...check.method, "threw"];
        }
      }),
    checks,
  );
}

export async function answeredKeys(page: Page, methods: readonly string[]): Promise<readonly (readonly [string, readonly string[]])[]> {
  return page.evaluate(
    (names) =>
      names.map((method): [string, string[]] => {
        const instance = window.probeInstance;
        if (instance === undefined) throw new Error("the probe page holds no component");
        const answer: unknown = (instance[method] as () => unknown).call(instance);
        return [method, answer !== null && typeof answer === "object" && !Array.isArray(answer) ? Object.keys(answer) : []];
      }),
    methods,
  );
}

export function returnsProblems(returned: ReadonlyMap<string, readonly string[]>, answered: ReadonlyMap<string, ReadonlySet<string>>): readonly string[] {
  return [...answered].flatMap(([method, keys]) => [
    ...(keys.size === 0 ? [method + " answered no member on any probe page, so its stated type is unchecked"] : []),
    ...[...keys].filter((key) => !(returned.get(method) ?? []).includes(key)).map((key) => method + " answered " + key + ", which its stated type does not hold"),
  ]);
}
