import { execFileSync } from "node:child_process";
import { existsSync, mkdirSync, readFileSync, statSync } from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

export const repository = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "../../../..");
export const fusion = path.join(repository, "Alis.Reactive.Fusion");
export const sliceFolder = (slice) => path.join(fusion, "FusionComponents", slice);
const script = path.join(repository, "Alis.Reactive.Analyzers/Vendors/vendor-contract.mjs");

const unescape = (text) => text.replace(/\\(.)/g, (_, character) => character === "t" ? "\t" : character === "n" ? "\n" : character === "r" ? "\r" : character);

export function buildTable(tsconfig, output) {
  mkdirSync(path.dirname(output), { recursive: true });
  execFileSync("node", [script, tsconfig, output, "--onboarding"], { stdio: ["ignore", "inherit", "inherit"] });
  return output;
}

export function fusionTable() {
  const output = path.join(repository, ".work/onboard/vendor-contract.tsv");
  const inputs = [script, path.join(repository, "package-lock.json"), path.join(repository, "node_modules/.package-lock.json"), path.join(fusion, "vendor-contract.d.ts"), path.join(fusion, "vendor-contract.tsconfig.json")];
  const fresh = existsSync(output) && inputs.every((input) => statSync(input).mtimeMs <= statSync(output).mtimeMs);
  return fresh ? output : buildTable(path.join(fusion, "vendor-contract.tsconfig.json"), output);
}

export const readTable = (file) => parseTable(readFileSync(file, "utf8"));

export function parseTable(text) {
  const model = {
    types: new Map(), names: new Map(), bases: new Map(), members: new Map(), holds: new Map(), signatures: new Map(),
    parameters: new Map(), documented: new Map(), enums: new Map(), promised: new Set(), defaultNull: new Set(), events: new Map(),
  };
  const push = (map, key, value) => { const list = map.get(key) ?? []; list.push(value); map.set(key, list); };
  for (const line of text.split("\n")) {
    const c = line.split("\t").map(unescape);
    switch (c[0]) {
      case "type": model.types.set(c[1], { id: c[1], module: c[2], name: c[3], kind: c[4], text: c[5] }); push(model.names, c[2] + "|" + c[3], c[1]); break;
      case "base": { const list = model.bases.get(c[1]) ?? []; list[Number(c[2])] = c[3]; model.bases.set(c[1], list); break; }
      case "member": push(model.members, c[2], { id: c[1], owner: c[2], name: c[3], kind: c[4], optional: c[5] === "true", readsNull: c[6] === "true", writesNull: c[7] === "true", callable: c[8] === "true" }); break;
      case "holds": push(model.holds, c[3] + "|" + c[4], { kind: c[6], ref: c[7], text: c[8] }); break;
      case "signature": push(model.signatures, c[3], { id: c[1], ordinal: Number(c[4]), mode: c[5], readsNull: c[6] === "true" }); break;
      case "parameter": push(model.parameters, c[2], { id: c[1], position: Number(c[3]), optional: c[4] === "true", rest: c[5] === "true" }); break;
      case "parameter-name": model.documented.set(c[1], { name: c[2], typeText: c[3] }); break;
      case "documented": model.documented.set(c[1], { text: c[2], hidden: c[3] === "true", deprecated: c[4] === "true", typeText: c[5] }); break;
      case "enum-member": push(model.enums, c[1], { name: c[2], value: c[3] }); break;
      case "holds-promise": model.promised.add(c[1]); break;
      case "default-null": if (c[5] === "true" || c[6] === "true") model.defaultNull.add(c[1]); break;
      case "event": push(model.events, c[1], { kind: c[3], name: c[4] }); break;
    }
  }
  return model;
}

export function typeId(model, module, name) {
  const ids = model.names.get(module + "|" + name) ?? [];
  if (ids.length !== 1) throw new Error(module + " " + name + " names " + ids.length + " types in the vendor contract");
  return ids[0];
}

export function membersOf(model, id, seen = new Set(), depth = 0) {
  if (seen.has(id)) return [];
  seen.add(id);
  const own = (model.members.get(id) ?? []).map((member) => ({ ...member, inherited: depth > 0 }));
  const names = new Set(own.map((member) => member.name));
  const all = [...own];
  for (const base of model.bases.get(id) ?? []) {
    for (const member of membersOf(model, base, seen, depth + 1)) {
      if (!names.has(member.name)) { names.add(member.name); all.push(member); }
    }
  }
  return all.sort((left, right) => left.name < right.name ? -1 : left.name > right.name ? 1 : 0);
}

export const parametersOf = (model, signatureId) => (model.parameters.get(signatureId) ?? []).sort((left, right) => left.position - right.position).map((parameter) => ({ ...parameter, ...(model.documented.get(parameter.id) ?? {}) }));
export const signaturesOf = (model, memberId) => (model.signatures.get(memberId) ?? []).sort((left, right) => left.ordinal - right.ordinal);
export const holdsOf = (model, ownerId, slot) => model.holds.get(ownerId + "|" + slot) ?? [];
