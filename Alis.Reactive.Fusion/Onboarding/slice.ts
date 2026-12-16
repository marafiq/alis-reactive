import type { SliceFacts } from "./facts.ts";

async function onboardAlone(script: string, facts: SliceFacts): Promise<void> {
  const { modeOf, onboard } = await import("./onboard.ts");
  await onboard([{ script, facts }], modeOf(process.argv.slice(2)), { folders: 1, withoutScript: 0 });
}

export function slice(meta: ImportMeta, facts: SliceFacts): SliceFacts {
  if (meta.main) void onboardAlone(meta.filename, facts);
  return facts;
}
