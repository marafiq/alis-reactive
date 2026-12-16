import { assertNever, type Absence, type DataStep } from "../Schema/index";
import { isAPromise, nothing, Stop, stoppedAt, value, type Read } from "../ValuesAndSources/index";
import { isAnObject } from "./context";

export function read(target: Read, path: readonly DataStep[]): Read {
  const [step, ...past] = path;
  if (step === undefined) return target;
  if (target.kind === "nothing" || target.value === null) return nothing;
  const holder = target.value;
  const holdsMembers = isAnObject(holder) && !Array.isArray(holder);
  if (!holdsMembers) throw new Stop("The data that should hold '" + step.name + "' is not an object.");
  const held = memberOf(holder, step.name);
  const lacking = step.requires.find((name) => (name === step.name ? held : memberOf(holder, name)) === undefined);
  if (lacking !== undefined) throw new Stop("The data that holds '" + step.name + "' lacks '" + lacking + "', which its type requires.");
  if (held === undefined) return absent(step.absent, step.name);
  if (isAPromise(held)) throw stoppedAt(held, "The data's member '" + step.name + "' holds a promise where its type reads a value.");
  return read(value(held), past);
}

function memberOf(holder: object, name: string): unknown {
  const inheritedByEveryObject = name in Object.prototype && !Object.hasOwn(holder, name);
  return inheritedByEveryObject ? undefined : Reflect.get(holder, name);
}

function absent(absence: Absence, name: string): Read {
  switch (absence.kind) {
    case "start":
      return value(absence.value);
    case "nothing":
      return nothing;
    case "unbound":
      throw new Stop("The data lacks '" + name + "', and its binding cannot make the holder its start is read from.");
    default:
      return assertNever(absence);
  }
}
