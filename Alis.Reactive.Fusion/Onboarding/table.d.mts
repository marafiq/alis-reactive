declare const contract: unique symbol;

export interface ContractTable {
  readonly [contract]: true;
}

export interface TableMember {
  readonly id: string;
  readonly name: string;
  readonly kind: string;
  readonly writesNull: boolean;
}

export interface TableSignature {
  readonly id: string;
}

export interface TableHold {
  readonly text: string;
  readonly ref: string;
}

export interface TableParameter {
  readonly id: string;
  readonly optional: boolean;
}

export function parseTable(text: string): ContractTable;

export function typeId(model: ContractTable, module: string, name: string): string;

export function membersOf(model: ContractTable, id: string): readonly TableMember[];

export function signaturesOf(model: ContractTable, memberId: string): readonly TableSignature[];

export function holdsOf(model: ContractTable, ownerId: string, slot: string): readonly TableHold[];

export function parametersOf(model: ContractTable, signatureId: string): readonly TableParameter[];
