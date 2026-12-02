declare const record: unique symbol;

export interface ProbeRecord {
  readonly [record]: true;
}

export function readProbe(text: string): ProbeRecord;
