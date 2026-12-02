export function describe(value, depth, seeded, key = "") {
  const same = (left, right) => JSON.stringify(left) === JSON.stringify(right);
  const shape = (item) => item !== null && typeof item === "object" && !Array.isArray(item) ? Object.keys(item).sort().join("|") : undefined;
  const isRow = (item) => shape(item) !== undefined && seeded.rows.some((row) => shape(row) === shape(item));
  if (value === null) return { type: "null" };
  if (value === undefined) return { type: "undefined" };
  if (typeof value === "function") return { type: "function" };
  if (typeof ej !== "undefined" && ej.base?.ChildProperty !== undefined && value instanceof ej.base.ChildProperty) return describe(value.properties, depth, seeded, key);
  if (typeof ej !== "undefined" && ej.base?.Base !== undefined && value instanceof ej.base.Base) return describe(Object.fromEntries(Object.entries(value.properties).filter(([, member]) => typeof member !== "function")), depth, seeded, key);
  const held = /value/i.test(key) && seeded.held.some((other) => same(value, other));
  if (typeof value === "string" || typeof value === "number" || typeof value === "boolean") return { type: held ? "value" : typeof value };
  if (value instanceof Date) return { type: "date" };
  if (typeof Element !== "undefined" && value instanceof Element) return { type: "element" };
  if (typeof Event !== "undefined" && value instanceof Event) return { type: "event:" + value.constructor.name };
  if (typeof value.then === "function") return { type: "promise" };
  if (Array.isArray(value)) {
    if (value.length === 0) return { type: "empty" };
    if (value.every((item) => typeof Element !== "undefined" && item instanceof Element)) return { type: "elements" };
    if (value.every(isRow)) return { type: "rows" };
    if (held) return { type: "value" };
    return { type: "array" };
  }
  if (isRow(value)) return { type: "row" };
  if (depth >= 2) return { type: "object" };
  const members = {};
  for (const name of Object.keys(value)) members[name] = describe(value[name], depth + 1, seeded, name);
  return { type: "object", members };
}

export function licenseNotice(element) {
  return element.tagName === "DIV" && (element.style.zIndex === "999999999" || (element.attributes.length === 0 && element.firstElementChild?.style.zIndex === "99999"));
}
