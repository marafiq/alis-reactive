import { Stop } from "./read";

export interface PageAddress {
  readonly pathname: string;
  readonly search: string;
}

const apart = "/";
const placeholderOpen = "{";

export function queried(address: PageAddress, key: string): string | null {
  for (const [name, text] of new URLSearchParams(address.search)) if (equalIgnoringCase(name, key)) return text;
  return null;
}

export function routed(address: PageAddress, template: readonly string[], place: number): string {
  const segments = segmentsOf(address.pathname);
  const matches = segments.length === template.length && template.every((part, at) => fits(segments[at], part));
  const held = segments[place];
  if (!matches || held === undefined) {
    throw new Stop("The page's path '" + address.pathname + "' does not match its template '" + apart + template.join(apart) + "'.");
  }
  return held;
}

function fits(segment: string | undefined, part: string): boolean {
  return segment !== undefined && (part.startsWith(placeholderOpen) || equalIgnoringCase(segment, part));
}

function segmentsOf(pathname: string): string[] {
  const parts = pathname.split(apart).slice(1);
  if (parts[parts.length - 1] === "") parts.pop();
  return parts.map((part) => decoded(part, pathname));
}

function decoded(part: string, pathname: string): string {
  try {
    return decodeURIComponent(part);
  } catch {
    throw new Stop("The page's path '" + pathname + "' holds '" + part + "', which is no percent-encoded text.");
  }
}

const asciiEnd = 0x80;

const simpleUpperWhereJavaScriptWritesTwo: ReadonlyMap<string, string> = new Map([
  ["\u1F80", "\u1F88"], ["\u1F81", "\u1F89"], ["\u1F82", "\u1F8A"], ["\u1F83", "\u1F8B"],
  ["\u1F84", "\u1F8C"], ["\u1F85", "\u1F8D"], ["\u1F86", "\u1F8E"], ["\u1F87", "\u1F8F"],
  ["\u1F90", "\u1F98"], ["\u1F91", "\u1F99"], ["\u1F92", "\u1F9A"], ["\u1F93", "\u1F9B"],
  ["\u1F94", "\u1F9C"], ["\u1F95", "\u1F9D"], ["\u1F96", "\u1F9E"], ["\u1F97", "\u1F9F"],
  ["\u1FA0", "\u1FA8"], ["\u1FA1", "\u1FA9"], ["\u1FA2", "\u1FAA"], ["\u1FA3", "\u1FAB"],
  ["\u1FA4", "\u1FAC"], ["\u1FA5", "\u1FAD"], ["\u1FA6", "\u1FAE"], ["\u1FA7", "\u1FAF"],
  ["\u1FB3", "\u1FBC"], ["\u1FC3", "\u1FCC"], ["\u1FF3", "\u1FFC"],
]);

function equalIgnoringCase(one: string, other: string): boolean {
  return ordinalUpper(one) === ordinalUpper(other);
}

export function ordinalUpper(text: string): string {
  return Array.from(text, upper).join("");
}

function upper(point: string): string {
  const simple = simpleUpperWhereJavaScriptWritesTwo.get(point);
  if (simple !== undefined) return simple;
  const raised = point.toUpperCase();
  return Array.from(raised).length === 1 && isAscii(raised) === isAscii(point) ? raised : point;
}

function isAscii(point: string): boolean {
  return point.charCodeAt(0) < asciiEnd;
}
