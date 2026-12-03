export interface Seeded {
  readonly held: unknown[];
  readonly rows: readonly unknown[];
}

export interface Described {
  readonly type: string;
  readonly members?: Readonly<Record<string, Described>>;
}

interface Notice {
  readonly tagName: string;
  readonly style: { readonly zIndex: string };
  readonly attributes: { readonly length: number };
  readonly firstElementChild: unknown;
}

interface Ej2Base {
  readonly ChildProperty?: abstract new (...args: never[]) => unknown;
  readonly Base?: abstract new (...args: never[]) => unknown;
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
  if (value === null) return { type: "null" };
  if (value === undefined) return { type: "undefined" };
  if (typeof value === "function") return { type: "function" };
  const base = (globalThis as { readonly ej?: { readonly base?: Ej2Base } }).ej?.base;
  if (base?.ChildProperty !== undefined && value instanceof base.ChildProperty) return describe((value as { readonly properties: unknown }).properties, depth, seeded, key);
  if (base?.Base !== undefined && value instanceof base.Base) {
    const properties = Object.entries((value as { readonly properties: object }).properties).filter(([, member]) => typeof member !== "function");
    return describe(Object.fromEntries(properties), depth, seeded, key);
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
  return { type: "object", members };
}

export function licenseNotice(element: Notice): boolean {
  const first = element.firstElementChild as { readonly style?: { readonly zIndex: string } } | null;
  return element.tagName === "DIV" && (element.style.zIndex === "999999999" || (element.attributes.length === 0 && first?.style?.zIndex === "99999"));
}
