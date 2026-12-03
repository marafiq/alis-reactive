import { execFileSync, spawnSync } from "node:child_process";
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import os from "node:os";
import path from "node:path";
import { list, word } from "./catalog.ts";
import { object } from "./contract.ts";

export function publicApi(root: string, verify = false): void {
  const project = path.join(root, "Alis.Reactive.NativeWebComponents");
  const scratch = mkdtempSync(path.join(os.tmpdir(), "native-web-api-"));
  const updates = new Map<string, string>();
  execFileSync("dotnet", ["build", path.join(root, "Alis.Reactive"), "--no-restore"], { cwd: root, stdio: ["ignore", "inherit", "inherit"] });
  try {
    for (const target of ["net48", "net10.0"]) {
      const log = path.join(scratch, target + ".sarif");
      const file = path.join(project, "PublicAPI", target, "PublicAPI.Unshipped.txt");
      const build = spawnSync("dotnet", ["build", project, "--no-restore", "-f", target, "-p:BuildProjectReferences=false", "-p:ErrorLog=" + log], { cwd: root, stdio: "ignore" });
      if (build.error !== undefined) throw build.error;
      if (build.status === 0) continue;
      const report = object(JSON.parse(readFileSync(log, "utf8")));
      const lines = new Set(readFileSync(file, "utf8").trimEnd().split("\n").filter(line => line !== "#nullable enable"));
      const errors = list(report["runs"], "runs").flatMap(run => list(run["results"], "diagnostics")).filter(item => item["level"] === "error");
      const failures = errors.filter(item => !["RS0016", "RS0017"].includes(String(item["ruleId"])));
      if (errors.length === 0 || failures.length > 0) throw new Error(target + " public API build failed: " + failures.slice(0, 5).map(item => String(item["message"])).join("\n"));
      for (const error of errors) {
        const properties = object(object(error["properties"])["customProperties"]);
        const name = word(properties["APIName"], "Roslyn APIName");
        if (error["ruleId"] === "RS0016") lines.add(name);
        else if (!lines.delete(name)) throw new Error("Refusing to retire API outside the unshipped file: " + name);
      }
      updates.set(file, ["#nullable enable", ...[...lines].sort(), ""].join("\n"));
    }
    for (const [file, content] of updates) writeFileSync(file, content);
    if (verify) execFileSync("dotnet", ["build", project, "--no-restore"], { cwd: root, stdio: ["ignore", "inherit", "inherit"] });
  } finally {
    rmSync(scratch, { recursive: true, force: true });
  }
}
