export interface Seeded {
  readonly held: unknown[];
  readonly rows: readonly unknown[];
  readonly exported: ReadonlyMap<unknown, string>;
  readonly component: () => unknown;
}

export interface Described {
  readonly type: string;
  readonly members?: Readonly<Record<string, Described>>;
  readonly plain?: boolean;
  readonly chain?: readonly string[];
}

interface Notice {
  readonly tagName: string;
  readonly className: string;
  readonly style: { readonly zIndex: string };
  readonly attributes: { readonly length: number };
  readonly firstElementChild: unknown;
}

interface Ej2Base {
  readonly ChildProperty?: abstract new (...args: never[]) => object;
  readonly Base?: abstract new (...args: never[]) => object;
}

export function describe(value: unknown, depth: number, seeded: Seeded, key = ""): Described {
  const same = (left: unknown, right: unknown): boolean => JSON.stringify(left) === JSON.stringify(right);
  const keys = (item: unknown): readonly string[] | undefined => (item !== null && typeof item === "object" && !Array.isArray(item) ? Object.keys(item) : undefined);
  const isRow = (item: unknown): boolean => {
    const held = keys(item);
    return held !== undefined && seeded.rows.some((row) => {
      const rowKeys = keys(row) ?? [];
      return rowKeys.length > 0 && rowKeys.every((key) => held.includes(key));
    });
  };
  const base = (globalThis as { readonly ej?: { readonly base?: Ej2Base } }).ej?.base;
  const constructorOf = (item: object): unknown => (Object.getPrototypeOf(item) as { readonly constructor: unknown }).constructor;
  const pathFrom = (holder: object, path: string, wanted: unknown): string | undefined => {
    for (const [name, held] of Object.entries((holder as { readonly properties: object }).properties).toSorted((left, right) => (left[0] < right[0] ? -1 : 1))) {
      for (const item of Array.isArray(held) ? (held as readonly unknown[]) : [held]) {
        if (base?.ChildProperty === undefined || !(item instanceof base.ChildProperty)) continue;
        if (constructorOf(item) === wanted) return path + "." + name;
        const deeper = pathFrom(item, path + "." + name, wanted);
        if (deeper !== undefined) return deeper;
      }
    }
    return undefined;
  };
  const reached = (wanted: unknown): string | undefined => {
    const component = seeded.component();
    if (base?.Base === undefined || !(component instanceof base.Base)) return undefined;
    const root = seeded.exported.get(constructorOf(component));
    return root === undefined ? undefined : pathFrom(component, root, wanted);
  };
  const chainOf = (prototype: unknown): readonly string[] => {
    if (prototype === null || prototype === Object.prototype) return [];
    const constructor = (prototype as { readonly constructor: unknown }).constructor;
    return [seeded.exported.get(constructor) ?? reached(constructor) ?? "unexported", ...chainOf(Object.getPrototypeOf(prototype))];
  };
  const instance = (described: Described, of: unknown): Described => (described.members === undefined ? described : { ...described, plain: false, chain: chainOf(Object.getPrototypeOf(of)) });
  if (value === null) return { type: "null" };
  if (value === undefined) return { type: "undefined" };
  if (typeof value === "function") return { type: "function" };
  if (base?.ChildProperty !== undefined && value instanceof base.ChildProperty) return instance(describe((value as { readonly properties: unknown }).properties, depth, seeded, key), value);
  if (base?.Base !== undefined && value instanceof base.Base) {
    const properties = Object.entries((value as { readonly properties: object }).properties).filter(([, member]) => typeof member !== "function");
    return instance(describe(Object.fromEntries(properties), depth, seeded, key), value);
  }
  const held = key.toLowerCase().includes("value") && seeded.held.some((other) => same(value, other));
  if (typeof value === "string" || typeof value === "number" || typeof value === "boolean") return { type: held ? "value" : typeof value };
  if (value instanceof Date) return { type: "date" };
  const element = (globalThis as { readonly Element?: abstract new (...args: never[]) => unknown }).Element;
  if (element !== undefined && value instanceof element) return { type: "element" };
  const event = (globalThis as { readonly Event?: abstract new (...args: never[]) => unknown }).Event;
  if (event !== undefined && value instanceof event) return { type: "event:" + (value as { readonly constructor: { readonly name: string } }).constructor.name };
  const browserFile = (globalThis as { readonly File?: abstract new (...args: never[]) => unknown }).File;
  if (browserFile !== undefined && value instanceof browserFile) return { type: "file" };
  if (typeof (value as { readonly then?: unknown }).then === "function") return { type: "promise" };
  if (Array.isArray(value)) {
    const items: readonly unknown[] = value;
    if (items.length === 0) return { type: "empty" };
    if (element !== undefined && items.every((item) => item instanceof element)) return { type: "elements" };
    if (items.every(isRow)) return { type: "rows" };
    if (held) return { type: "value" };
    return { type: "array" };
  }
  if (isRow(value)) return { type: "row" };
  if (depth >= 2) return { type: "object" };
  const members: Record<string, Described> = {};
  for (const [name, member] of Object.entries(value)) members[name] = describe(member, depth + 1, seeded, name);
  const prototype: unknown = Object.getPrototypeOf(value);
  return prototype === Object.prototype || prototype === null ? { type: "object", members, plain: true } : { type: "object", members, plain: false, chain: chainOf(prototype) };
}

export function seededRows(options: Readonly<Record<string, unknown>>, routes: readonly string[]): readonly unknown[] {
  return routes.flatMap((route) => {
    const source = route.split(".").reduce((scope: unknown, name) => (scope !== null && typeof scope === "object" ? (scope as Readonly<Record<string, unknown>>)[name] : undefined), options);
    const result = source !== null && typeof source === "object" && !Array.isArray(source) ? (source as Readonly<Record<string, unknown>>)["result"] : undefined;
    const found: readonly unknown[] = Array.isArray(source) ? source : Array.isArray(result) ? result : [];
    return found;
  });
}

export function templateAnswer(make: (tag: string) => unknown): readonly unknown[] {
  return [make("span")];
}

export function answeredNothing(call: () => unknown): boolean {
  try {
    const answer = call();
    return answer === null || answer === undefined;
  } catch {
    return false;
  }
}

export function missingLiterals(stated: Readonly<Record<string, { readonly from: string; readonly values: Readonly<Record<string, string>> }>>, ej: unknown): readonly string[] {
  return Object.entries(stated).flatMap(([at, entry]) => {
    const table = entry.from.split(".").reduce((scope: unknown, part) => (scope as Readonly<Record<string, unknown>>)[part], ej) as object;
    return Object.values(entry.values)
      .filter((value) => !(value in table))
      .map((value) => at + ": " + value + " is not a key of ej." + entry.from);
  });
}

export function exportedNames(namespace: Readonly<Record<string, unknown>>): ReadonlyMap<unknown, string> {
  const names = new Map<unknown, string>();
  for (const [module, listed] of Object.entries(namespace).toSorted((left, right) => (left[0] < right[0] ? -1 : 1))) {
    if (listed === null || typeof listed !== "object") continue;
    for (const [name, value] of Object.entries(listed).toSorted((left, right) => (left[0] < right[0] ? -1 : 1))) if (typeof value === "function" && !names.has(value)) names.set(value, module + "." + name);
  }
  return names;
}

export function licenseNotice(element: Notice): boolean {
  const first = element.firstElementChild as { readonly style?: { readonly zIndex: string } } | null;
  return element.tagName === "DIV" && (element.className === "sf-license-validation-banner" || element.style.zIndex === "999999999" || (element.attributes.length === 0 && first?.style?.zIndex === "99999"));
}
