import { execFileSync } from "node:child_process";
import { existsSync, mkdirSync, readFileSync } from "node:fs";
import path from "node:path";
import { fusion, repository, work } from "./repository.ts";
import { parseTable, type ContractTable } from "./table.mjs";

const script = path.join(repository, "Alis.Reactive.Analyzers", "Vendors", "vendor-contract.mjs");
const tsconfig = path.join(fusion, "vendor-contract.tsconfig.json");
const table = path.join(work, "vendor-contract.tsv");
const digest = path.join(work, "vendor-contract.inputs.sha256");

function buildTable(project: string, output: string): string {
  mkdirSync(path.dirname(output), { recursive: true });
  execFileSync(process.execPath, [script, project, output, "--onboarding"], { stdio: ["ignore", "inherit", "inherit"] });
  return output;
}

export function contractTable(): ContractTable {
  mkdirSync(work, { recursive: true });
  execFileSync(process.execPath, [script, tsconfig, digest, "--inputs", table], { stdio: ["ignore", "inherit", "inherit"] });
  if (!existsSync(table)) buildTable(tsconfig, table);
  return parseTable(readFileSync(table, "utf8"));
}
