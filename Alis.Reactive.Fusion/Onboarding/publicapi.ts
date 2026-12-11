import { execFileSync } from "node:child_process";
import { existsSync, readdirSync, readFileSync, writeFileSync } from "node:fs";
import path from "node:path";
import { scriptEnding, type Slice } from "./facts.ts";
import { components, fusion } from "./repository.ts";

export interface Owner {
  readonly slice: string;
  readonly handWritten: readonly string[];
}

const modifiers = ["static ", "override ", "abstract ", "virtual ", "const ", "readonly ", "~"];
const namespace = "Alis.Reactive.Fusion.FusionComponents.";
const nameCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
const hosts = ["net48", "net10.0"];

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

export function merged(written: readonly string[], target: readonly string[], owners: readonly Owner[], run: readonly string[]): readonly string[] {
  const result = [...target];
  for (const [index, line] of written.entries()) {
    if (!run.includes(ownerOf(line, owners)) || result.includes(line)) continue;
    const before = written.slice(0, index).reverse().find((other) => result.includes(other));
    result.splice(before === undefined ? 0 : result.indexOf(before) + 1, 0, line);
  }
  return result;
}

function hostFile(host: string): string {
  return path.join(fusion, "PublicAPI", host, "PublicAPI.Unshipped.txt");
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
  for (const host of hosts) {
    const lines = readFileSync(hostFile(host), "utf8").split("\n");
    writeFileSync(hostFile(host), lines.filter((line) => !run.includes(ownerOf(line, owners))).join("\n"));
  }
  execFileSync("dotnet", ["format", "analyzers", path.join(fusion, "Alis.Reactive.Fusion.csproj"), "--diagnostics", "RS0016", "--severity", "error", "--no-restore"], { stdio: ["ignore", "inherit", "inherit"] });
  const written = readFileSync(hostFile("net48"), "utf8").split("\n");
  const target = readFileSync(hostFile("net10.0"), "utf8").split("\n");
  writeFileSync(hostFile("net10.0"), merged(written, target, owners, run).join("\n"));
  return run.filter((slice) => !written.some((line) => ownerOf(line, owners) === slice));
}
