import { execFileSync } from "node:child_process";
import { existsSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from "node:fs";
import path from "node:path";
import { scriptEnding, type Slice } from "./facts.ts";
import { components, fusion, work } from "./repository.ts";

export interface Owner {
  readonly slice: string;
  readonly handWritten: readonly string[];
}

interface Parked {
  readonly shipped: readonly string[];
  readonly unshipped: readonly string[];
}

const modifiers = ["static ", "override ", "abstract ", "virtual ", "const ", "readonly ", "~"];
const namespace = "Alis.Reactive.Fusion.FusionComponents.";
const nameCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
const formatHost = "net48";
const otherHost = "net10.0";
const parking = path.join(work, "public-api");

function withoutModifiers(line: string): string {
  const modifier = modifiers.find((candidate) => line.startsWith(candidate));
  return modifier === undefined ? line : withoutModifiers(line.slice(modifier.length));
}

function typeOfLine(line: string): string {
  const symbol = withoutModifiers(line);
  if (!symbol.startsWith(namespace)) return "";
  const tail = symbol.slice(namespace.length);
  let end = 0;
  while (end < tail.length && nameCharacters.includes(tail.charAt(end))) end += 1;
  return tail.slice(0, end);
}

export function ownerOf(line: string, owners: readonly Owner[]): string {
  const type = typeOfLine(line);
  const owner = owners.filter((candidate) => type.startsWith(candidate.slice)).reduce<Owner | undefined>((longest, candidate) => (longest === undefined || candidate.slice.length > longest.slice.length ? candidate : longest), undefined);
  return type === "" || owner === undefined || owner.handWritten.includes(type) ? "" : owner.slice;
}

function isHeader(line: string): boolean {
  return line.startsWith("#");
}

export function parked(shipped: readonly string[], unshipped: readonly string[], owners: readonly Owner[], run: readonly string[]): Parked {
  return {
    shipped: [...shipped, ...unshipped.filter((line) => !isHeader(line) && !run.includes(ownerOf(line, owners)))],
    unshipped: unshipped.filter(isHeader),
  };
}

function upperCased(text: string): string {
  return Array.from(text, (character) => {
    const upper = character.toUpperCase();
    return Array.from(upper).length === 1 ? upper : character;
  }).join("");
}

function ordinal(left: string, right: string): number {
  return left < right ? -1 : left > right ? 1 : 0;
}

function fixerOrder(left: string, right: string): number {
  const folded = ordinal(upperCased(left), upperCased(right));
  return folded !== 0 ? folded : ordinal(left, right);
}

export function placed(standing: readonly string[], written: readonly string[]): readonly string[] {
  const entering = written.toSorted(fixerOrder);
  const result: string[] = [];
  let next = 0;
  for (const line of standing) {
    for (let candidate = entering[next]; candidate !== undefined && fixerOrder(candidate, line) < 0; candidate = entering[next]) {
      result.push(candidate);
      next += 1;
    }
    result.push(line);
  }
  return [...result, ...entering.slice(next)];
}

export function merged(written: readonly string[], target: readonly string[], owners: readonly Owner[], run: readonly string[]): readonly string[] {
  const standing = new Set(target);
  const following = new Map<string, string[]>();
  const leading: string[] = [];
  let anchor: string[] = leading;
  for (const line of written) {
    if (standing.has(line)) {
      anchor = [];
      following.set(line, anchor);
    } else if (run.includes(ownerOf(line, owners))) anchor.push(line);
  }
  return [...leading, ...target.flatMap((line) => [line, ...(following.get(line) ?? [])])];
}

function hostFile(folder: string, host: string, name: string): string {
  return path.join(folder, host, name);
}

function linesOf(file: string): readonly string[] {
  const text = readFileSync(file, "utf8");
  return (text.endsWith("\n") ? text.slice(0, -1) : text).split("\n");
}

function writeLines(file: string, lines: readonly string[]): void {
  writeFileSync(file, lines.join("\n") + "\n");
}

function handWritten(folder: string, slice: string): readonly string[] {
  const ending = ".cs";
  return readdirSync(folder)
    .filter((name) => name.endsWith(ending) && name !== slice + ending)
    .map((name) => name.slice(0, name.length - ending.length))
    .map((name) => (name.endsWith(".Net10") || name.endsWith(".Net48") ? name.slice(0, name.length - ".Net10".length) : name));
}

function repositoryOwners(): readonly Owner[] {
  return readdirSync(components)
    .filter((name) => existsSync(path.join(components, name, name + scriptEnding)))
    .map((name): Owner => ({ slice: name, handWritten: handWritten(path.join(components, name), name) }));
}

export function publishPublicApi(slices: readonly Slice[]): readonly string[] {
  const owners = repositoryOwners();
  const run = slices.map((slice) => slice.name);
  const declared = path.join(fusion, "PublicAPI");
  const unshipped = hostFile(declared, formatHost, "PublicAPI.Unshipped.txt");
  const standing = linesOf(unshipped).filter((line) => !run.includes(ownerOf(line, owners)));
  const parkedLines = parked(linesOf(hostFile(declared, formatHost, "PublicAPI.Shipped.txt")), linesOf(unshipped), owners, run);
  mkdirSync(path.join(parking, formatHost), { recursive: true });
  writeLines(hostFile(parking, formatHost, "PublicAPI.Shipped.txt"), parkedLines.shipped);
  writeLines(hostFile(parking, formatHost, "PublicAPI.Unshipped.txt"), parkedLines.unshipped);
  execFileSync("dotnet", ["format", "analyzers", path.join(fusion, "Alis.Reactive.Fusion.csproj"), "--diagnostics", "RS0016", "--severity", "error", "--no-restore"], {
    stdio: ["ignore", "inherit", "inherit"],
    env: { ...process.env, AlisPublicApiFolder: parking, AlisPublicApiHost: formatHost },
  });
  const written = linesOf(hostFile(parking, formatHost, "PublicAPI.Unshipped.txt")).filter((line) => !isHeader(line));
  const formatHostLines = placed(standing, written);
  const otherHostLines = merged(
    formatHostLines,
    linesOf(hostFile(declared, otherHost, "PublicAPI.Unshipped.txt")).filter((line) => !run.includes(ownerOf(line, owners))),
    owners,
    run,
  );
  writeLines(unshipped, formatHostLines);
  writeLines(hostFile(declared, otherHost, "PublicAPI.Unshipped.txt"), otherHostLines);
  return run.filter((slice) => !written.some((line) => ownerOf(line, owners) === slice));
}
