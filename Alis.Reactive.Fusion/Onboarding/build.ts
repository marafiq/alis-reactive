import { spawnSync } from "node:child_process";
import path from "node:path";
import { fusion } from "./repository.ts";

export function buildFusion(): readonly string[] {
  const run = spawnSync("dotnet", ["build", path.join(fusion, "Alis.Reactive.Fusion.csproj"), "-c", "Release", "--no-restore", "-nologo"], {
    encoding: "utf8",
    stdio: ["ignore", "pipe", "pipe"],
    maxBuffer: 64 * 1024 * 1024,
  });
  const lines = (run.stdout + run.stderr).split("\n");
  if (run.status !== 0 && !lines.some((line) => line.includes(": error "))) throw new Error("dotnet build exited " + String(run.status) + " with no error line: " + lines.slice(-20).join("\n"));
  return lines;
}
