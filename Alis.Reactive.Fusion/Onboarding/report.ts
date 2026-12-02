export interface Refused {
  readonly kind: "refused";
  readonly slice: string;
  readonly reason: string;
}

export interface Onboarded {
  readonly kind: "onboarded";
  readonly slice: string;
  readonly summary: string;
}

export type Outcome = Onboarded | Refused;

export interface Census {
  readonly folders: number;
  readonly withoutScript: number;
}

export interface Placed {
  readonly outcomes: readonly Outcome[];
  readonly unplaced: readonly string[];
}

const folderMark = "/FusionComponents/";

function sliceOfError(line: string): string {
  const at = line.indexOf(folderMark);
  if (at < 0) return "";
  const rest = line.slice(at + folderMark.length);
  const end = rest.indexOf("/");
  return end < 0 ? "" : rest.slice(0, end);
}

export function placeBuildErrors(outcomes: readonly Outcome[], buildLines: readonly string[]): Placed {
  const errors = [...new Set(buildLines.filter((line) => line.includes(": error ")).map((line) => line.trim()))];
  const placed = outcomes.map((outcome): Outcome => {
    const own = errors.filter((line) => sliceOfError(line) === outcome.slice);
    if (outcome.kind === "refused" || own.length === 0) return outcome;
    return { kind: "refused", slice: outcome.slice, reason: "the build reports " + own.join("; ") };
  });
  return { outcomes: placed, unplaced: errors.filter((line) => !outcomes.some((outcome) => outcome.slice === sliceOfError(line))) };
}

export function lines(placed: Placed, census: Census): readonly string[] {
  const onboarded = placed.outcomes.filter((outcome) => outcome.kind === "onboarded").length;
  const refused = placed.outcomes.length - onboarded;
  return [
    ...placed.outcomes.map((outcome) => (outcome.kind === "onboarded" ? outcome.summary : outcome.slice + " refused: " + outcome.reason)),
    ...placed.unplaced.map((line) => "the build, outside a slice of this run: " + line),
    String(onboarded) + " of " + String(census.folders) + " slices onboarded, " + String(census.withoutScript) + " without a slice script, " + String(refused) + " refused",
  ];
}

export function exitCode(placed: Placed): number {
  return placed.unplaced.length > 0 || placed.outcomes.some((outcome) => outcome.kind === "refused") ? 1 : 0;
}
