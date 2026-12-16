import { readdirSync } from "node:fs";
import path from "node:path";
import { pathToFileURL } from "node:url";
import { scriptEnding, type SliceFacts } from "./facts.ts";
import { modeOf, onboard, type Script } from "./onboard.ts";
import { components } from "./repository.ts";

const folders = readdirSync(components, { withFileTypes: true })
  .filter((entry) => entry.isDirectory())
  .map((entry) => entry.name)
  .sort();
const scripts: Script[] = [];
for (const folder of folders) {
  for (const name of readdirSync(path.join(components, folder)).filter((file) => file.endsWith(scriptEnding))) {
    const script = path.join(components, folder, name);
    const loaded: unknown = await import(pathToFileURL(script).href);
    scripts.push({ script, facts: (loaded as { readonly default: SliceFacts }).default });
  }
}
const withScript = new Set(scripts.map(({ script }) => path.basename(path.dirname(script))));
await onboard(scripts, modeOf(process.argv.slice(2)), { folders: folders.length, withoutScript: folders.length - withScript.size });
