const field = document.querySelector<HTMLInputElement>('input[name="Dose.Count"]');
let readThisTurn = false;

function typedIn(input: HTMLInputElement): string {
  const value: unknown = Reflect.get(HTMLInputElement.prototype, "value", input);
  return typeof value === "string" ? value : "";
}

if (field !== null) {
  Object.defineProperty(field, "value", {
    configurable: true,
    get(this: HTMLInputElement): string {
      const typed = typedIn(this);
      if (readThisTurn) return typed.replace(/[^0-9]/g, "");
      readThisTurn = true;
      queueMicrotask(() => { readThisTurn = false; });
      return typed;
    },
    set(this: HTMLInputElement, value: string): void {
      Reflect.set(HTMLInputElement.prototype, "value", value, this);
    },
  });
}
