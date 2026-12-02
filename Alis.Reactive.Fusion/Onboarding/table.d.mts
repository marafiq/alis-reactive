declare const contract: unique symbol;

export interface ContractTable {
  readonly [contract]: true;
}

export function parseTable(text: string): ContractTable;
