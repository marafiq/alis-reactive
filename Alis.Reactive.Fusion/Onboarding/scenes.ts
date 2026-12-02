import type { Gesture, SliceConfig } from "./facts.ts";

export interface Scene {
  readonly options: Readonly<Record<string, unknown>>;
  readonly inject: readonly string[];
  readonly acts: readonly Gesture[];
  readonly reads: boolean;
  readonly empty: boolean;
  readonly clear: boolean;
}

export function scenesOf(config: SliceConfig, watched: readonly string[], inputWritesNull: boolean): readonly Scene[] {
  const gestures = Object.entries(config.gestures);
  for (const [name] of gestures) if (!watched.includes(name)) throw new Error("a gesture names " + name + ", which is not an event or template of " + config.root.name);
  const inject = config.inject ?? [];
  const shared = gestures.flatMap(([, gesture]) => (typeof gesture === "function" ? [gesture] : []));
  const input = config.generic === "TValue" ? undefined : config.input;
  const scenes: Scene[] = [
    { options: config.options, inject, acts: shared, reads: input !== undefined, empty: false, clear: false },
    ...gestures.flatMap(([, gesture]) =>
      typeof gesture === "function"
        ? []
        : [{ options: { ...config.options, ...gesture.options }, inject: [...new Set([...inject, ...(gesture.inject ?? [])])], acts: [gesture.act], reads: false, empty: false, clear: false }],
    ),
  ];
  if (input === undefined) return scenes;
  const withoutValue = Object.fromEntries(Object.entries(config.options).filter(([key]) => key !== input.value));
  scenes.push({ options: withoutValue, inject, acts: shared, reads: true, empty: true, clear: false });
  if (inputWritesNull || (config.takesNull ?? []).includes(input.value)) scenes.push({ options: config.options, inject, acts: [], reads: true, empty: false, clear: true });
  return scenes;
}
